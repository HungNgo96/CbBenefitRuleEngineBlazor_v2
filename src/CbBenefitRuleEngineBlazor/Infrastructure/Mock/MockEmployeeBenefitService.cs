using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using CbBenefitRuleEngineBlazor.Application.Validation;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public sealed class MockEmployeeBenefitService : IEmployeeBenefitService
{
    private readonly InMemoryAppStore _store;

    public MockEmployeeBenefitService(InMemoryAppStore store)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
    }

    public Task<PagedResult<EmployeeBenefit>> SearchAsync(
        EmployeeBenefitSearchQuery query,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            IEnumerable<Employee> employees = _store.Employees;
            employees = FilterEmployees(employees, query);
            var filtered = employees.Select(employee => CreateSummary(employee, _store.EmployeeBenefits)).ToList();
            var page = query.Page < 1 ? 1 : query.Page;
            var pageSize = query.PageSize < 1 ? 25 : query.PageSize;
            var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToArray();
            return Task.FromResult(new PagedResult<EmployeeBenefit>(items, filtered.Count, page, pageSize));
        }
    }

    public Task<EmployeeBenefitDetailModel?> GetEmployeeDetailAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_store.SyncRoot)
        {
            var employee = _store.Employees.FirstOrDefault(item => item.Id == employeeId);
            if (employee is null)
            {
                return Task.FromResult<EmployeeBenefitDetailModel?>(null);
            }

            var benefits = _store.EmployeeBenefits
                .Where(item => string.Equals(item.EmployeeId, employee.EmployeeId ?? employee.EmployeeCode, StringComparison.OrdinalIgnoreCase))
                .ToArray();
            var employeeKey = employee.EmployeeId ?? employee.EmployeeCode;
            var attributes = _store.EmployeeBenefitAttributes
                .Where(item => string.Equals(item.EmployeeId, employeeKey, StringComparison.OrdinalIgnoreCase))
                .ToArray();

            var detail = new EmployeeBenefitDetailModel
            {
                Employee = employee,
                Benefits = benefits,
                Attributes = attributes,
                Trend = CreateTrend(benefits)
            };
            return Task.FromResult<EmployeeBenefitDetailModel?>(detail);
        }
    }

    public Task<EmployeeBenefit> SaveAsync(EmployeeBenefit item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var employee = FindEmployee(item.EmployeeId)
                ?? throw new InvalidOperationException($"Employee '{item.EmployeeId}' was not found.");
            if (string.IsNullOrWhiteSpace(item.Element))
            {
                throw new InvalidOperationException("Element is required.");
            }

            var validationError = EmployeeBenefitValidation.ValidateBenefit(item);
            if (validationError is not null)
            {
                throw new InvalidOperationException(validationError);
            }

            var saved = CopyBenefit(item, employee);
            var index = _store.EmployeeBenefits.FindIndex(existing => existing.Id == saved.Id && saved.Id != Guid.Empty);
            if (index >= 0)
            {
                _store.EmployeeBenefits[index] = saved;
            }
            else
            {
                _store.EmployeeBenefits.Add(saved);
            }

            return Task.FromResult(saved);
        }
    }

    public Task<EmployeeBenefitAttribute> SaveAttributeAsync(
        EmployeeBenefitAttribute item,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        cancellationToken.ThrowIfCancellationRequested();

        lock (_store.SyncRoot)
        {
            var employee = FindEmployee(item.EmployeeId)
                ?? throw new InvalidOperationException($"Employee '{item.EmployeeId}' was not found.");
            var parameter = _store.Parameters.FirstOrDefault(candidate =>
                string.Equals(candidate.Code, item.ParameterCode, StringComparison.OrdinalIgnoreCase));
            if (parameter is null)
            {
                throw new InvalidOperationException($"Parameter '{item.ParameterCode}' was not found.");
            }

            var validationError = EmployeeBenefitValidation.ValidateAttributeValue(
                parameter.DataType ?? ParameterDataType.Text,
                item.Value);
            if (validationError is not null)
            {
                throw new InvalidOperationException(validationError);
            }

            var saved = new EmployeeBenefitAttribute
            {
                Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
                EmployeeId = employee.EmployeeId ?? employee.EmployeeCode,
                EmployeeName = employee.FullName,
                ParameterCode = parameter.Code,
                ParameterName = parameter.Name,
                DataType = parameter.DataType ?? ParameterDataType.Text,
                Value = item.Value?.Trim() ?? string.Empty,
                StartDate = item.StartDate,
                EndDate = item.EndDate,
                Note = item.Note?.Trim(),
                Status = item.Status
            };

            var index = _store.EmployeeBenefitAttributes.FindIndex(existing => existing.Id == saved.Id);
            if (index >= 0)
            {
                _store.EmployeeBenefitAttributes[index] = saved;
            }
            else
            {
                _store.EmployeeBenefitAttributes.Add(saved);
            }

            return Task.FromResult(saved);
        }
    }

    private Employee? FindEmployee(string employeeId) => _store.Employees.FirstOrDefault(employee =>
        string.Equals(employee.EmployeeId, employeeId, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(employee.EmployeeCode, employeeId, StringComparison.OrdinalIgnoreCase));

    private static IEnumerable<Employee> FilterEmployees(
        IEnumerable<Employee> employees,
        EmployeeBenefitSearchQuery query)
    {
        if (!string.IsNullOrWhiteSpace(query.EmployeeId))
        {
            employees = employees.Where(item => Contains(item.EmployeeId ?? item.EmployeeCode, query.EmployeeId));
        }
        if (!string.IsNullOrWhiteSpace(query.FullName))
        {
            employees = employees.Where(item => Contains(item.FullName, query.FullName));
        }
        if (!string.IsNullOrWhiteSpace(query.Email))
        {
            employees = employees.Where(item => Contains(item.Email, query.Email));
        }
        if (!string.IsNullOrWhiteSpace(query.Account))
        {
            employees = employees.Where(item => Contains(item.Account, query.Account));
        }
        if (!string.IsNullOrWhiteSpace(query.Phone))
        {
            employees = employees.Where(item => Contains(item.Phone, query.Phone));
        }
        if (!string.IsNullOrWhiteSpace(query.NationalId))
        {
            employees = employees.Where(item => Contains(item.NationalId, query.NationalId));
        }
        if (query.DateOfBirth is not null)
        {
            employees = employees.Where(item => item.DateOfBirth == query.DateOfBirth);
        }

        return employees;
    }

    private static bool Contains(string? value, string search) =>
        (value ?? string.Empty).Contains(search, StringComparison.OrdinalIgnoreCase);

    private static EmployeeBenefit CreateSummary(Employee employee, IEnumerable<EmployeeBenefit> benefits)
    {
        var employeeKey = employee.EmployeeId ?? employee.EmployeeCode;
        var employeeBenefits = benefits.Where(item =>
            string.Equals(item.EmployeeId, employeeKey, StringComparison.OrdinalIgnoreCase)).ToArray();
        return new EmployeeBenefit
        {
            Id = employee.Id,
            EmployeeId = employeeKey,
            EmployeeName = employee.FullName,
            DateOfBirth = employee.DateOfBirth,
            Company = employee.Company,
            Department = employee.Department,
            Position = employee.Position,
            EmployeeGroup = employee.EmploymentStatus,
            Amount = employeeBenefits.Sum(item => item.Amount),
            ValueType = "Summary",
            Note = $"Cash:{employeeBenefits.Where(item => item.ValueType == "Cash").Sum(item => item.Amount)}|NonCash:{employeeBenefits.Where(item => item.ValueType == "Non-Cash").Sum(item => item.Amount)}",
            Status = employee.Status
        };
    }

    private static EmployeeBenefit CopyBenefit(EmployeeBenefit item, Employee employee) => new()
    {
        Id = item.Id == Guid.Empty ? Guid.NewGuid() : item.Id,
        EmployeeId = employee.EmployeeId ?? employee.EmployeeCode,
        EmployeeName = employee.FullName,
        DateOfBirth = employee.DateOfBirth,
        Company = employee.Company,
        Department = employee.Department,
        Position = employee.Position,
        EmployeeGroup = item.EmployeeGroup ?? employee.EmploymentStatus,
        Type = item.Type,
        ElementCode = item.ElementCode?.Trim() ?? string.Empty,
        Element = item.Element.Trim(),
        Amount = NormalizeValueType(item.ValueType) == "Non-Quantifiable" ? 0 : item.Amount,
        Currency = string.IsNullOrWhiteSpace(item.Currency) ? "VND" : item.Currency,
        ValueType = NormalizeValueType(item.ValueType),
        HaveDecision = item.HaveDecision,
        Note = item.Note?.Trim(),
        EffectiveStartDate = item.EffectiveStartDate,
        EffectiveEndDate = item.EffectiveEndDate,
        Status = item.Status
    };

    private static string NormalizeValueType(string valueType)
    {
        var normalized = valueType?.Trim();
        if (string.Equals(normalized, "NonCash", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Non-Cash", StringComparison.OrdinalIgnoreCase))
        {
            return "Non-Cash";
        }

        if (string.Equals(normalized, "NonQuantifiable", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(normalized, "Non-Quantifiable", StringComparison.OrdinalIgnoreCase))
        {
            return "Non-Quantifiable";
        }

        return string.IsNullOrWhiteSpace(normalized) ? "Cash" : normalized;
    }

    private static IReadOnlyList<EmployeeBenefitTrendPoint> CreateTrend(IReadOnlyList<EmployeeBenefit> benefits)
    {
        var cash = benefits.Where(item => item.ValueType == "Cash").Sum(item => item.Amount);
        var nonCash = benefits.Where(item => item.ValueType == "Non-Cash").Sum(item => item.Amount);
        return
        [
            new("Tháng 05/2026", Math.Round(cash * .92m), Math.Round(nonCash * .88m)),
            new("Tháng 06/2026", cash, nonCash)
        ];
    }
}
