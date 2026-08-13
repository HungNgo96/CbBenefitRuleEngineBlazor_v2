using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface ICatalogService
{
    Task<PagedResult<BenefitCatalog>> SearchBenefitsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<BenefitCatalog?> GetBenefitAsync(Guid id, CancellationToken cancellationToken);
    Task<BenefitCatalog> SaveBenefitAsync(BenefitCatalog item, CancellationToken cancellationToken);
    Task DeleteBenefitAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<CompensationCatalog>> SearchCompensationsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<CompensationCatalog> SaveCompensationAsync(CompensationCatalog item, CancellationToken cancellationToken);
    Task DeleteCompensationAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<ParameterDefinition>> SearchParametersAsync(PageQuery query, CancellationToken cancellationToken);
    Task<ParameterDefinition> SaveParameterAsync(ParameterDefinition item, CancellationToken cancellationToken);
    Task<PagedResult<ElementMapping>> SearchElementMappingsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<ElementMapping> SaveElementMappingAsync(ElementMapping item, CancellationToken cancellationToken);
}
