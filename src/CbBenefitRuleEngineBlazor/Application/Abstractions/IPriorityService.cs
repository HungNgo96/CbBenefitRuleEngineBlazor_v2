using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IPriorityService
{
    Task<IReadOnlyList<RulePrioritySet>> GetAllAsync(CancellationToken cancellationToken);
    Task<RulePrioritySet> SaveAsync(RulePrioritySet value, CancellationToken cancellationToken);
}
