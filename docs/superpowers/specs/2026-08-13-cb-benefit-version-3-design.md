# C&B Benefit Version 3 Design

**Status:** Approved design

## Goal

Xây dựng MVP end-to-end cho toàn bộ phạm vi C&B trong `version_3`, giữ layout và luồng tương tác chính của các prototype HTML, có thể chạy CRUD với SQL Server, tạo và thực thi Benefit Rule, gán Employee Benefit, theo dõi lịch sử đồng bộ và xem Actual Payout.

## Scope

Phạm vi gồm:

- Benefit catalog và Compensation catalog.
- Parameter definition và Element Mapping.
- Benefit Rule list/detail/create/edit.
- IF condition, Exclusion condition và THEN result attributes.
- Priority configuration và Payment Information.
- Schedule wizard, dry-run, sync now và sync history.
- Employee Benefit search, Employee Benefit & Compensation và Employee Benefit detail.
- Employee Benefit attributes.
- Actual Payout và adjustment detail.
- Mock adapters cho HR, Payroll, Attendance và Scheduled Job Manager.

Phạm vi không bao gồm tích hợp thật với các hệ thống ngoài trong MVP.

## Architecture

Ứng dụng là Blazor Server trên .NET 8/9, EF Core và SQL Server. Triển khai theo hướng UI-first:

1. Dựng application shell và các shared UI components.
2. Chuyển prototype HTML thành Razor pages/components dùng mock services và in-memory state.
3. Giữ nguyên service interfaces, thay mock implementation bằng EF Core và SQL Server.
4. Bổ sung domain/application workflow cho Rule Engine, scheduler và payout.
5. Hoàn thiện validation, error states, audit, concurrency và test coverage cho MVP.

Luồng dependency:

```text
Razor Page / Component
        ↓
Application Service Interface
        ↓
Mock Service (UI phase) hoặc EF Core Service/Repository
        ↓
SQL Server
```

Tích hợp ngoài chỉ truy cập qua adapter interfaces:

- `IEmployeeDataProvider` — HR employee/profile data.
- `IPayrollPeriodProvider` — payroll periods và trạng thái kỳ đã khóa.
- `IAttendanceProvider` — công chuẩn/công thực tế cho payout.
- `IScheduledJobManager` — submit job và technical job status.

MVP dùng mock adapter cho các interface này.

## Module boundaries

### UI Foundation

Shared components gồm `AppShell`, sidebar, breadcrumb, `DataTable`, pagination, sorting, search/filter panel, modal, confirmation dialog, toast, loading/empty/error state, form controls, date/datetime picker và multiselect.

Shared UI không chứa nghiệp vụ C&B.

### Configuration Catalog

- Benefit.
- Compensation.
- Parameter.
- Element Mapping.

Benefit và Compensation cung cấp metadata cho Rule Builder. Parameter cung cấp tiêu chí/giá trị và kiểu dữ liệu. Element Mapping quyết định tiêu chí hiển thị picklist, module field hoặc free input.

### Rule Configuration

- Benefit Rule list/detail/create/edit.
- IF condition builder.
- Exclusion condition builder.
- THEN result attributes.
- Priority configuration.
- Payment Information.
- Schedule wizard.
- Schedule history.

### Employee Assignment

- Employee Benefit search.
- Employee Benefit & Compensation.
- Employee Benefit detail.
- Employee Benefit attributes.

### Execution and Payout

- Actual Payout list/detail/adjustment.
- Dry-run result.
- Sync result/history.

## Domain model

Các entity chính:

- `BenefitCatalog`.
- `CompensationCatalog`.
- `ParameterDefinition`.
- `ElementMapping`.
- `BenefitRule`.
- `RuleConditionGroup`.
- `RuleCondition`.
- `RuleResultAttribute`.
- `RuleSchedule`.
- `RulePrioritySet` và `RulePriorityItem`.
- `PaymentInformation`.
- `EmployeeBenefit` — ERN được gán cho nhân viên.
- `EmployeeBenefitAttribute`.
- `SyncRun` và `SyncRunItem`.
- `ActualPayout`.

