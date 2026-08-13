using System.Globalization;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Application.Validation;

public static class EmployeeBenefitValidation
{
    public static string? ValidateBenefit(EmployeeBenefit item)
    {
        ArgumentNullException.ThrowIfNull(item);

        var valueType = NormalizeValueType(item.ValueType);
        if (valueType == "Non-Quantifiable")
        {
            return string.IsNullOrWhiteSpace(item.Note)
                ? "Description is required for Non-Quantifiable items."
                : null;
        }

        var isMonetaryValue = valueType is "Cash" or "Non-Cash";
        var isBenefitOrCompensation = string.Equals(item.Type?.Trim(), "Benefit", StringComparison.OrdinalIgnoreCase) ||
                                      string.Equals(item.Type?.Trim(), "Compensation", StringComparison.OrdinalIgnoreCase);
        if ((isMonetaryValue || isBenefitOrCompensation) && item.Amount <= 0)
        {
            return "Amount must be a positive number for monetary Benefit/Compensation entries.";
        }

        return null;
    }

    public static string? ValidateAttributeValue(ParameterDataType dataType, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "Attribute value is required.";
        }

        var candidate = value.Trim();
        var isValid = dataType switch
        {
            ParameterDataType.Text => true,
            ParameterDataType.Boolean => bool.TryParse(candidate, out _),
            ParameterDataType.Integer => int.TryParse(candidate, NumberStyles.Integer, CultureInfo.InvariantCulture, out _),
            ParameterDataType.Decimal => decimal.TryParse(candidate, NumberStyles.Number, CultureInfo.InvariantCulture, out _),
            ParameterDataType.Date => DateOnly.TryParse(candidate, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out _),
            _ => false
        };

        return isValid ? null : $"{dataType} value is invalid.";
    }

    public static bool IsPositiveAmount(string? value) =>
        decimal.TryParse(value?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) && amount > 0;

    private static string NormalizeValueType(string? valueType)
    {
        var normalized = valueType?.Trim();
        if (string.Equals(normalized, "NonCash", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Non-Cash", StringComparison.OrdinalIgnoreCase))
        {
            return "Non-Cash";
        }

        if (string.Equals(normalized, "NonQuantifiable", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Non-Quantifiable", StringComparison.OrdinalIgnoreCase))
        {
            return "Non-Quantifiable";
        }

        return string.IsNullOrWhiteSpace(normalized) ? "Cash" : normalized;
    }
}
