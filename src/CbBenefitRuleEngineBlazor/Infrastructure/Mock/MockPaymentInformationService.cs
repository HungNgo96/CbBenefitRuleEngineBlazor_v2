using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Validation;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockPaymentInformationService : IPaymentInformationService, IPaymentInformationDeletionService
{
    private readonly InMemoryAppStore _store;

    public MockPaymentInformationService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<IReadOnlyList<PaymentInformation>> GetByRuleAsync(Guid ruleId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<PaymentInformation>>(_store.PaymentInformations
                .Where(item => item.RuleId == ruleId)
                .Select(Clone)
                .ToArray());
        }
    }

    public Task<PaymentInformation> SaveAsync(PaymentInformation value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        cancellationToken.ThrowIfCancellationRequested();
        if (value.RuleId == Guid.Empty)
            throw new InvalidOperationException("Benefit Rule is required.");

        var validation = PaymentInformationValidator.Validate(value);
        if (!validation.IsValid)
            throw new InvalidOperationException(string.Join(" ", validation.Errors.Select(error => error.Message)));

        lock (_store.SyncRoot)
        {
            var duplicate = _store.PaymentInformations.Any(existing => existing.Id != value.Id && IsDuplicate(existing, value));
            if (duplicate)
                throw new InvalidOperationException("Payment Information already exists for this Rule, condition group, and organization scope.");

            var saved = Clone(value);
            saved.Id = saved.Id == Guid.Empty ? Guid.NewGuid() : saved.Id;
            saved.UpdatedAt = DateTime.UtcNow;
            saved.UpdatedBy = "System User";
            var index = _store.PaymentInformations.FindIndex(item => item.Id == saved.Id);
            if (index >= 0)
                _store.PaymentInformations[index] = saved;
            else
                _store.PaymentInformations.Insert(0, saved);
            SynchronizeRuleReferences(saved.RuleId);
            return Task.FromResult(Clone(saved));
        }
    }

    public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            var existing = _store.PaymentInformations.FirstOrDefault(item => item.Id == id);
            if (existing is null)
                return Task.CompletedTask;

            _store.PaymentInformations.Remove(existing);
            SynchronizeRuleReferences(existing.RuleId);
        }

        return Task.CompletedTask;
    }

    private void SynchronizeRuleReferences(Guid ruleId)
    {
        var rule = _store.BenefitRules.FirstOrDefault(item => item.Id == ruleId);
        if (rule is null)
            return;

        var payments = _store.PaymentInformations
            .Where(item => item.RuleId == ruleId)
            .Select(Clone)
            .ToList();
        rule.PaymentInformations = payments;
        rule.PaymentInformation = payments.FirstOrDefault();
    }

    internal static bool IsDuplicate(PaymentInformation existing, PaymentInformation value) =>
        existing.RuleId == value.RuleId &&
        HasOverlappingConditionGroup(existing, value) &&
        string.Equals(existing.OrganizationScopeKey, value.OrganizationScopeKey, StringComparison.Ordinal);

    private static bool HasOverlappingConditionGroup(PaymentInformation left, PaymentInformation right)
    {
        var leftIds = GetConditionGroupIds(left);
        var rightIds = GetConditionGroupIds(right);
        if (leftIds.Count > 0 || rightIds.Count > 0)
            return leftIds.Count > 0 && rightIds.Count > 0 && leftIds.Overlaps(rightIds);

        return !string.IsNullOrWhiteSpace(left.ConditionGroup) &&
               string.Equals(left.ConditionGroup.Trim(), right.ConditionGroup.Trim(), StringComparison.OrdinalIgnoreCase);
    }

    private static HashSet<Guid> GetConditionGroupIds(PaymentInformation value)
    {
        var ids = value.ConditionGroupIds.Where(id => id != Guid.Empty).ToHashSet();
        if (value.ConditionGroupId is Guid id && id != Guid.Empty)
            ids.Add(id);
        return ids;
    }

    internal static PaymentInformation Clone(PaymentInformation source) => new()
    {
        Id = source.Id,
        RuleId = source.RuleId,
        RuleCode = source.RuleCode,
        RuleName = source.RuleName,
        ConditionGroupId = source.ConditionGroupId,
        ConditionGroupIds = source.ConditionGroupIds.ToList(),
        ConditionGroup = source.ConditionGroup,
        OrganizationCompany = source.OrganizationCompany,
        OrganizationLegalEntity = source.OrganizationLegalEntity,
        OrganizationBusinessUnit = source.OrganizationBusinessUnit,
        OrganizationDivision = source.OrganizationDivision,
        OrganizationDepartment = source.OrganizationDepartment,
        OrganizationPayGroup = source.OrganizationPayGroup,
        PaymentMethod = source.PaymentMethod,
        PayrollSubPeriod = source.PayrollSubPeriod,
        FromDate = source.FromDate,
        ToDate = source.ToDate,
        IsRecurring = source.IsRecurring,
        Frequency = source.Frequency,
        RecurrenceRule = source.RecurrenceRule,
        UpdatedAt = source.UpdatedAt,
        UpdatedBy = source.UpdatedBy
    };
}
