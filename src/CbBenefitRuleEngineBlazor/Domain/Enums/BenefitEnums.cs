namespace CbBenefitRuleEngineBlazor.Domain.Enums;

public enum BenefitType
{
    Cash,
    NonCashTaxable,
    NonCashNonTaxable
}

public enum RecordStatus
{
    Active,
    Inactive,
    Use = Active,
    NotUse = Inactive,
    Probation
}

public enum ParameterDataType
{
    Text,
    Integer,
    Decimal,
    Boolean,
    Date
}
