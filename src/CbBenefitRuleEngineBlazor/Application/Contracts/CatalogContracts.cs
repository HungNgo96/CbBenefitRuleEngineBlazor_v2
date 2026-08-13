using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Contracts;

public sealed record BenefitCatalogContract(BenefitCatalog Item);
public sealed record CompensationCatalogContract(CompensationCatalog Item);
public sealed record ParameterDefinitionContract(ParameterDefinition Item);
public sealed record ElementMappingContract(ElementMapping Item);