Entity có `Id`, trạng thái, ngày hiệu lực, created/updated metadata khi phù hợp. `EmployeeBenefit` bắt buộc lưu `SourceRuleId` để truy vết về Rule tạo ra ERN.

## Rule lifecycle

```text
Draft → Active
Draft → Deleted
Active → Deleted
```

- `Save Draft` lưu cấu hình chưa chạy thật.
- `Activate` chuyển Draft sang Active.
- `Sync Now` chỉ khả dụng khi Rule Active.
- `Dry Run` khả dụng với cả Draft và Active, không tạo ERN thật.

## Condition and result rules

- IF và Exclusion dùng chung cấu trúc `RuleCondition`.
- MVP hỗ trợ condition phẳng kết hợp bằng `AND` hoặc `OR`.
- Nested Group chỉ là placeholder UI, chưa xử lý nested logic.
- THEN yêu cầu tối thiểu một `RuleResultAttribute`.
- Payment Information bắt buộc khi Benefit Master có loại `Cash`.
- Non-cash không tạo thông tin chi trả Payroll.

## Conflict and idempotency

Hai Rule chỉ conflict khi cả hai Active, cùng match một nhân viên, cùng Benefit và tạo kết quả khác nhau.

- Priority nhỏ hơn thắng.
- Trùng priority không tự chọn; không tạo ERN và ghi `ConflictNeedsResolution`.
- Trước khi tạo ERN, kiểm tra:

```text
EmployeeId + SourceRuleId + BenefitId + ApplicablePeriod
```

Nếu ERN active đã tồn tại theo tổ hợp trên, không tạo bản ghi mới và ghi kết quả `Skipped`.

## Scheduler and locking

- `RuleSchedule` hỗ trợ `Once`, `Recurring` và `Manual`.
- `Recurring` hỗ trợ Daily, Weekly, Monthly, Yearly; tùy chọn Last of period theo prototype.
- `BackgroundService` tìm schedule đến hạn.
- Mỗi execution tạo `SyncRun`.
- Cơ chế lock luôn bật cho cùng Rule; không có option tắt.
- Lock implementation MVP dùng SQL Server thông qua abstraction.
- Khi phát hiện job trùng, cấu hình được `Queue` hoặc `Skip`.

Scheduled Job Manager chỉ là adapter mock trong MVP. Màn hình riêng để quản lý Job không thuộc scope; lịch sử kỹ thuật chi tiết vẫn được coi là trách nhiệm của hệ thống dùng chung khi tích hợp thật.

## Effective date policy for MVP

Tài liệu nguồn còn mở câu hỏi về cách suy ra ngày hiệu lực trong mọi loại điều kiện. MVP dùng chính sách rõ ràng sau:

1. Dùng effective date do mock HR/Payroll adapter trả về nếu có.
2. Nếu không có, dùng `BenefitRule.EffectiveDate`.
3. Nếu kỳ Payroll tương ứng đã khóa, chuyển sang kỳ mở gần nhất.
4. Lưu `EffectiveDateSource` để có thể thay đổi thuật toán sau này.

Ngày Sync Job không được dùng làm ngày hiệu lực nếu adapter đã cung cấp ngày sự kiện.

## Data flow của Rule Engine

```text
Load Active Rules
    ↓
Load employee population
    ↓
Evaluate IF
    ↓
Evaluate Exclusion
    ↓
Resolve priority conflicts
    ↓
Check idempotency by Employee + Rule + Benefit + Period
    ↓
Create Employee Benefit records
    ↓
Calculate run summary
    ↓
Persist Run History
```

Kết quả execution phải phân biệt:

- `Assigned` — tương ứng Gán mới.
- `Skipped` — đã có ERN active.
- `Excluded` — bị loại bởi Exclusion.
- `Conflict` — conflict priority.
- `Failed` — lỗi kỹ thuật.

## Validation and error handling

Validation chạy ở cả UI và application service. Các lỗi chính:

