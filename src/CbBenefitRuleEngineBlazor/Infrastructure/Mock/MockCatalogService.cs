using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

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

        lock (_store.SyncRoot)
        {
            var normalized = NormalizeParameter(item);
            ValidateParameter(normalized);
            var duplicate = _store.Parameters.FirstOrDefault(parameter =>
                parameter.Id != normalized.Id &&
                string.Equals(parameter.Code.Trim(), normalized.Code, StringComparison.OrdinalIgnoreCase));
            if (duplicate is not null)
            {
                throw new InvalidOperationException($"Parameter Code '{normalized.Code}' already exists.");
            }

            var existing = _store.Parameters.FirstOrDefault(parameter => parameter.Id == normalized.Id);
            if (existing is { IsReferenced: true } &&
                !string.Equals(existing.DataCategory, normalized.DataCategory, StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Data Category cannot be changed because the parameter is referenced.");
            }

            var saved = normalized.Id == Guid.Empty ? CopyWithId(normalized, Guid.NewGuid()) : normalized;
            Replace(_store.Parameters, saved);
            return Task.FromResult(saved);
        }
    }

    public Task<PagedResult<ElementMapping>> SearchElementMappingsAsync(PageQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            return Task.FromResult(Page(_store.ElementMappings, query, item =>
                $"{item.CriteriaCode} {item.CriteriaName} {item.DataType} {item.ValueType} {item.Picklist} {item.Module} {item.Function} {item.Note}"));
        }
    }

    public Task<ElementMapping> SaveElementMappingAsync(ElementMapping item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var normalized = NormalizeElementMapping(item);
            ValidateElementMapping(normalized);
            var duplicate = _store.ElementMappings.FirstOrDefault(mapping =>
                mapping.Id != normalized.Id &&
                string.Equals(mapping.CriteriaCode.Trim(), normalized.CriteriaCode, StringComparison.OrdinalIgnoreCase));
            if (duplicate is not null)
            {
                throw new InvalidOperationException($"Element Mapping for criterion '{normalized.CriteriaCode}' already exists.");
            }

            var saved = normalized.Id == Guid.Empty ? CopyWithId(normalized, Guid.NewGuid()) : normalized;
            Replace(_store.ElementMappings, saved);
            return Task.FromResult(saved);
        }
    }

    private static ParameterDefinition NormalizeParameter(ParameterDefinition item) => new()
    {
        Id = item.Id,
        Code = item.Code.Trim(),
        Name = item.Name.Trim(),
        Description = item.Description?.Trim(),
        ExternalSource = item.ExternalSource?.Trim(),
        EffectiveFrom = item.EffectiveFrom,
        DataCategory = NormalizeCategory(item.DataCategory),
        DataType = string.Equals(NormalizeCategory(item.DataCategory), "Boolean", StringComparison.Ordinal)
            ? item.DataType ?? ParameterDataType.Boolean
            : item.DataType,
        IsReferenced = item.IsReferenced,
        Status = item.Status
    };

    private static ElementMapping NormalizeElementMapping(ElementMapping item)
    {
        var rawValueType = item.ValueType?.Trim();
        var valueType = rawValueType switch
        {
            var value when string.Equals(value, "Picklist", StringComparison.OrdinalIgnoreCase) => "Picklist",
            var value when string.Equals(value, "ModuleCategory", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(value, "FunctionScreen", StringComparison.OrdinalIgnoreCase) => "ModuleCategory",
            var value when string.Equals(value, "Value", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(value, "FreeInput", StringComparison.OrdinalIgnoreCase) => "Value",
            var value => value
        };

        return new ElementMapping
        {
            Id = item.Id,
            CriteriaCode = item.CriteriaCode.Trim(),
            CriteriaName = item.CriteriaName?.Trim(),
            DataType = item.DataType?.Trim(),
            ValueType = valueType,
            Picklist = valueType == "Picklist" ? item.Picklist?.Trim() : null,
            Module = valueType == "ModuleCategory" ? item.Module?.Trim() : null,
            Function = valueType == "ModuleCategory" ? item.Function?.Trim() : null,
            FreeInputDataType = valueType == "Value" ? item.FreeInputDataType : null,
            Note = item.Note?.Trim(),
            Status = item.Status
        };
    }

    private static string? NormalizeCategory(string? category)
    {
        var value = category?.Trim();
        if (string.Equals(value, "Boolean", StringComparison.OrdinalIgnoreCase))
            return "Boolean";
        if (string.Equals(value, "Value", StringComparison.OrdinalIgnoreCase))
            return "Value";
        return value;
    }

    private static void ValidateParameter(ParameterDefinition item)
    {
        if (string.IsNullOrWhiteSpace(item.Code))
            throw new InvalidOperationException("Parameter Code is required.");
        if (string.IsNullOrWhiteSpace(item.Name))
            throw new InvalidOperationException("Parameter Name is required.");
        if (string.IsNullOrWhiteSpace(item.DataCategory))
            throw new InvalidOperationException("Data Category is required.");
        if (!string.Equals(item.DataCategory, "Boolean", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.DataCategory, "Value", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Data Category must be Boolean or Value.");
        if (item.EffectiveFrom is null)
            throw new InvalidOperationException("Effective Date is required.");

        if (string.Equals(item.DataCategory, "Value", StringComparison.OrdinalIgnoreCase) && item.DataType is null)
            throw new InvalidOperationException("Data Type is required.");

        if (string.Equals(item.DataCategory, "Boolean", StringComparison.OrdinalIgnoreCase) &&
            item.DataType != ParameterDataType.Boolean)
            throw new InvalidOperationException("Boolean parameters must use Boolean data type.");
    }

    private static void ValidateElementMapping(ElementMapping item)
    {
        if (string.IsNullOrWhiteSpace(item.CriteriaCode))
            throw new InvalidOperationException("Criteria is required.");
        if (string.IsNullOrWhiteSpace(item.ValueType))
            throw new InvalidOperationException("Value Type is required.");
        if (!string.Equals(item.ValueType, "Picklist", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.ValueType, "ModuleCategory", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.ValueType, "FunctionScreen", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.ValueType, "Value", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.ValueType, "FreeInput", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Value Type is invalid.");

        if (string.Equals(item.ValueType, "Picklist", StringComparison.OrdinalIgnoreCase) &&
            string.IsNullOrWhiteSpace(item.Picklist))
            throw new InvalidOperationException("Picklist is required.");

        if ((string.Equals(item.ValueType, "ModuleCategory", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(item.ValueType, "FunctionScreen", StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(item.Module) || string.IsNullOrWhiteSpace(item.Function)))
            throw new InvalidOperationException("Module and Function are required.");

        if ((string.Equals(item.ValueType, "Value", StringComparison.OrdinalIgnoreCase) ||
             string.Equals(item.ValueType, "FreeInput", StringComparison.OrdinalIgnoreCase)) &&
            item.FreeInputDataType is null)
            throw new InvalidOperationException("Free-input data type is required.");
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
        ExternalSource = item.ExternalSource,
        EffectiveFrom = item.EffectiveFrom,
        DataCategory = item.DataCategory,
        DataType = item.DataType,
        IsReferenced = item.IsReferenced,
        Status = item.Status
    };

    private static ElementMapping CopyWithId(ElementMapping item, Guid id) => new()
    {
        Id = id,
        CriteriaCode = item.CriteriaCode,
        CriteriaName = item.CriteriaName,
        DataType = item.DataType,
        ValueType = item.ValueType,
        Picklist = item.Picklist,
        Module = item.Module,
        Function = item.Function,
        FreeInputDataType = item.FreeInputDataType,
        Note = item.Note,
        Status = item.Status
    };
}
