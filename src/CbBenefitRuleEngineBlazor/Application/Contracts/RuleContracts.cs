using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Application.Contracts;

public sealed record BenefitRuleListItem
{
    public Guid Id { get; init; }
    public string RuleCode { get; init; } = string.Empty;
    public string RuleName { get; init; } = string.Empty;
    public string RuleCategory { get; init; } = string.Empty;
    public string BenefitName { get; init; } = string.Empty;
    public string? Frequency { get; init; }
    public DateOnly? EffectiveFrom { get; init; }
    public RuleStatus Status { get; init; }
    public DateTime UpdatedAt { get; init; }
}

public sealed record DryRunResult
{
    public string EmployeeId { get; init; } = string.Empty;
    public string RuleCode { get; init; } = string.Empty;
    public bool IsMatch { get; init; }
    public string Message { get; init; } = string.Empty;
}

public static class RulePreviewFormatter
{
    public static string Format(BenefitRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);

        var conditions = rule.IfGroup.Conditions
            .Where(condition => !string.IsNullOrWhiteSpace(condition.Value))
            .Select(FormatCondition)
            .ToArray();
        var logic = rule.IfGroup.LogicalOperator == LogicalOperator.Or ? "thỏa ít nhất một" : "đồng thời thỏa tất cả";
        var conditionText = conditions.Length == 0
            ? "chưa có điều kiện"
            : $"{logic} các điều kiện: {string.Join(rule.IfGroup.LogicalOperator == LogicalOperator.Or ? " hoặc " : " và ", conditions)}";
        var resultText = rule.ResultAttributes.Count == 0
            ? "chưa thiết lập kết quả"
            : string.Join(", ", rule.ResultAttributes.Select(FormatResult));
        var preview = $"Nhân viên {conditionText} → được cấp {resultText}.";

        if (rule.ExclusionEnabled)
        {
            var exclusions = rule.ExclusionGroup.Conditions
                .Where(condition => !string.IsNullOrWhiteSpace(condition.Value))
                .Select(FormatCondition)
                .ToArray();
            if (exclusions.Length > 0)
            {
                var exclusionConnector = rule.ExclusionGroup.LogicalOperator == LogicalOperator.And ? " và " : " hoặc ";
                preview += $" Tuy nhiên, nhân viên sẽ KHÔNG được hưởng nếu thuộc trường hợp loại trừ: {string.Join(exclusionConnector, exclusions)}.";
            }
        }

        return preview;
    }

    private static string FormatCondition(RuleCondition condition)
    {
        var field = string.IsNullOrWhiteSpace(condition.CriterionName) ? condition.CriterionCode : condition.CriterionName;
        var operation = condition.Operator == ConditionOperator.In ? "thuộc nhóm" : "là";
        return $"có {field} {operation} {condition.Value}";
    }

    private static string FormatResult(RuleResultAttribute result)
    {
        var value = string.IsNullOrWhiteSpace(result.Value) ? "chưa có giá trị" : result.Value;
        var unit = string.IsNullOrWhiteSpace(result.Unit) ? string.Empty : $" {result.Unit}";
        return $"{result.Attribute}: {value}{unit}";
    }
}