- Rule thiếu tên, Benefit hoặc ngày hiệu lực.
- IF/Exclusion có condition thiếu tiêu chí, toán tử hoặc giá trị.
- Exclusion bật nhưng có dòng không hợp lệ.
- THEN không có result attribute.
- Cash thiếu Payment Information.
- Recurring schedule thiếu pattern, First Occurrence hoặc Ending On.
- Ending On không sau First Occurrence.
- Priority bị trùng trong cùng priority set.
- First Occurrence nằm trong quá khứ.

Lỗi validation giữ nguyên form và hiển thị theo field. Lỗi business trả về failure result và không tạo ERN một phần. Lỗi kỹ thuật khi sync tạo `SyncRun.Failed`, hiển thị dấu `–` cho các số liệu chưa hoàn tất và log kèm `RuleId`, `SyncRunId`, `EmployeeId` nếu có. Exception không bị nuốt.

UI phải có `Loading`, `Empty`, `Error`, `Saved` và `Unsaved changes` states. Xóa Rule yêu cầu confirmation dialog.

## Testing strategy

### Unit tests

- Condition evaluator cho `AND`, `OR`, `IN`, `=`.
- Exclusion evaluator.
- Result attribute validation.
- Cash/non-cash payment rule.
- Priority resolution và equal-priority conflict.
- Idempotency.
- Effective-date fallback.
- Schedule occurrence calculation.
- Dry-run không ghi ERN.

### Integration tests

- EF Core với SQL Server test database hoặc provider tương thích.
- Rule sync tạo đúng ERN và run log.
- Sync lặp lại cùng kỳ không tạo trùng.
- Transaction rollback khi sync failure.
- Lock ngăn hai sync đồng thời cho cùng Rule.
- CRUD quan hệ Benefit → Rule → Employee Benefit.

### UI/E2E tests

- Navigation đến toàn bộ màn hình theo prototype.
- CRUD và validation cho từng module.
- Conditional fields Cash/non-cash.
- Rule Builder thêm/xóa condition.
- Schedule wizard.
- Dry-run và Sync Now.
- Employee detail tổng hợp Cash/non-cash.
- Actual Payout detail và adjustment.

## Acceptance criteria

- Mỗi prototype HTML có Razor page tương ứng và giữ layout chính.
- CRUD hoạt động với mock trước và SQL Server sau đó.
- Có seed data để demo toàn bộ navigation và Rule Engine.
- Có thể tạo Rule, dry-run, activate, sync và xem history.
- Sync lặp lại không tạo ERN trùng.
- Priority conflict và failed run hiển thị đúng trạng thái.
- Employee Detail và Actual Payout đọc được dữ liệu do Rule Engine tạo.
- `dotnet build` và `dotnet test` chạy thành công.

## Source documents

Thiết kế dựa trên các tài liệu trong `version_3/`, đặc biệt:

- `TL_Mô tả màn hình Thiết lập rule_20260725.md`.
- `10_C&B_Benefit_Rule_MỚI_Ver1_9.html`.
- `01_C&B_Danh_mục_Benefit_Ver1_4.html`.
- `02_C&B_Danh_mục_Compensation_Ver1_5.html`.
- `06_C&B_Danh muc Parameter (hưởng đãi ngộ)_Ver1.1.html`.
- `07.C&B_Thuộc tính hưởng đãi ngộ theo nhân viên.html`.
- `08_Định nghĩa tiêu chí hệ thống (mapping).html`.
- `15_C&B_Thiết_lập_độ_ƯU_TIÊN_quy_tắc_đãi_ngộ_Ver1.1.html`.
- `16_C&B_Thiết lập thông tin chi trả_Ver1.2.html`.
- `20_C&B_Thiet_lap_lich_dong_bo-Schedule_Ver1.1.html`.
- `24_employee-benefit_and_compensation.html`.
- `25_C&B_ACTUAL_PAYOUT_ver1.0.html`.
- `30_employee-benefit-Search_Ver1.2.html`.
- `30_employee-benefit-search.html`.
- `40_EMPLOYEE-benefit-DETAIL_Ver1_6.html`.
