# C&B Benefit Version 3 Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Xây dựng MVP Blazor Server end-to-end cho toàn bộ phạm vi C&B trong `version_3`, bắt đầu bằng UI prototype dùng mock services rồi thay bằng EF Core/SQL Server và Rule Engine thật.

**Architecture:** UI-first modular monolith. Razor pages/components giữ layout và flow của prototype, gọi application-service interfaces; phase đầu dùng in-memory mock implementations, phase sau thay bằng EF Core services và SQL Server mà không đổi UI contracts. Rule Engine, scheduler và adapter interfaces nằm ngoài component để có thể unit/integration test độc lập.

**Tech Stack:** .NET 8 Blazor Server/Interactive Server, C#, EF Core 8, SQL Server, xUnit, FluentAssertions, NSubstitute, EF Core SQLite cho test persistence, bUnit cho component tests.

## Global Constraints

- Ứng dụng phải là Blazor Server trên .NET 8 với Interactive Server render mode.
- Prototype HTML trong `version_3/` là baseline bắt buộc cho layout, navigation, label và interaction flow.
- MVP không tích hợp thật HR, Payroll, Attendance hoặc Scheduled Job Manager; các hệ thống này phải đi qua mock adapter interfaces.
- UI phase phải chạy được với in-memory mock services trước khi xây persistence.
- IF và Exclusion chỉ hỗ trợ condition phẳng kết hợp bằng `AND` hoặc `OR`; nested group chỉ hiển thị placeholder và không thực thi nested logic.
- `Sync Now` chỉ được phép khi Rule `Active`; `Dry Run` được phép với cả `Draft` và `Active` nhưng không ghi ERN thật.
- Cash lấy loại chi trả từ Benefit Master và bắt buộc Payment Information; Non-cash không tạo thông tin chi trả Payroll.
- ERN phải lưu `SourceRuleId`; idempotency key là `EmployeeId + SourceRuleId + BenefitId + ApplicablePeriod`.
- Priority nhỏ hơn thắng; trùng priority khi có conflict phải tạo trạng thái `ConflictNeedsResolution` và không tạo ERN.
- Cơ chế lock khi cùng Rule chạy đồng thời luôn bật; MVP hỗ trợ `Queue` và `Skip`.
- Ngày hiệu lực ERN ưu tiên ngày từ adapter, fallback về `BenefitRule.EffectiveDate`, rồi chuyển sang kỳ Payroll mở gần nhất nếu kỳ tương ứng đã khóa.
- Mọi business validation phải được kiểm tra lại ở application service, không chỉ ở component.
- Không dùng `.Result`, `.Wait()` hoặc `async void` trong application code.

---

## File map

### Tạo mới

