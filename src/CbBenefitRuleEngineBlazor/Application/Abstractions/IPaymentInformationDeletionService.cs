namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IPaymentInformationDeletionService
{
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
