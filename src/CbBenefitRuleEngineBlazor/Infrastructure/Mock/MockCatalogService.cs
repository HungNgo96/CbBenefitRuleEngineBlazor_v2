using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockCatalogService : ICatalogService
{
    private readonly InMemoryAppStore _store;

    public MockCatalogService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<PagedResult<BenefitCatalog>> SearchBenefitsAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            return Task.FromResult(Page(_store.Benefits, query, item =>
                $"{item.Code} {item.Name} {item.ShortName} {item.LongName}"));
        }
    }

    public Task<BenefitCatalog?> GetBenefitAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(_store.Benefits.FirstOrDefault(item => item.Id == id));
        }
    }

    public Task<BenefitCatalog> SaveBenefitAsync(BenefitCatalog item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();
        var saved = item.Id == Guid.Empty ? CopyWithId(item, Guid.NewGuid()) : item;

        lock (_store.SyncRoot)
        {
            Replace(_store.Benefits, saved);
        }

        return Task.FromResult(saved);
    }

    public Task DeleteBenefitAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            _store.Benefits.RemoveAll(item => item.Id == id);
        }

        return Task.CompletedTask;
    }

    public Task<PagedResult<CompensationCatalog>> SearchCompensationsAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(Page(_store.Compensations, query, item =>
                $"{item.Code} {item.Name} {item.ShortName} {item.LongName}"));
        }
    }

    public Task<CompensationCatalog> SaveCompensationAsync(CompensationCatalog item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();
        var saved = item.Id == Guid.Empty ? CopyWithId(item, Guid.NewGuid()) : item;
        lock (_store.SyncRoot)
        {
            Replace(_store.Compensations, saved);
        }

        return Task.FromResult(saved);
    }

    public Task DeleteCompensationAsync(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            _store.Compensations.RemoveAll(item => item.Id == id);
        }

        return Task.CompletedTask;
    }

    public Task<PagedResult<ParameterDefinition>> SearchParametersAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(Page(_store.Parameters, query, item =>
                $"{item.Code} {item.Name} {item.Description}"));
        }
    }

    public Task<ParameterDefinition> SaveParameterAsync(ParameterDefinition item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();
        var saved = item.Id == Guid.Empty ? CopyWithId(item, Guid.NewGuid()) : item;
        lock (_store.SyncRoot)
        {
            Replace(_store.Parameters, saved);
        }

        return Task.FromResult(saved);
    }

    public Task<PagedResult<ElementMapping>> SearchElementMappingsAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(Page(_store.ElementMappings, query, item =>
                $"{item.CriteriaCode} {item.CriteriaName} {item.ValueType} {item.Picklist} {item.Module} {item.Function}"));
        }
    }

    public Task<ElementMapping> SaveElementMappingAsync(ElementMapping item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();
        var saved = item.Id == Guid.Empty ? CopyWithId(item, Guid.NewGuid()) : item;
        lock (_store.SyncRoot)
        {
            Replace(_store.ElementMappings, saved);
        }

        return Task.FromResult(saved);
    }

    private static PagedResult<T> Page<T>(
        IReadOnlyCollection<T> source,
        PageQuery query,
        Func<T, string> searchText)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize < 1 ? 25 : query.PageSize;
        var filtered = string.IsNullOrWhiteSpace(query.Search)
            ? source.ToList()
            : source.Where(item => searchText(item).Contains(query.Search, StringComparison.OrdinalIgnoreCase)).ToList();
        var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToArray();

        return new PagedResult<T>(items, filtered.Count, page, pageSize);
    }

    private static void Replace<T>(List<T> items, T value) where T : class
    {
        var index = items.FindIndex(item => item switch
        {
            BenefitCatalog benefit when value is BenefitCatalog replacement => benefit.Id == replacement.Id,
            CompensationCatalog compensation when value is CompensationCatalog replacement => compensation.Id == replacement.Id,
            ParameterDefinition parameter when value is ParameterDefinition replacement => parameter.Id == replacement.Id,
            ElementMapping mapping when value is ElementMapping replacement => mapping.Id == replacement.Id,
            _ => false
        });

        if (index >= 0)
        {
            items[index] = value;
        }
        else
        {
            items.Add(value);
        }
    }

    private static BenefitCatalog CopyWithId(BenefitCatalog item, Guid id) => new()
    {
        Id = id,
        Code = item.Code,
        Name = item.Name,
        ShortName = item.ShortName,
        LongName = item.LongName,
        BenefitType = item.BenefitType,
        Country = item.Country,
        Companies = item.Companies,
        Frequency = item.Frequency,
        EntryType = item.EntryType,
        TaxCalculation = item.TaxCalculation,
        TaxAmount = item.TaxAmount,
        InsuranceContribution = item.InsuranceContribution,
        Wellbeing = item.Wellbeing,
        SubWellbeing = item.SubWellbeing,
        BenefitUnitGroup = item.BenefitUnitGroup,
        BenefitUnit = item.BenefitUnit,
        MappingType = item.MappingType,
        MappingElement = item.MappingElement,
        Status = item.Status,
        EffectiveFrom = item.EffectiveFrom,
        EffectiveTo = item.EffectiveTo
    };

    private static CompensationCatalog CopyWithId(CompensationCatalog item, Guid id) => new()
    {
        Id = id,
        Code = item.Code,
        Name = item.Name,
        ShortName = item.ShortName,
        LongName = item.LongName,
        Country = item.Country,
        CashType = item.CashType,
        Frequency = item.Frequency,
        EntryType = item.EntryType,
        TaxCalculation = item.TaxCalculation,
        TaxAmount = item.TaxAmount,
        InsuranceContribution = item.InsuranceContribution,
        Wellbeing = item.Wellbeing,
        SubWellbeing = item.SubWellbeing,
        BenefitUnitGroup = item.BenefitUnitGroup,
        BenefitUnit = item.BenefitUnit,
        Companies = item.Companies,
        MappingType = item.MappingType,
        MappingElements = item.MappingElements,
        Status = item.Status,
        EffectiveFrom = item.EffectiveFrom,
        EffectiveTo = item.EffectiveTo
    };

    private static ParameterDefinition CopyWithId(ParameterDefinition item, Guid id) => new()
    {
        Id = id,
        Code = item.Code,
        Name = item.Name,
        Description = item.Description,
        DataCategory = item.DataCategory,
        DataType = item.DataType,
        Status = item.Status
    };

    private static ElementMapping CopyWithId(ElementMapping item, Guid id) => new()
    {
        Id = id,
        CriteriaCode = item.CriteriaCode,
        CriteriaName = item.CriteriaName,
        ValueType = item.ValueType,
        Picklist = item.Picklist,
        Module = item.Module,
        Function = item.Function,
        FreeInputDataType = item.FreeInputDataType,
        Note = item.Note,
        Status = item.Status
    };
}
