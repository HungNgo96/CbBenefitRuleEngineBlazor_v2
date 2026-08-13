using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class InMemoryAppStore
{
    internal object SyncRoot { get; } = new();
    internal List<BenefitCatalog> Benefits { get; } = MockSeedData.CreateBenefits().ToList();
    internal List<CompensationCatalog> Compensations { get; } = MockSeedData.CreateCompensations().ToList();
    internal List<ParameterDefinition> Parameters { get; } = MockSeedData.CreateParameters().ToList();
    internal List<ElementMapping> ElementMappings { get; } = MockSeedData.CreateElementMappings().ToList();
    internal List<Employee> Employees { get; } = MockSeedData.CreateEmployees().ToList();
}
