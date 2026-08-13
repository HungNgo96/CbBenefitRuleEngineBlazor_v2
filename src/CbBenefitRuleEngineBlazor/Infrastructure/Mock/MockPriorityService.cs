using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Validation;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockPriorityService : IPriorityService
{
    private readonly InMemoryAppStore _store;

    public MockPriorityService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<IReadOnlyList<RulePrioritySet>> GetAllAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult<IReadOnlyList<RulePrioritySet>>(_store.PrioritySets.Select(Clone).ToArray());
        }
    }

    public Task<RulePrioritySet> SaveAsync(RulePrioritySet value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        cancellationToken.ThrowIfCancellationRequested();
        var validation = PriorityValidator.Validate(value);
        if (!validation.IsValid)
            throw new InvalidOperationException(string.Join(" ", validation.Errors.Select(error => error.Message)));

        lock (_store.SyncRoot)
        {
            var saved = Clone(value);
            saved.Id = saved.Id == Guid.Empty ? Guid.NewGuid() : saved.Id;
            saved.Code = string.IsNullOrWhiteSpace(saved.Code)
                ? $"{saved.Id.ToString("N")[..8].ToUpperInvariant()}"
                : saved.Code.Trim();
            saved.UpdatedAt = DateTime.UtcNow;
            saved.UpdatedBy = "System User";
            var index = _store.PrioritySets.FindIndex(item => item.Id == saved.Id);
            if (index >= 0)
                _store.PrioritySets[index] = saved;
            else
                _store.PrioritySets.Insert(0, saved);
            return Task.FromResult(Clone(saved));
        }
    }

    private static RulePrioritySet Clone(RulePrioritySet source) => new()
    {
        Id = source.Id,
        Code = source.Code,
        Name = source.Name,
        MatchStrategy = source.MatchStrategy,
        Details = source.Details.Select(detail => new RulePriorityEntry
        {
            Id = detail.Id,
            RuleId = detail.RuleId,
            Rule = detail.Rule,
            Priority = detail.Priority
        }).ToList(),
        Note = source.Note,
        UpdatedAt = source.UpdatedAt,
        UpdatedBy = source.UpdatedBy
    };
}
