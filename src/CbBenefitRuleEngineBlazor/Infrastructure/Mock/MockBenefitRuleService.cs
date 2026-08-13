using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Application.Validation;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockBenefitRuleService : IBenefitRuleService
{
    private readonly InMemoryAppStore _store;

    public MockBenefitRuleService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<PagedResult<BenefitRuleListItem>> SearchAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var filtered = _store.BenefitRules
                .Where(rule => rule.Status != RuleStatus.Deleted)
                .Where(rule => string.IsNullOrWhiteSpace(query.Search) ||
                    $"{rule.RuleCode} {rule.RuleName} {rule.RuleCategory} {rule.BenefitName}"
                        .Contains(query.Search, StringComparison.OrdinalIgnoreCase))
                .OrderBy(rule => rule.RuleCode, StringComparer.OrdinalIgnoreCase)
                .ToList();
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize < 1 ? 25 : query.PageSize;
            var items = filtered.Skip((page - 1) * pageSize).Take(pageSize)
                .Select(ToListItem)
                .ToArray();
            return Task.FromResult(new PagedResult<BenefitRuleListItem>(items, filtered.Count, page, pageSize));
        }
    }

    public Task<BenefitRule?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            var rule = _store.BenefitRules.FirstOrDefault(item => item.Id == id && item.Status != RuleStatus.Deleted);
            if (rule is null)
                return Task.FromResult<BenefitRule?>(null);

            var result = Clone(rule);
            result.PaymentInformation = result.BenefitType == BenefitType.Cash
                ? _store.PaymentInformations.FirstOrDefault(item => item.RuleId == id) is { } payment ? MockPaymentInformationService.Clone(payment) : null
                : null;
            return Task.FromResult<BenefitRule?>(result);
        }
    }

    public Task<BenefitRule> SaveDraftAsync(BenefitRule rule, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rule);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var saved = Clone(rule);
            saved.Id = saved.Id == Guid.Empty ? Guid.NewGuid() : saved.Id;
            saved.RuleCode = string.IsNullOrWhiteSpace(saved.RuleCode)
                ? $"BR-{saved.Id.ToString("N")[..8].ToUpperInvariant()}"
                : saved.RuleCode.Trim();
            saved.Status = RuleStatus.Draft;
            saved.UpdatedAt = DateTime.UtcNow;
            saved.UpdatedBy = "System User";
            if (saved.BenefitType == BenefitType.Cash)
            {
                if (saved.PaymentInformation is null)
                    throw new InvalidOperationException("Payment Information is required for Cash benefits.");
                saved.PaymentInformation.RuleId = saved.Id;
                saved.PaymentInformation.RuleCode = saved.RuleCode;
                saved.PaymentInformation.RuleName = saved.RuleName;
                var payment = MockPaymentInformationService.Clone(saved.PaymentInformation);
                payment.ConditionGroupId ??= saved.IfGroup.Id;
                if (payment.ConditionGroupIds.Count == 0)
                    payment.ConditionGroupIds = [payment.ConditionGroupId.Value];
                payment.ConditionGroup = string.IsNullOrWhiteSpace(payment.ConditionGroup) ? saved.IfGroup.Title : payment.ConditionGroup;
                saved.PaymentInformation = MockPaymentInformationService.Clone(payment);
                if (_store.PaymentInformations.Any(existing => existing.Id != payment.Id && MockPaymentInformationService.IsDuplicate(existing, payment)))
                    throw new InvalidOperationException("Payment Information already exists for this Rule, condition group, and organization scope.");
                var paymentIndex = _store.PaymentInformations.FindIndex(item => item.Id == payment.Id);
                if (paymentIndex >= 0)
                    _store.PaymentInformations[paymentIndex] = payment;
                else
                {
                    payment.Id = Guid.NewGuid();
                    saved.PaymentInformation.Id = payment.Id;
                    _store.PaymentInformations.Add(payment);
                }
            }
            else
            {
                _store.PaymentInformations.RemoveAll(item => item.RuleId == saved.Id);
                saved.PaymentInformation = null;
            }
            Replace(saved);
            return Task.FromResult(Clone(saved));
        }
    }

    public Task ActivateAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var existing = _store.BenefitRules.FirstOrDefault(rule => rule.Id == id && rule.Status != RuleStatus.Deleted)
                ?? throw new KeyNotFoundException($"Benefit rule '{id}' was not found.");
            ValidateForActivation(existing);
            var active = Clone(existing);
            active.Status = RuleStatus.Active;
            active.UpdatedAt = DateTime.UtcNow;
            active.UpdatedBy = "System User";
            Replace(active);
        }

        return Task.CompletedTask;
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var existing = _store.BenefitRules.FirstOrDefault(rule => rule.Id == id);
            if (existing is not null)
            {
                existing.Status = RuleStatus.Deleted;
                existing.UpdatedAt = DateTime.UtcNow;
            }
        }

        return Task.CompletedTask;
    }

    public async Task<DryRunResult> DryRunAsync(Guid ruleId, string employeeId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(employeeId))
            throw new ArgumentException("Employee ID is required.", nameof(employeeId));

        var rule = await GetAsync(ruleId, cancellationToken)
            ?? throw new KeyNotFoundException($"Benefit rule '{ruleId}' was not found.");
        return new DryRunResult
        {
            EmployeeId = employeeId.Trim(),
            RuleCode = rule.RuleCode,
            IsMatch = true,
            Message = $"Dry-run placeholder: {RulePreviewFormatter.Format(rule)}"
        };
    }

    private void Replace(BenefitRule value)
    {
        var index = _store.BenefitRules.FindIndex(rule => rule.Id == value.Id);
        if (index >= 0)
            _store.BenefitRules[index] = value;
        else
            _store.BenefitRules.Add(value);
    }

    private static void ValidateForActivation(BenefitRule rule)
    {
        if (string.IsNullOrWhiteSpace(rule.RuleName))
            throw new InvalidOperationException("Rule Name is required.");
        if (string.IsNullOrWhiteSpace(rule.BenefitCode))
            throw new InvalidOperationException("Benefit is required.");
        if (rule.EffectiveFrom is null)
            throw new InvalidOperationException("Effective Date is required.");
        ValidateConditions(rule.IfGroup, "IF");
        if (rule.ExclusionEnabled)
            ValidateConditions(rule.ExclusionGroup, "Exclusion");
        if (rule.ResultAttributes.Count == 0)
            throw new InvalidOperationException("At least one result attribute is required.");
        if (rule.BenefitType == BenefitType.Cash)
        {
            if (rule.PaymentInformation is null)
                throw new InvalidOperationException("Payment Information is required for Cash benefits.");
            var paymentValidation = PaymentInformationValidator.Validate(rule.PaymentInformation);
            if (!paymentValidation.IsValid)
                throw new InvalidOperationException(string.Join(" ", paymentValidation.Errors.Select(error => error.Message)));
        }
        if (rule.ResultAttributes.Any(attribute => string.IsNullOrWhiteSpace(attribute.Attribute) || string.IsNullOrWhiteSpace(attribute.Value)))
            throw new InvalidOperationException("Each result attribute requires an attribute and value.");
    }

    private static void ValidateConditions(RuleConditionGroup group, string groupName)
    {
        if (group.Conditions.Count == 0)
            throw new InvalidOperationException($"At least one {groupName} condition is required.");
        if (group.Conditions.Any(condition => string.IsNullOrWhiteSpace(condition.CriterionCode) || string.IsNullOrWhiteSpace(condition.Value)))
            throw new InvalidOperationException($"Each {groupName} condition requires a criterion and value.");
    }

    private static BenefitRuleListItem ToListItem(BenefitRule rule) => new()
    {
        Id = rule.Id,
        RuleCode = rule.RuleCode,
        RuleName = rule.RuleName,
        RuleCategory = rule.RuleCategory,
        BenefitName = string.IsNullOrWhiteSpace(rule.BenefitName) ? rule.BenefitCode : rule.BenefitName,
        Frequency = rule.Frequency,
        EffectiveFrom = rule.EffectiveFrom,
        Status = rule.Status,
        UpdatedAt = rule.UpdatedAt
    };

    private static BenefitRule Clone(BenefitRule source) => new()
    {
        Id = source.Id,
        RuleCode = source.RuleCode,
        RuleName = source.RuleName,
        RuleCategory = source.RuleCategory,
        BenefitId = source.BenefitId,
        BenefitCode = source.BenefitCode,
        BenefitName = source.BenefitName,
        BenefitType = source.BenefitType,
        Frequency = source.Frequency,
        EffectiveFrom = source.EffectiveFrom,
        Company = source.Company,
        LegalEntity = source.LegalEntity,
        BusinessUnit = source.BusinessUnit,
        Division = source.Division,
        Department = source.Department,
        PayGroup = source.PayGroup,
        Owner = source.Owner,
        Status = source.Status,
        UpdatedAt = source.UpdatedAt,
        UpdatedBy = source.UpdatedBy,
        IfGroup = Clone(source.IfGroup),
        ExclusionEnabled = source.ExclusionEnabled,
        ExclusionGroup = Clone(source.ExclusionGroup),
        ResultAttributes = source.ResultAttributes.Select(Clone).ToList(),
        PaymentTrigger = source.PaymentTrigger,
        PaymentInformation = source.PaymentInformation is null ? null : MockPaymentInformationService.Clone(source.PaymentInformation)
    };

    private static RuleConditionGroup Clone(RuleConditionGroup source) => new()
    {
        Id = source.Id,
        Title = source.Title,
        LogicalOperator = source.LogicalOperator,
        NestedGroupsSupported = source.NestedGroupsSupported,
        Conditions = source.Conditions.Select(Clone).ToList()
    };

    private static RuleCondition Clone(RuleCondition source) => new()
    {
        Id = source.Id,
        CriterionCode = source.CriterionCode,
        CriterionName = source.CriterionName,
        Source = source.Source,
        Operator = source.Operator,
        Value = source.Value
    };

    private static RuleResultAttribute Clone(RuleResultAttribute source) => new()
    {
        Id = source.Id,
        Attribute = source.Attribute,
        DeterminationMethod = source.DeterminationMethod,
        Value = source.Value,
        Unit = source.Unit
    };
}
