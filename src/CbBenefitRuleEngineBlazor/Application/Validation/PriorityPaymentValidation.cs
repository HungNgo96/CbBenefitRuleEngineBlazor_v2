using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Validation;

public sealed record ValidationIssue(string Code, string Message);

public sealed class RuleValidationResult
{
    public List<ValidationIssue> Errors { get; } = [];
    public List<ValidationIssue> Warnings { get; } = [];
    public bool IsValid => Errors.Count == 0;
}

public static class PriorityValidator
{
    private static readonly string[] SupportedStrategies = ["FirstMatch", "HighestPriority", "AllMatch"];

    public static RuleValidationResult Validate(RulePrioritySet value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new RuleValidationResult();

        if (string.IsNullOrWhiteSpace(value.Name))
            result.Errors.Add(new("NameRequired", "Priority set name is required."));
        if (!SupportedStrategies.Contains(value.MatchStrategy, StringComparer.Ordinal))
            result.Errors.Add(new("StrategyRequired", "A supported priority strategy is required."));
        if (value.Details.Count == 0)
            result.Errors.Add(new("RuleRequired", "At least one Benefit Rule is required."));

        var duplicatePriorities = value.Details
            .Where(detail => detail.Priority > 0)
            .GroupBy(detail => detail.Priority)
            .Where(group => group.Count() > 1)
            .Select(group => group.Key)
            .ToHashSet();
        if (duplicatePriorities.Count > 0)
        {
            var issue = new ValidationIssue("DuplicatePriority", "Priority values must be unique for this strategy.");
            if (string.Equals(value.MatchStrategy, "AllMatch", StringComparison.Ordinal))
                result.Warnings.Add(issue);
            else
                result.Errors.Add(issue);
        }

        if (value.Details.Any(detail => detail.Priority < 1))
            result.Errors.Add(new("InvalidPriority", "Priority must be greater than zero."));
        if (value.Details.Any(detail => string.IsNullOrWhiteSpace(detail.Rule)))
            result.Errors.Add(new("RuleRequired", "Each priority row requires a Benefit Rule."));

        return result;
    }
}

public static class PaymentInformationValidator
{
    public static RuleValidationResult Validate(PaymentInformation value)
    {
        ArgumentNullException.ThrowIfNull(value);
        var result = new RuleValidationResult();

        var hasConditionGroupId = value.ConditionGroupIds.Any(id => id != Guid.Empty) || (value.ConditionGroupId is Guid id && id != Guid.Empty);
        if (!hasConditionGroupId && string.IsNullOrWhiteSpace(value.ConditionGroup))
            result.Errors.Add(new("ConditionGroupRequired", "At least one condition group is required."));
        if (string.IsNullOrWhiteSpace(value.PaymentMethod))
            result.Errors.Add(new("PaymentMethodRequired", "Payment method is required."));

        if (string.Equals(value.PaymentMethod, "On-cycle", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(value.PayrollSubPeriod))
                result.Errors.Add(new("PayrollSubPeriodRequired", "Payroll sub-period is required for On-cycle payment."));
        }
        else if (string.Equals(value.PaymentMethod, "Off-cycle", StringComparison.OrdinalIgnoreCase))
        {
            if (value.FromDate is null)
                result.Errors.Add(new("FromDateRequired", "Start date is required for Off-cycle payment."));
            if (value.ToDate is null)
                result.Errors.Add(new("ToDateRequired", "End date is required for Off-cycle payment."));
            if (value.FromDate is not null && value.ToDate is not null && value.FromDate > value.ToDate)
                result.Errors.Add(new("DateRangeInvalid", "End date must be on or after start date."));
            if (value.IsRecurring)
            {
                if (string.IsNullOrWhiteSpace(value.Frequency))
                    result.Errors.Add(new("FrequencyRequired", "Frequency is required for recurring payment."));
                if (string.IsNullOrWhiteSpace(value.RecurrenceRule))
                    result.Errors.Add(new("RecurrenceRuleRequired", "Recurrence rule is required for recurring payment."));
            }
        }
        else
        {
            result.Errors.Add(new("PaymentMethodInvalid", "Payment method must be On-cycle or Off-cycle."));
        }

        return result;
    }
}
