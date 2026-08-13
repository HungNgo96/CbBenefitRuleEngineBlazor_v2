# Task 3 Report: Domain contracts and in-memory mock layer

## Status

Implemented and committed as `7cb265f` (`feat: add domain contracts and mock data services`).

## Files

### Domain

- `src/CbBenefitRuleEngineBlazor/Domain/Enums/BenefitEnums.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Enums/RuleEnums.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Enums/ScheduleEnums.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/BenefitCatalog.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/CompensationCatalog.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/ParameterDefinition.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/ElementMapping.cs`
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/Employee.cs`

### Application

- `src/CbBenefitRuleEngineBlazor/Application/Contracts/PageQuery.cs`
- `src/CbBenefitRuleEngineBlazor/Application/Contracts/CatalogContracts.cs`
- `src/CbBenefitRuleEngineBlazor/Application/Abstractions/ICatalogService.cs`
- `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IEmployeeService.cs`

### Infrastructure and registration

- `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/InMemoryAppStore.cs`
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockCatalogService.cs`
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockEmployeeService.cs`
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockSeedData.cs`
- `src/CbBenefitRuleEngineBlazor/Program.cs`

### Tests

- `tests/CbBenefitRuleEngineBlazor.Tests/Unit/MockCatalogServiceTests.cs`

## Implementation summary

- Added the requested benefit, rule, schedule, sync, and payout enums.
- Added init-only catalog and employee entities, immutable paging/search contracts, and service abstractions.
- Added thread-safe singleton in-memory storage with CRUD/search services and cancellation checks.
- Seeded 5 benefits, 3 compensations, 6 parameters, 8 element mappings, and 5 employees, including all five named prototype records.
- Registered `InMemoryAppStore` as singleton and both mock services as scoped.
- Added CRUD, paging/search, seed-count, employee-search, and cancellation tests.

## Commands and outputs

### TDD red check

```text
dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~MockCatalogServiceTests --no-restore
```

Result: failed as expected before implementation because the Application, Domain, and Infrastructure namespaces did not exist.

### Focused tests

```text
dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~MockCatalogServiceTests --no-restore
```

Result: `Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7`.

### Full test suite

```text
dotnet test CbBenefitRuleEngineBlazor.sln --no-restore
```

Result: `Passed! - Failed: 0, Passed: 19, Skipped: 0, Total: 19`.

### Build

```text
dotnet build CbBenefitRuleEngineBlazor.sln --no-restore
```

Result: `Build succeeded. 0 Warning(s), 0 Error(s)`.

### Diff and source preservation checks

```text
git diff --check
git diff --cached --check
git status --short -- version_3
```

Result: no whitespace errors and no changes under `version_3`.

## Commits

- `7cb265f` — `feat: add domain contracts and mock data services`
- The report is committed separately after implementation verification.

## Concerns

- The mock layer is intentionally in-memory and process-local; persistence, validation rules, and production adapters remain future work.
- `RecordStatus` includes compatibility aliases for prototype `Use`/`NotUse` and employee `Probation` terminology; future domain work may refine these statuses.
- The report commit is separate from the implementation commit.

## Round 1 fix report

### Finding addressed

`MockEmployeeService.SearchEmployeesAsync` now applies `EmployeeCode`, `FullName`, and `Account` as independent optional filters combined with AND semantics. The existing free-text `Search` matching and cancellation check are preserved.

### Regression test

Added `EmployeeSearch_AppliesEmployeeCodeAndFullNameAsIndependentFilters`, which searches the seeded `FE-2204` employee with both `EmployeeCode = "FE-2204"` and `FullName = "Nguyễn Thị Hương"`.

### Commands and outputs

```text
dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~MockCatalogServiceTests --no-restore
```

Result: `Passed! - Failed: 0, Passed: 8, Skipped: 0, Total: 8`.

```text
dotnet test CbBenefitRuleEngineBlazor.sln --no-restore
```

Result: `Passed! - Failed: 0, Passed: 20, Skipped: 0, Total: 20`.

```text
dotnet build CbBenefitRuleEngineBlazor.sln --no-restore
```

Result: `Build succeeded. 0 Warning(s), 0 Error(s)`.

### Fix commit

- `0d2d0da` — `fix: apply employee search filters independently`
