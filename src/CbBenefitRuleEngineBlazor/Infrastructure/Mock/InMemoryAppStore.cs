using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class InMemoryAppStore
{
    internal object SyncRoot { get; } = new();
    internal List<BenefitCatalog> Benefits { get; }
    internal List<CompensationCatalog> Compensations { get; }
    internal List<ParameterDefinition> Parameters { get; }
    internal List<ElementMapping> ElementMappings { get; }
    internal List<Employee> Employees { get; }
    internal List<EmployeeBenefit> EmployeeBenefits { get; }
    internal List<EmployeeBenefitAttribute> EmployeeBenefitAttributes { get; }
    internal List<BenefitRule> BenefitRules { get; }
    internal List<RulePrioritySet> PrioritySets { get; }
    internal List<PaymentInformation> PaymentInformations { get; }

    public InMemoryAppStore()
    {
        Benefits = MockSeedData.CreateBenefits().ToList();
        Compensations = MockSeedData.CreateCompensations().ToList();
        Parameters = MockSeedData.CreateParameters().ToList();
        ElementMappings = MockSeedData.CreateElementMappings().ToList();
        Employees = MockSeedData.CreateEmployees().ToList();
        EmployeeBenefits = MockSeedData.CreateEmployeeBenefits().ToList();
        EmployeeBenefitAttributes = MockSeedData.CreateEmployeeBenefitAttributes().ToList();
        BenefitRules = MockSeedData.CreateBenefitRules().ToList();
        PrioritySets = MockSeedData.CreatePrioritySets().ToList();
        PaymentInformations = MockSeedData.CreatePaymentInformations(BenefitRules).ToList();
    }
}
