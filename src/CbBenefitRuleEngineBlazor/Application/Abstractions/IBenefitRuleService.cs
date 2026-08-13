using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IBenefitRuleService
{
    Task<PagedResult<BenefitRuleListItem>> SearchAsync(PageQuery query, CancellationToken cancellationToken);
    Task<BenefitRule?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<BenefitRule> SaveDraftAsync(BenefitRule rule, CancellationToken cancellationToken);
    Task ActivateAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<DryRunResult> DryRunAsync(Guid ruleId, string employeeId, CancellationToken cancellationToken);
}