- `CbBenefitRuleEngineBlazor.sln` — solution chứa app và test project.
- `src/CbBenefitRuleEngineBlazor/CbBenefitRuleEngineBlazor.csproj` — Blazor Server app và package references.
- `src/CbBenefitRuleEngineBlazor/Program.cs` — DI, render mode, persistence và endpoint setup.
- `src/CbBenefitRuleEngineBlazor/appsettings.json` — connection string và runtime options.
- `src/CbBenefitRuleEngineBlazor/appsettings.Development.json` — SQL Server development defaults.
- `src/CbBenefitRuleEngineBlazor/Domain/Enums/*.cs` — enum cho status, payment, schedule, result và payout.
- `src/CbBenefitRuleEngineBlazor/Domain/Entities/*.cs` — domain entities.
- `src/CbBenefitRuleEngineBlazor/Application/Contracts/*.cs` — immutable request/response/view contracts.
- `src/CbBenefitRuleEngineBlazor/Application/Abstractions/*.cs` — service và external adapter interfaces.
- `src/CbBenefitRuleEngineBlazor/Application/Services/*.cs` — application use cases.
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/*.cs` — in-memory store, seed data và mock adapters.
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/*.cs` — `CbBenefitDbContext`, configurations, repositories và migrations.
- `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/*.cs` — condition evaluator, priority resolver, idempotency và sync orchestrator.
- `src/CbBenefitRuleEngineBlazor/Infrastructure/Scheduling/*.cs` — schedule calculator, lock và hosted worker.
- `src/CbBenefitRuleEngineBlazor/Components/Layout/*.razor` — shell và navigation.
- `src/CbBenefitRuleEngineBlazor/Components/Shared/*.razor` — reusable UI controls.
- `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/*.razor` — catalog/configuration pages.
- `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/*.razor` — Rule pages and builder components.
- `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/*.razor` — employee pages.
- `src/CbBenefitRuleEngineBlazor/Components/Pages/Payout/*.razor` — Actual Payout pages.
- `tests/CbBenefitRuleEngineBlazor.Tests/CbBenefitRuleEngineBlazor.Tests.csproj` — test project.
- `tests/CbBenefitRuleEngineBlazor.Tests/Unit/*.cs` — domain/application unit tests.
- `tests/CbBenefitRuleEngineBlazor.Tests/Integration/*.cs` — EF and workflow integration tests.
- `tests/CbBenefitRuleEngineBlazor.Tests/Components/*.cs` — bUnit component tests.

### Không sửa prototype nguồn

Các file HTML trong `version_3/` chỉ dùng làm acceptance reference. Không nhúng JavaScript prototype vào production app và không chỉnh sửa tài liệu nguồn trong quá trình implement.

---

## Task 1: Bootstrap solution và test harness

**Files:**
- Create: `CbBenefitRuleEngineBlazor.sln`
- Create: `src/CbBenefitRuleEngineBlazor/CbBenefitRuleEngineBlazor.csproj`
- Create: `src/CbBenefitRuleEngineBlazor/Program.cs`
- Create: `src/CbBenefitRuleEngineBlazor/appsettings.json`
- Create: `src/CbBenefitRuleEngineBlazor/appsettings.Development.json`
- Create: `tests/CbBenefitRuleEngineBlazor.Tests/CbBenefitRuleEngineBlazor.Tests.csproj`
- Create: `tests/CbBenefitRuleEngineBlazor.Tests/GlobalUsings.cs`

**Interfaces:**
- Produces project root, `net8.0` app, `net8.0` test project và baseline `dotnet build`/`dotnet test` commands.

- [ ] **Step 1: Tạo solution và Blazor Server project**

```bash
dotnet new sln -n CbBenefitRuleEngineBlazor
dotnet new blazor -n CbBenefitRuleEngineBlazor -o src/CbBenefitRuleEngineBlazor --framework net8.0 --interactivity Server
dotnet sln CbBenefitRuleEngineBlazor.sln add src/CbBenefitRuleEngineBlazor/CbBenefitRuleEngineBlazor.csproj
```

- [ ] **Step 2: Tạo xUnit test project và add package references**

```bash
dotnet new xunit -n CbBenefitRuleEngineBlazor.Tests -o tests/CbBenefitRuleEngineBlazor.Tests --framework net8.0
dotnet sln CbBenefitRuleEngineBlazor.sln add tests/CbBenefitRuleEngineBlazor.Tests/CbBenefitRuleEngineBlazor.Tests.csproj
dotnet add tests/CbBenefitRuleEngineBlazor.Tests reference src/CbBenefitRuleEngineBlazor/CbBenefitRuleEngineBlazor.csproj
dotnet add src/CbBenefitRuleEngineBlazor package Microsoft.EntityFrameworkCore.SqlServer --version 8.0.0
dotnet add src/CbBenefitRuleEngineBlazor package Microsoft.EntityFrameworkCore.Design --version 8.0.0
dotnet add tests/CbBenefitRuleEngineBlazor.Tests package FluentAssertions --version 6.12.0
dotnet add tests/CbBenefitRuleEngineBlazor.Tests package NSubstitute --version 5.1.0
dotnet add tests/CbBenefitRuleEngineBlazor.Tests package Microsoft.EntityFrameworkCore.Sqlite --version 8.0.0
dotnet add tests/CbBenefitRuleEngineBlazor.Tests package bunit --version 1.30.0
```

- [ ] **Step 3: Cấu hình Interactive Server và connection string**

`Program.cs` phải có các dòng nền tảng sau:

```csharp
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.Run();
```

`appsettings.json` phải có:

```json
{
  "ConnectionStrings": {
    "CAndB": "Server=(localdb)\\MSSQLLocalDB;Database=CbBenefitRuleEngine;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

- [ ] **Step 4: Thêm smoke test và chạy baseline**

```csharp
public sealed class BootstrapTests
{
    [Fact]
    public void TestHarness_IsConfigured()
    {
        true.Should().BeTrue();
    }
}
```

Run: `dotnet build CbBenefitRuleEngineBlazor.sln` và `dotnet test CbBenefitRuleEngineBlazor.sln`.

Expected: build thành công và test PASS.

- [ ] **Step 5: Commit bootstrap**

```bash
git add CbBenefitRuleEngineBlazor.sln src tests
git commit -m "build: bootstrap Blazor Server app and tests"
```

---

## Task 2: Xây application shell và shared UI foundation

**Files:**
- Create/Modify: `src/CbBenefitRuleEngineBlazor/Components/App.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Layout/MainLayout.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Layout/NavMenu.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/DataTable.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/SearchPanel.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/AppModal.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/ConfirmDialog.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/ToastHost.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/LoadingState.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/EmptyState.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/ErrorState.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Shared/Pagination.razor`
- Create: `src/CbBenefitRuleEngineBlazor/wwwroot/css/app.css`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/SharedComponentTests.cs`

**Interfaces:**
- `DataTable<TItem>` nhận `IReadOnlyList<TItem> Items`, `RenderFragment<TItem> RowTemplate`, `RenderFragment HeaderTemplate` và `bool IsLoading`.
- `Pagination` nhận `int Page`, `int PageSize`, `int TotalItems`, phát event `EventCallback<int> PageChanged`.
- `ConfirmDialog` phát event `EventCallback<bool> DecisionMade`.

- [ ] **Step 1: Dựng shell theo prototype**

Giữ sidebar sections `C&B Configuration`, `Employee Benefit`, `Benefit Administration`; thêm breadcrumb và content slot trong `MainLayout.razor`. Đặt routes cho các trang sẽ được tạo ở các task sau.

- [ ] **Step 2: Viết component test cho loading, empty và confirmation state**

```csharp
[Fact]
public void ConfirmDialog_RaisesTrue_WhenOkClicked()
{
    using var ctx = new BunitContext();
    var decided = false;
    var cut = ctx.Render<ConfirmDialog>(p => p
        .Add(x => x.Title, "Delete")
        .Add(x => x.DecisionMade, EventCallback.Factory.Create<bool>(this, value => decided = value)));

    cut.Find("button.confirm").Click();

    decided.Should().BeTrue();
}
```

- [ ] **Step 3: Thêm CSS token và layout rules**

Tạo class dùng chung cho page header, toolbar, card, table, form grid, badge status, modal, toast và responsive breakpoint. Không copy nguyên JavaScript prototype; interaction do Blazor event handlers xử lý.

- [ ] **Step 4: Chạy component tests**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~SharedComponentTests`.

Expected: PASS.

- [ ] **Step 5: Commit UI foundation**

```bash
git add src/CbBenefitRuleEngineBlazor/Components src/CbBenefitRuleEngineBlazor/wwwroot tests/CbBenefitRuleEngineBlazor.Tests/Components
git commit -m "feat: add application shell and shared UI components"
```

---

## Task 3: Tạo domain contracts, enum và in-memory mock layer

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Enums/BenefitEnums.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Enums/RuleEnums.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Enums/ScheduleEnums.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/BenefitCatalog.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/CompensationCatalog.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/ParameterDefinition.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/ElementMapping.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/Employee.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Contracts/PageQuery.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Contracts/CatalogContracts.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/ICatalogService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IEmployeeService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/InMemoryAppStore.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockCatalogService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockEmployeeService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockSeedData.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Program.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Unit/MockCatalogServiceTests.cs`

**Interfaces:**

```csharp
public interface ICatalogService
{
    Task<PagedResult<BenefitCatalog>> SearchBenefitsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<BenefitCatalog?> GetBenefitAsync(Guid id, CancellationToken cancellationToken);
    Task<BenefitCatalog> SaveBenefitAsync(BenefitCatalog item, CancellationToken cancellationToken);
    Task DeleteBenefitAsync(Guid id, CancellationToken cancellationToken);
    Task<PagedResult<CompensationCatalog>> SearchCompensationsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<CompensationCatalog> SaveCompensationAsync(CompensationCatalog item, CancellationToken cancellationToken);
    Task<PagedResult<ParameterDefinition>> SearchParametersAsync(PageQuery query, CancellationToken cancellationToken);
    Task<ParameterDefinition> SaveParameterAsync(ParameterDefinition item, CancellationToken cancellationToken);
    Task<PagedResult<ElementMapping>> SearchElementMappingsAsync(PageQuery query, CancellationToken cancellationToken);
    Task<ElementMapping> SaveElementMappingAsync(ElementMapping item, CancellationToken cancellationToken);
}

public interface IEmployeeService
{
    Task<PagedResult<Employee>> SearchEmployeesAsync(EmployeeSearchQuery query, CancellationToken cancellationToken);
    Task<Employee?> GetEmployeeAsync(Guid id, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Định nghĩa enum và immutable contracts**

Dùng enum rõ ràng cho `BenefitType` (`Cash`, `NonCashTaxable`, `NonCashNonTaxable`), `RecordStatus`, `ParameterDataType`, `RuleStatus`, `ConditionOperator` (`In`, `Equals`), `LogicalOperator`, `ScheduleOccurs`, `RecurringPattern`, `SyncResultStatus` và `PayoutStatus`.

- [ ] **Step 2: Định nghĩa entity catalog và employee tối thiểu**

Dùng `sealed record` cho value-like contracts; entity dùng `sealed class` với `Guid Id`, explicit nullable properties và `init` cho dữ liệu tạo mới. Benefit phải chứa `BenefitType` để UI quyết định hiển thị Payment Information.

- [ ] **Step 3: Viết mock store và seed data**

Seed tối thiểu các dữ liệu trong prototype: 5 Benefit mẫu, 3 Compensation mẫu, 6 Parameter mẫu, 8 Element Mapping mẫu và 5 Employee mẫu, bao gồm `Thưởng Tháng 13`, `Voucher quà tặng`, `FPTcare – Bảo hiểm sức khỏe`, `Đồng phục công ty` và `Phụ cấp điện thoại`.

- [ ] **Step 4: Đăng ký mock services**

```csharp
builder.Services.AddSingleton<InMemoryAppStore>();
builder.Services.AddScoped<ICatalogService, MockCatalogService>();
builder.Services.AddScoped<IEmployeeService, MockEmployeeService>();
```

- [ ] **Step 5: Viết test CRUD mock service**

```csharp
[Fact]
public async Task SaveBenefitAsync_AddsBenefit_AndSearchReturnsIt()
{
    var sut = new MockCatalogService(new InMemoryAppStore());
    var benefit = MockSeedData.NewCashBenefit("B-TEST", "Test Benefit");

    await sut.SaveBenefitAsync(benefit, CancellationToken.None);
    var result = await sut.SearchBenefitsAsync(new PageQuery(1, 25, "Test"), CancellationToken.None);

    result.Items.Should().ContainSingle(x => x.Code == "B-TEST");
}
```

- [ ] **Step 6: Chạy test và commit mock foundation**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~MockCatalogServiceTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Program.cs tests
 git commit -m "feat: add domain contracts and mock data services"
```

---

## Task 4: Implement UI catalog — Benefit và Compensation

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/Benefit.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/BenefitForm.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/Compensation.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/CompensationForm.razor`
- Create: `tests/CbBenefitRuleEngineBlazor.Tests/Components/CatalogPageTests.cs`

**Interfaces:**
- Pages consume `ICatalogService`.
- `BenefitForm` nhận `BenefitCatalog? Model`, phát `EventCallback<BenefitCatalog> OnSave` và `EventCallback OnCancel`.
- `CompensationForm` dùng cùng pattern với `CompensationCatalog`.

- [ ] **Step 1: Viết component tests cho list, search và modal form**

```csharp
[Fact]
public void BenefitPage_ShowsCashBenefitType()
{
    using var ctx = new BunitContext();
    ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
    ctx.Services.AddSingleton<InMemoryAppStore>();

    var cut = ctx.Render<Benefit>();

    cut.Markup.Should().Contain("Thưởng Tháng 13");
    cut.Markup.Should().Contain("Cash");
}
```

- [ ] **Step 2: Dựng Benefit page theo `01_C&B_Danh_mục_Benefit_Ver1_4.html`**

Hiển thị toolbar Create, search field, bảng các cột Benefit Code, Country, Company, Short Name, Long Name, Frequency, Cash/Non-cash, Entry Type, Insurance Contribution, Wellbeing Factor, Benefit Unit Group, Benefit Unit, Mapping và Status. Form phải có validation cho Benefit Code, Company, Short Name, Long Name, Tax Calculation, Amount và Effective Date.

- [ ] **Step 3: Dựng Compensation page theo `02_C&B_Danh_mục_Compensation_Ver1_5.html`**

Tái sử dụng layout/form pattern nhưng giữ `Compensation Code`, `Type` và các option riêng của Compensation. Cascade Benefit Unit Group → Benefit Unit phải hoạt động bằng state của component.

- [ ] **Step 4: Kết nối save/delete/search với mock service**

Sau save đóng modal, reload page query và hiển thị toast `Saved`. Delete phải mở `ConfirmDialog`; cancel không thay đổi store.

- [ ] **Step 5: Chạy component tests và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~CatalogPageTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration tests/CbBenefitRuleEngineBlazor.Tests/Components/CatalogPageTests.cs
git commit -m "feat: add Benefit and Compensation catalog UI"
```

---

## Task 5: Implement Parameter và Element Mapping UI

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/Parameter.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/ParameterForm.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/ElementMapping.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration/ElementMappingForm.razor`
- Modify: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockCatalogService.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/ConfigurationPageTests.cs`

**Interfaces:**
- Consume `ICatalogService` methods for Parameter và Element Mapping.
- `ParameterDefinition.DataCategory` (`Boolean`, `Value`) controls whether `DataType` and value-format help text are shown.
- `ElementMapping.ValueType` (`Picklist`, `ModuleCategory`, `Value`) controls source-data fields.

- [ ] **Step 1: Viết failing tests cho conditional form fields**

```csharp
[Fact]
public void ParameterForm_ShowsDataType_WhenCategoryIsValue()
{
    using var ctx = new BunitContext();
    var cut = ctx.Render<ParameterForm>(p => p.Add(x => x.Model,
        MockSeedData.NewValueParameter("P-1", "KPI", ParameterDataType.Decimal)));

    cut.Find("select[name='data-type']").Should().NotBeNull();
}
```

- [ ] **Step 2: Dựng Parameter page theo `06_C&B_Danh muc Parameter (hưởng đãi ngộ)_Ver1.1.html`**

Implement fields Mã Parameter, Tên Parameter, Loại dữ liệu, Kiểu dữ liệu, Ngày hiệu lực, Trạng thái, Mô tả và Nguồn dữ liệu bên ngoài. Không cho đổi `DataCategory` khi mock store đánh dấu Parameter đang được Employee Benefit Attribute tham chiếu.

- [ ] **Step 3: Dựng Element Mapping page theo `08_Định nghĩa tiêu chí hệ thống (mapping).html`**

Implement source PR_105 fields, Value Type, Picklist selection, Module/Function selection và free-input data type. Chỉ hiển thị đúng nhóm source theo Value Type.

- [ ] **Step 4: Kết nối CRUD mock service và validation**

Required fields phải được kiểm tra ở form và service. Duplicate Parameter Code và duplicate Element Mapping cho cùng criterion phải trả failure result.

- [ ] **Step 5: Chạy test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ConfigurationPageTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Components/Pages/Configuration src/CbBenefitRuleEngineBlazor/Infrastructure/Mock tests
 git commit -m "feat: add Parameter and Element Mapping UI"
```

---

## Task 6: Implement Employee Benefit và Employee Attribute UI

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/EmployeeBenefit.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/EmployeeBenefitAttribute.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IEmployeeBenefitService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockEmployeeBenefitService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/EmployeeBenefit.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/EmployeeBenefitCompensation.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/EmployeeBenefitAttributes.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/EmployeeBenefitDetail.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Employee/EmployeeBenefitForm.razor`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/EmployeePageTests.cs`

**Interfaces:**

```csharp
public interface IEmployeeBenefitService
{
    Task<PagedResult<EmployeeBenefit>> SearchAsync(EmployeeBenefitSearchQuery query, CancellationToken cancellationToken);
    Task<EmployeeBenefitDetailModel?> GetEmployeeDetailAsync(Guid employeeId, CancellationToken cancellationToken);
    Task<EmployeeBenefit> SaveAsync(EmployeeBenefit item, CancellationToken cancellationToken);
    Task<EmployeeBenefitAttribute> SaveAttributeAsync(EmployeeBenefitAttribute item, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test cho search, detail và Parameter-driven attribute value**

```csharp
[Fact]
public async Task SearchAsync_FiltersByEmployeeId()
{
    var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
    var result = await sut.SearchAsync(new EmployeeBenefitSearchQuery("FE-2204", null, null), CancellationToken.None);

    result.Items.Should().OnlyContain(x => x.EmployeeId == "FE-2204");
}
```

- [ ] **Step 2: Dựng Employee Benefit search**

Theo `30_employee-benefit-Search_Ver1.2.html`, implement search Employee ID, Full Name, Email, Phone Number, National ID và Date of birth; bảng hiển thị Employee ID, Full Name, Date of Birth, Company, Department, Position, Cash, Non-Cash và Status.

- [ ] **Step 3: Dựng Employee Benefit & Compensation form**

Theo `24_employee-benefit_and_compensation.html`, implement Employee, Effective Start Date, Effective End Date, Type, Element, Amount, currency, Have Decision và Note.

- [ ] **Step 4: Dựng Employee Benefit Attributes**

Theo `07.C&B_Thuộc tính hưởng đãi ngộ theo nhân viên.html`, Parameter selection phải quyết định control/value type của Thuộc tính; implement Start Date, End Date, Note và trạng thái.

- [ ] **Step 5: Dựng Employee Detail**

Theo `40_EMPLOYEE-benefit-DETAIL_Ver1_6.html`, implement employee header, kỳ xem, tổng Cash, tổng Non-Cash, tổng đãi ngộ, trend placeholder bằng dữ liệu mock và các bảng Cash/Non-Cash/Non-Quantifiable. Nút Thêm khoản mở form với loại giá trị Cash, Non-Cash hoặc Non-Quantifiable.

- [ ] **Step 6: Chạy test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~EmployeePageTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain/Entities/EmployeeBenefit.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/EmployeeBenefitAttribute.cs src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Components/Pages/Employee tests
 git commit -m "feat: add employee benefit and detail UI"
```

---

## Task 7: Implement Benefit Rule editor và condition builder với mock state

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/BenefitRule.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleConditionGroup.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleCondition.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleResultAttribute.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Contracts/RuleContracts.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IBenefitRuleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockBenefitRuleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/BenefitRules.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/BenefitRuleDetail.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/BenefitRuleEditor.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/ConditionBuilder.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/ResultAttributeEditor.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/RulePreview.razor`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/RuleEditorTests.cs`

**Interfaces:**

```csharp
public interface IBenefitRuleService
{
    Task<PagedResult<BenefitRuleListItem>> SearchAsync(PageQuery query, CancellationToken cancellationToken);
    Task<BenefitRule?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<BenefitRule> SaveDraftAsync(BenefitRule rule, CancellationToken cancellationToken);
    Task ActivateAsync(Guid id, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
    Task<DryRunResult> DryRunAsync(Guid ruleId, string employeeId, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test cho add/remove condition, AND/OR và conditional THEN**

```csharp
[Fact]
public void ConditionBuilder_AddCondition_UpdatesRows()
{
    using var ctx = new BunitContext();
    var rule = MockSeedData.NewDraftRule();
    var cut = ctx.Render<ConditionBuilder>(p => p.Add(x => x.Group, rule.IfGroup));

    cut.Find("button.add-condition").Click();

    cut.FindAll("tr.condition-row").Count.Should().Be(2);
}
```

- [ ] **Step 2: Dựng Rule list/detail/editor theo `10_C&B_Benefit_Rule_MỚI_Ver1_9.html`**

List hiển thị Rule Code, Rule Name, Danh mục quy tắc, Benefit, Tần suất, Ngày hiệu lực, Trạng thái và Cập nhật lần cuối. Detail có toolbar Đóng, Lưu nháp, Đồng bộ ngay, Xóa rule và Kích hoạt theo trạng thái.

- [ ] **Step 3: Implement thông tin chung**

Fields gồm Tên Rule, Benefit áp dụng, Ngày hiệu lực, Mã Rule readonly, phạm vi Company/Legal Entity/Business Unit/Division/Department/Pay Group, tần suất hưởng và người phụ trách. Benefit selection phải lấy Benefit Type từ catalog mock.

- [ ] **Step 4: Implement IF và Exclusion builder**

Mỗi row có Criterion, Operator (`IN`, `=`), Value và remove action. Có toggle AND/OR, button Thêm điều kiện và nested-group placeholder disabled. Exclusion có switch bật/tắt; khi tắt không validate các row Exclusion.

- [ ] **Step 5: Implement THEN result attributes và AI preview**

Cho phép thêm/xóa row Attribute/Cách xác định/Value, bắt buộc ít nhất một row. Hiển thị Payment Information trigger dựa trên Benefit Type. AI preview dùng deterministic formatter mock, không gọi external AI.

- [ ] **Step 6: Implement draft/activate/delete state transitions**

`Save Draft` giữ trạng thái Draft; `Activate` validate full rule trước khi chuyển Active; `Sync Now` disabled khi Draft; Delete cần confirm. Không mutate original model trước khi user bấm Save.

- [ ] **Step 7: Chạy test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~RuleEditorTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain/Entities/BenefitRule.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleConditionGroup.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleCondition.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleResultAttribute.cs src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Components/Pages/Rules tests
 git commit -m "feat: add Benefit Rule editor and condition builder"
```

---

## Task 8: Implement Priority và Payment Information UI

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/RulePrioritySet.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/PaymentInformation.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IPriorityService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IPaymentInformationService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockPriorityService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockPaymentInformationService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/PrioritySettings.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/PaymentInformation.razor`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/PriorityPaymentTests.cs`

**Interfaces:**

```csharp
public interface IPriorityService
{
    Task<IReadOnlyList<RulePrioritySet>> GetAllAsync(CancellationToken cancellationToken);
    Task<RulePrioritySet> SaveAsync(RulePrioritySet value, CancellationToken cancellationToken);
}

public interface IPaymentInformationService
{
    Task<IReadOnlyList<PaymentInformation>> GetByRuleAsync(Guid ruleId, CancellationToken cancellationToken);
    Task<PaymentInformation> SaveAsync(PaymentInformation value, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test duplicate priority và Cash payment requirement**

```csharp
[Fact]
public void PriorityForm_RejectsDuplicatePriority()
{
    var set = MockSeedData.PrioritySetWithDuplicateValues();
    var result = PriorityValidator.Validate(set);
    result.Errors.Should().Contain(x => x.Code == "DuplicatePriority");
}
```

- [ ] **Step 2: Dựng Priority page theo `15_C&B_Thiết_lập_độ_ƯU_TIÊN_quy_tắc_đãi_ngộ_Ver1.1.html`**

Implement strategy FirstMatch, HighestPriority, AllMatch; drag/drop reorder rows; tự đánh số Priority từ 1; tô đỏ duplicate priority; thêm/xóa dòng và note.

- [ ] **Step 3: Dựng Payment Information theo `16_C&B_Thiết lập thông tin chi trả_Ver1.2.html`**

Implement Rule, condition group, organization scope, payment method, date range, On-cycle/Off-cycle, payroll sub-period, frequency và recurrence rule. Chặn duplicate Payment Information cho cùng Rule + condition group + scope.

- [ ] **Step 4: Tích hợp form Payment vào Rule editor**

Cash Benefit phải show và validate Payment Information; Non-cash phải ẩn card và bỏ qua validation.

- [ ] **Step 5: Chạy test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~PriorityPaymentTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain/Entities/RulePrioritySet.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/PaymentInformation.cs src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Components/Pages/Rules tests
 git commit -m "feat: add priority and payment information UI"
```

---

## Task 9: Implement Schedule wizard, dry-run preview và history UI

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleSchedule.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/SyncRun.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Contracts/ScheduleContracts.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IScheduleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockScheduleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/ScheduleWizard.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/SyncHistoryModal.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/DryRunModal.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Rules/StandaloneSchedule.razor`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/ScheduleTests.cs`

**Interfaces:**

```csharp
public interface IScheduleService
{
    Task<RuleSchedule?> GetByRuleAsync(Guid ruleId, CancellationToken cancellationToken);
    Task<RuleSchedule> SaveAsync(RuleSchedule schedule, CancellationToken cancellationToken);
    Task<IReadOnlyList<SyncRun>> GetHistoryAsync(Guid ruleId, CancellationToken cancellationToken);
    Task<DryRunResult> PreviewAsync(Guid ruleId, string employeeId, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test cho occurrence validation**

```csharp
[Theory]
[InlineData(ScheduleOccurs.Manual, false)]
[InlineData(ScheduleOccurs.Once, true)]
[InlineData(ScheduleOccurs.Recurring, true)]
public void ScheduleValidator_RequiresFirstOccurrenceUnlessManual(ScheduleOccurs occurs, bool expectedError)
{
    var schedule = MockSeedData.Schedule(occurs, firstOccurrence: null);
    var result = ScheduleValidator.Validate(schedule);
    result.Errors.Any(x => x.Code == "FirstOccurrenceRequired").Should().Be(expectedError);
}
```

- [ ] **Step 2: Dựng Schedule wizard theo `20_C&B_Thiet_lap_lich_dong_bo-Schedule_Ver1.1.html`**

Ba bước bắt buộc: Schedule Definition, Parameters, Schedule Occurrence. Hỗ trợ Once/Recurring/Manual, Daily/Weekly/Monthly/Yearly, Last of period, First Occurrence và Ending On; Manual ẩn First Occurrence; Recurring bắt buộc Ending On sau First Occurrence.

- [ ] **Step 3: Tích hợp popup Schedule vào Benefit Rule editor**

Hiển thị lịch hiện tại dạng summary, mở wizard từ Chỉnh sửa lịch trình và lưu mock schedule. Giữ link Xem lịch sử đồng bộ.

- [ ] **Step 4: Dựng Sync History modal**

Hiển thị Thời điểm, Nguồn, Gán mới, Bỏ qua, Loại trừ, Xung đột và Trạng thái. Với `Failed`, bốn cột số liệu hiển thị `–`; với `ConflictNeedsResolution`, status hiển thị `Xung đột — cần xử lý`.

- [ ] **Step 5: Dựng Dry Run modal**

Cho phép nhập/chọn một Employee kể cả Rule Draft; hiển thị preview Assigned/Excluded/Conflict/Skipped và đảm bảo mock service không persist EmployeeBenefit.

- [ ] **Step 6: Chạy test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ScheduleTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain/Entities/RuleSchedule.cs src/CbBenefitRuleEngineBlazor/Domain/Entities/SyncRun.cs src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Components/Pages/Rules tests
 git commit -m "feat: add schedule wizard dry-run and sync history UI"
```

---

## Task 10: Thay mock persistence bằng EF Core và SQL Server schema

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/CbBenefitDbContext.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EntityConfigurations.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfCatalogService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfEmployeeService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfEmployeeBenefitService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfBenefitRuleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/DesignTimeDbContextFactory.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/Migrations/*`
- Modify: `src/CbBenefitRuleEngineBlazor/Program.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/appsettings.json`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Integration/EfPersistenceTests.cs`

**Interfaces:**
- EF implementations phải implement các interfaces đã tạo trong Tasks 3, 6, 7, 8 và 9; component code không được tham chiếu `DbContext` trực tiếp.

- [ ] **Step 1: Viết integration test schema bằng SQLite**

```csharp
[Fact]
public async Task DbContext_PersistsBenefitAndRuleSource()
{
    await using var db = TestDb.CreateSqlite();
    db.Benefits.Add(MockSeedData.NewCashBenefit("B-1", "Benefit"));
    await db.SaveChangesAsync();

    (await db.Benefits.SingleAsync()).Code.Should().Be("B-1");
}
```

- [ ] **Step 2: Tạo DbContext và entity configurations**

Cấu hình unique index cho Benefit Code, Compensation Code, Parameter Code, Rule Code; index cho `EmployeeBenefit.SourceRuleId`, `EmployeeBenefit.ApplicablePeriod` và `SyncRun.RuleId + StartedAt`. Cấu hình decimal precision cho Amount và Payout values.

- [ ] **Step 3: Tạo migration và seed data**

```bash
dotnet ef migrations add InitialCreate --project src/CbBenefitRuleEngineBlazor --startup-project src/CbBenefitRuleEngineBlazor
dotnet ef database update --project src/CbBenefitRuleEngineBlazor --startup-project src/CbBenefitRuleEngineBlazor
```

Seed data phải tạo lại dữ liệu demo của `MockSeedData` bằng EF Core seeder, không phụ thuộc in-memory store.

- [ ] **Step 4: Viết EF services với async/cancellation**

Mọi query list dùng `AsNoTracking`, `ToListAsync(cancellationToken)` và trả về `PagedResult<T>`. Save dùng transaction khi ghi aggregate Rule hoặc EmployeeBenefit.

- [ ] **Step 5: Đổi DI từ mock sang EF**

```csharp
builder.Services.AddDbContextFactory<CbBenefitDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("CAndB")));
builder.Services.AddScoped<ICatalogService, EfCatalogService>();
builder.Services.AddScoped<IEmployeeService, EfEmployeeService>();
builder.Services.AddScoped<IEmployeeBenefitService, EfEmployeeBenefitService>();
builder.Services.AddScoped<IBenefitRuleService, EfBenefitRuleService>();
```

- [ ] **Step 6: Chạy persistence tests và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~EfPersistenceTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence src/CbBenefitRuleEngineBlazor/Program.cs src/CbBenefitRuleEngineBlazor/appsettings.json tests/CbBenefitRuleEngineBlazor.Tests/Integration
git commit -m "feat: add EF Core persistence and SQL Server schema"
```

---

## Task 11: Implement Rule Engine evaluation, priority, idempotency và effective date

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IEmployeeDataProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IPayrollPeriodProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IRuleEvaluator.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IRuleSyncService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Contracts/SyncContracts.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockEmployeeDataProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockPayrollPeriodProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/ConditionEvaluator.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/PriorityResolver.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/IdempotencyChecker.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/EffectiveDateResolver.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/RuleSyncService.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Unit/RuleEngineTests.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Integration/RuleSyncIntegrationTests.cs`

**Interfaces:**

```csharp
public interface IEmployeeDataProvider
{
    Task<IReadOnlyList<EmployeeSnapshot>> GetPopulationAsync(RuleScope scope, CancellationToken cancellationToken);
    Task<EmployeeSnapshot?> GetEmployeeAsync(string employeeId, CancellationToken cancellationToken);
}

public interface IPayrollPeriodProvider
{
    Task<PayrollPeriod> ResolvePeriodAsync(DateOnly effectiveDate, CancellationToken cancellationToken);
}

public interface IRuleEvaluator
{
    RuleEvaluationResult Evaluate(BenefitRule rule, EmployeeSnapshot employee);
}

public interface IRuleSyncService
{
    Task<SyncRunResult> SyncAsync(Guid ruleId, SyncTrigger trigger, CancellationToken cancellationToken);
    Task<DryRunResult> DryRunAsync(Guid ruleId, string employeeId, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết failing unit tests cho condition evaluator**

```csharp
[Theory]
[InlineData(LogicalOperator.And, true)]
[InlineData(LogicalOperator.Or, true)]
public void Evaluate_UsesGroupLogicalOperator(LogicalOperator operatorValue, bool expected)
{
    var rule = MockSeedData.RuleWithConditions(operatorValue);
    var employee = MockSeedData.EmployeeMatchingFirstCondition();

    var result = new ConditionEvaluator().Evaluate(rule, employee);

    result.IfMatched.Should().Be(expected);
}
```

- [ ] **Step 2: Implement `ConditionEvaluator`**

Support `IN` với comma-separated values và `=` với exact typed comparison cho text, integer, decimal, boolean và date. Return typed failure for unsupported criterion rather than treating it as match.

- [ ] **Step 3: Implement Exclusion evaluation**

Nếu `ExclusionEnabled` false, return not excluded. Nếu true, evaluate Exclusion group bằng cùng logical operator; excluded employee không đi tiếp đến result creation.

- [ ] **Step 4: Implement PriorityResolver**

Group matching active rules theo employee + benefit. Nếu results khác nhau và priority khác nhau, chọn priority nhỏ nhất; ghi losing rule vào `SyncRunItem` với `ConflictResolved`. Nếu priority bằng nhau, ghi `ConflictNeedsResolution` và không tạo ERN.

- [ ] **Step 5: Implement IdempotencyChecker**

Query active ERN theo `EmployeeId + SourceRuleId + BenefitId + ApplicablePeriod`; expose `Task<bool> ExistsAsync(...)`. Thêm unique database index tương ứng để bảo vệ race condition.

- [ ] **Step 6: Implement EffectiveDateResolver**

```csharp
public sealed record EffectiveDateResolution(DateOnly Date, string Source);

public interface IEffectiveDateResolver
{
    Task<EffectiveDateResolution> ResolveAsync(
        BenefitRule rule,
        EmployeeSnapshot employee,
        CancellationToken cancellationToken);
}
```

Ưu tiên event date từ employee/payroll snapshot, fallback Rule EffectiveDate, resolve closed payroll period sang period mở gần nhất và lưu source.

- [ ] **Step 7: Implement RuleSyncService transaction**

Luồng phải là load rule → load population → evaluate IF → evaluate Exclusion → resolve priority → idempotency → resolve effective date → create ERN → persist run summary. Dry-run dùng cùng evaluator nhưng không gọi repository insert.

- [ ] **Step 8: Viết integration tests cho assigned/skipped/excluded/conflict/failed**

```csharp
[Fact]
public async Task SyncAsync_IsIdempotent_OnSecondRun()
{
    await sut.SyncAsync(rule.Id, SyncTrigger.Manual("tester"), CancellationToken.None);
    var second = await sut.SyncAsync(rule.Id, SyncTrigger.Manual("tester"), CancellationToken.None);

    second.Assigned.Should().Be(0);
    second.Skipped.Should().BeGreaterThan(0);
}
```

- [ ] **Step 9: Chạy tests và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~RuleEngineTests` và `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~RuleSyncIntegrationTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine src/CbBenefitRuleEngineBlazor/Infrastructure/Mock tests
 git commit -m "feat: implement Benefit Rule Engine evaluation and sync"
```

---

## Task 12: Implement persisted scheduler, lock và Sync Now wiring

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IRuleRunLock.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IScheduledJobManager.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockScheduledJobManager.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Scheduling/ScheduleCalculator.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Scheduling/SqlRuleRunLock.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Scheduling/RuleScheduleWorker.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/RuleSyncService.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Program.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Unit/ScheduleCalculatorTests.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Integration/ConcurrencyTests.cs`

**Interfaces:**

```csharp
public interface IRuleRunLock
{
    Task<IAsyncDisposable?> TryAcquireAsync(Guid ruleId, LockMode mode, CancellationToken cancellationToken);
}

public interface IScheduledJobManager
{
    Task<JobSubmission> SubmitAsync(Guid ruleId, SyncTrigger trigger, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test occurrence calculation**

```csharp
[Fact]
public void MonthlyLastOfPeriod_ReturnsLastDayOfMonth()
{
    var schedule = MockSeedData.MonthlyLastOfPeriod(new DateTimeOffset(2026, 8, 3, 9, 0, 0, TimeSpan.Zero));
    ScheduleCalculator.NextOccurrence(schedule, new DateTimeOffset(2026, 8, 1, 0, 0, 0, TimeSpan.Zero))
        .Date.Should().Be(new DateTime(2026, 8, 31));
}
```

- [ ] **Step 2: Implement ScheduleCalculator**

Handle Once, Manual, Daily, Weekly, Monthly, Yearly; apply Last of period for Weekly Sunday and Monthly last day; never return an occurrence after Ending On.

- [ ] **Step 3: Implement SQL lock**

Use a SQL Server application lock keyed by `C&B:Rule:{ruleId}`. `Queue` waits for lock; `Skip` returns a skipped execution. Ensure `IAsyncDisposable.DisposeAsync` releases the lock.

- [ ] **Step 4: Implement `RuleScheduleWorker`**

Register `BackgroundService` with a 30-second polling interval. Query due schedules, submit each through `IScheduledJobManager`, and pass `CancellationToken`. Worker exceptions must be logged and must not terminate future polling.

- [ ] **Step 5: Wire Sync Now and scheduler to `IRuleSyncService`**

`Sync Now` creates Manual trigger with user name; scheduled worker creates Once/Recurring trigger. Both paths use identical lock, transaction and run-history logic.

- [ ] **Step 6: Test concurrency and worker registration**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ScheduleCalculatorTests` and `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ConcurrencyTests`.

- [ ] **Step 7: Commit scheduler**

```bash
git add src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Scheduling src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Infrastructure/RuleEngine/RuleSyncService.cs src/CbBenefitRuleEngineBlazor/Program.cs tests
 git commit -m "feat: add persisted rule scheduler and execution locking"
```

---

## Task 13: Implement Actual Payout UI và calculation service

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Domain/Entities/ActualPayout.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IAttendanceProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Application/Abstractions/IActualPayoutService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockAttendanceProvider.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Mock/MockActualPayoutService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Payout/ActualPayout.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Payout/ActualPayoutDetail.razor`
- Create: `src/CbBenefitRuleEngineBlazor/Components/Pages/Payout/PayoutAdjustmentForm.razor`
- Modify: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfEmployeeBenefitService.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Unit/ActualPayoutTests.cs`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Components/ActualPayoutPageTests.cs`

**Interfaces:**

```csharp
public interface IAttendanceProvider
{
    Task<AttendanceSummary> GetSummaryAsync(string employeeId, PayrollPeriod period, CancellationToken cancellationToken);
}

public interface IActualPayoutService
{
    Task<PagedResult<ActualPayout>> SearchAsync(ActualPayoutQuery query, CancellationToken cancellationToken);
    Task<ActualPayout?> GetAsync(Guid id, CancellationToken cancellationToken);
    Task<ActualPayout> RecalculateAsync(Guid id, CancellationToken cancellationToken);
    Task<ActualPayout> SaveAdjustmentAsync(PayoutAdjustment adjustment, CancellationToken cancellationToken);
}
```

- [ ] **Step 1: Viết test tỷ lệ thực chi**

```csharp
[Fact]
public void CalculateActualPayout_UsesActualOverStandardDays()
{
    var result = PayoutCalculator.Calculate(standardDays: 22m, actualDays: 20m, standardAmount: 13_500_000m);
    result.Should().Be(12_272_727.27m);
}
```

- [ ] **Step 2: Implement calculation service**

Tính theo công chuẩn/công thực tế hoặc kỳ hưởng chuẩn/thực tế; lưu căn cứ tính, định mức chuẩn, thực chi, status và note. Không tự động ghi đè giá trị đã điều chỉnh bởi user.

- [ ] **Step 3: Dựng Actual Payout list/detail theo `25_C&B_ACTUAL_PAYOUT_ver1.0.html`**

Implement filters kỳ lương, kỳ hưởng, loại khoản, mã NV; columns Mã NV, Tên NV, Công ty, Mã/Tên khoản, Loại khoản, Kỳ áp dụng, Căn cứ tính thực chi, Định mức chuẩn, Thực chi và Trạng thái.

- [ ] **Step 4: Dựng detail và adjustment form**

Hiển thị công chuẩn, công thực tế, kỳ chuẩn, kỳ thực tế, lý do điều chỉnh bắt buộc, trạng thái và ghi chú. `Lưu điều chỉnh` phải persist audit metadata.

- [ ] **Step 5: Chạy tests và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ActualPayoutTests` và `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~ActualPayoutPageTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Domain/Entities/ActualPayout.cs src/CbBenefitRuleEngineBlazor/Application src/CbBenefitRuleEngineBlazor/Infrastructure/Mock src/CbBenefitRuleEngineBlazor/Components/Pages/Payout tests
 git commit -m "feat: add Actual Payout calculation and UI"
```

---

## Task 14: Tích hợp EF toàn bộ module, seed demo và route audit

**Files:**
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/DatabaseSeeder.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfPriorityService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfPaymentInformationService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfScheduleService.cs`
- Create: `src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence/EfActualPayoutService.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Program.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Components/Layout/NavMenu.razor`
- Test: `tests/CbBenefitRuleEngineBlazor.Tests/Integration/EndToEndWorkflowTests.cs`

**Interfaces:**
- Tất cả service registrations phải dùng EF implementations khi `Persistence:Provider=SqlServer`; mock implementations chỉ được bật khi `Persistence:Provider=Mock`.

- [ ] **Step 1: Viết end-to-end workflow test**

```csharp
[Fact]
public async Task RuleToEmployeeDetailWorkflow_CreatesAndDisplaysBenefit()
{
    var rule = await ruleService.SaveDraftAsync(MockSeedData.NewValidRule(), CancellationToken.None);
    await ruleService.ActivateAsync(rule.Id, CancellationToken.None);
    var run = await syncService.SyncAsync(rule.Id, SyncTrigger.Manual("test"), CancellationToken.None);
    var detail = await employeeBenefitService.GetEmployeeDetailAsync("FE-2204", CancellationToken.None);

    run.Assigned.Should().BeGreaterThan(0);
    detail!.CashBenefits.Should().NotBeEmpty();
}
```

- [ ] **Step 2: Hoàn thiện EF services còn thiếu**

Implement Priority, Payment Information, Schedule và Actual Payout repositories bằng cùng transaction/query conventions; không để page gọi mock sau khi provider chuyển sang SQL Server.

- [ ] **Step 3: Tạo DatabaseSeeder có idempotent seed**

Seed bằng fixed GUIDs để chạy nhiều lần không tạo duplicate. Seed ít nhất một Draft Rule, một Active Rule, condition, exclusion, result attribute, schedule và employee benefit sample.

- [ ] **Step 4: Hoàn thiện navigation**

Map sidebar links đến tất cả routes: `/configuration/benefits`, `/configuration/compensations`, `/configuration/parameters`, `/configuration/element-mappings`, `/rules`, `/rules/priority`, `/rules/payment`, `/schedules`, `/employees/benefits`, `/employees/benefits-and-compensation`, `/employees/{id}/benefits`, `/employees/attributes`, `/payouts`.

- [ ] **Step 5: Chạy end-to-end test và commit**

Run: `dotnet test tests/CbBenefitRuleEngineBlazor.Tests --filter FullyQualifiedName~EndToEndWorkflowTests`.

```bash
git add src/CbBenefitRuleEngineBlazor/Infrastructure/Persistence src/CbBenefitRuleEngineBlazor/Program.cs src/CbBenefitRuleEngineBlazor/Components/Layout/NavMenu.razor tests
 git commit -m "feat: wire all modules to persisted end-to-end workflow"
```

---

## Task 15: Regression UI, accessibility cơ bản và release verification

**Files:**
- Create: `tests/CbBenefitRuleEngineBlazor.Tests/Components/PrototypeNavigationTests.cs`
- Create: `tests/CbBenefitRuleEngineBlazor.Tests/Components/PrototypeFlowTests.cs`
- Modify: `src/CbBenefitRuleEngineBlazor/Components/Shared/*.razor`
- Modify: `src/CbBenefitRuleEngineBlazor/wwwroot/css/app.css`
- Create: `docs/version-3-mvp-runbook.md`

**Interfaces:**
- Không thay đổi application interfaces; chỉ kiểm chứng contracts đã hoàn thiện.

- [ ] **Step 1: Viết navigation regression tests**

Kiểm tra mỗi route trong Task 14 render được page title, breadcrumb và không có unhandled render exception.

- [ ] **Step 2: Viết flow tests cho các prototype-critical paths**

Kiểm tra các flow: tạo Benefit Cash → tạo Rule → chọn Payment Information; tạo Rule Draft → Dry Run; Activate → Sync Now; mở Sync History; mở Employee Detail; mở Actual Payout Detail.

- [ ] **Step 3: Kiểm tra interaction/accessibility tối thiểu**

Mọi button phải có accessible name; modal đóng được bằng Cancel; input required có label; table có header; focus chuyển vào modal khi mở và trả về trigger khi đóng.

- [ ] **Step 4: Chạy toàn bộ verification commands**

```bash
dotnet restore
dotnet build CbBenefitRuleEngineBlazor.sln --configuration Release
dotnet test CbBenefitRuleEngineBlazor.sln --configuration Release --collect:"XPlat Code Coverage"
dotnet ef migrations script --project src/CbBenefitRuleEngineBlazor --startup-project src/CbBenefitRuleEngineBlazor --output artifacts/initial.sql
```

Expected: restore/build/test/migration script đều thành công; không có test failure; coverage report được tạo.

- [ ] **Step 5: Viết runbook demo**

`docs/version-3-mvp-runbook.md` phải ghi rõ cách chạy SQL Server/localdb, apply migration, seed data, mở từng route, chạy Dry Run, Activate, Sync Now, xem history và reset database.

- [ ] **Step 6: Commit verification artifacts**

```bash
git add tests/CbBenefitRuleEngineBlazor.Tests/Components docs/version-3-mvp-runbook.md src/CbBenefitRuleEngineBlazor/Components/Shared src/CbBenefitRuleEngineBlazor/wwwroot/css/app.css
git commit -m "test: verify version 3 prototype flows and add MVP runbook"
```

---

## Final acceptance checklist

- [ ] `dotnet build CbBenefitRuleEngineBlazor.sln --configuration Release` PASS.
- [ ] `dotnet test CbBenefitRuleEngineBlazor.sln --configuration Release` PASS.
- [ ] SQL Server migration tạo được toàn bộ schema.
- [ ] Seed data hiển thị đúng navigation và các màn hình chính.
- [ ] Tất cả prototype HTML có Razor equivalent và giữ layout chính.
- [ ] Benefit/Compensation/Parameter/Element Mapping CRUD hoạt động.
- [ ] Employee Benefit search/detail/attribute flows hoạt động.
- [ ] Rule Draft/Active, IF, Exclusion, THEN, Cash/Non-cash và Payment Information hoạt động.
- [ ] Schedule Once/Recurring/Manual và history hoạt động.
- [ ] Dry Run không tạo ERN thật.
- [ ] Sync Now bị khóa ở Draft và hoạt động ở Active.
- [ ] Idempotency không tạo ERN trùng.
- [ ] Priority conflict và equal-priority conflict ghi đúng run result.
- [ ] Scheduler có lock và hỗ trợ Queue/Skip.
- [ ] Actual Payout calculation, detail và adjustment hoạt động.
- [ ] Mock adapters có thể thay thế integration thật mà không đổi component contracts.
