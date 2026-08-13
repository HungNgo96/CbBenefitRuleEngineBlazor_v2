using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Application.Abstractions;

public interface IPaymentInformationService
{
    Task<IReadOnlyList<PaymentInformation>> GetByRuleAsync(Guid ruleId, CancellationToken cancellationToken);
    Task<PaymentInformation> SaveAsync(PaymentInformation value, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}
