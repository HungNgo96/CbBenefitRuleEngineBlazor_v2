namespace CbBenefitRuleEngineBlazor.Domain.Enums;

public enum ScheduleOccurs
{
    Once,
    Recurring,
    Manual
}

public enum RecurringPattern
{
    Daily,
    Weekly,
    Monthly,
    Yearly
}

public enum SyncResultStatus
{
    Success,
    Skipped,
    Failed,
    ConflictNeedsResolution
}

public enum PayoutStatus
{
    Pending,
    Calculated,
    Adjusted
}
