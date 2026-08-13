using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public static class MockSeedData
{
    public static BenefitCatalog NewCashBenefit(string code, string name) => new()
    {
        Code = code,
        Name = name,
        ShortName = name,
        LongName = name,
        BenefitType = BenefitType.Cash,
        MappingType = "Earning",
        MappingElement = name,
        Status = RecordStatus.Active,
        Companies = new[] { "FPT" }
    };

    public static IReadOnlyList<BenefitCatalog> CreateBenefits() => new[]
    {
        NewCashBenefit("B13", "Thưởng Tháng 13"),
        new BenefitCatalog
        {
            Code = "B-VOUCHER",
            Name = "Voucher quà tặng",
            BenefitType = BenefitType.NonCashTaxable,
            Status = RecordStatus.Active,
            Country = "Việt Nam",
            Companies = new[] { "FPT", "FPT IS", "FSOFT" }
        },
        new BenefitCatalog
        {
            Code = "B-FPTCARE",
            Name = "FPTcare – Bảo hiểm sức khỏe",
            BenefitType = BenefitType.NonCashNonTaxable,
            Status = RecordStatus.Active,
            Country = "Việt Nam",
            Companies = new[] { "FPT" }
        },
        new BenefitCatalog
        {
            Code = "B-UNIFORM",
            Name = "Đồng phục công ty",
            BenefitType = BenefitType.NonCashNonTaxable,
            Status = RecordStatus.Active,
            Country = "Việt Nam",
            Companies = new[] { "FPT", "FPT IS" }
        },
        new BenefitCatalog
        {
            Code = "B-PHONE",
            Name = "Phụ cấp điện thoại",
            BenefitType = BenefitType.Cash,
            Status = RecordStatus.Active,
            Country = "Việt Nam",
            Companies = new[] { "FPT IS" },
            Frequency = "Tháng"
        }
    }.Select(WithId).ToArray();

    public static IReadOnlyList<CompensationCatalog> CreateCompensations() => new[]
    {
        new CompensationCatalog
        {
            Code = "BASE001",
            Name = "Lương cơ bản",
            ShortName = "Lương cơ bản",
            LongName = "Lương cơ bản theo hợp đồng lao động",
            MappingType = "Earning",
            MappingElements = new[] { "Lương cơ bản", "Thưởng KPI" },
            Status = RecordStatus.Active
        },
        new CompensationCatalog
        {
            Code = "KPI001",
            Name = "Thưởng KPI",
            ShortName = "Thưởng KPI",
            LongName = "Thưởng theo chỉ số KPI hàng quý",
            MappingType = "Earning",
            MappingElements = new[] { "Thưởng KPI" },
            Status = RecordStatus.Active
        },
        new CompensationCatalog
        {
            Code = "PHONE001",
            Name = "Phụ cấp điện thoại",
            ShortName = "Phụ cấp điện thoại",
            LongName = "Phụ cấp cước điện thoại hàng tháng",
            MappingType = "Allowance",
            MappingElements = new[] { "Phụ cấp điện thoại" },
            Status = RecordStatus.Active
        }
    }.Select(WithId).ToArray();

    public static ParameterDefinition NewValueParameter(string code, string name, ParameterDataType dataType) => new()
    {
        Code = code,
        Name = name,
        DataCategory = "Value",
        DataType = dataType,
        EffectiveFrom = new DateOnly(2026, 1, 1),
        Status = RecordStatus.Active
    };

    public static IReadOnlyList<ParameterDefinition> CreateParameters() => new[]
    {
        NewParameter("CTY", "Công ty", ParameterDataType.Text),
        NewParameter("PHONGBAN", "Phòng ban", ParameterDataType.Text),
        NewParameter("CAPBAC", "Cấp bậc", ParameterDataType.Text),
        NewParameter("LOAI_NV", "Loại nhân viên", ParameterDataType.Text),
        NewParameter("SONAM_TNIEM", "Số năm thâm niên", ParameterDataType.Integer),
        NewParameter("TUOI_NV", "Tuổi nhân viên", ParameterDataType.Integer)
    }.Select(WithId).ToArray();

    public static IReadOnlyList<ElementMapping> CreateElementMappings() => new[]
    {
        NewMapping("CTY", "Text", "FunctionScreen", "HR", "Job Data", note: "PR_105 source confirmed"),
        NewMapping("PHONGBAN", "Text", "FunctionScreen", "HR", "Job Data"),
        NewMapping("CAPBAC", "Text", "Picklist", null, null, "Danh mục Cấp bậc (Grade)"),
        NewMapping("LOAI_NV", "Text", "FunctionScreen", "HR", "Manage Employee Group"),
        NewMapping("TINHTRANG_HN", "Text", "Picklist", null, null, "Danh mục Tình trạng hôn nhân"),
        NewMapping("LOAI_HD", "Text", "Picklist", null, null, "Danh mục Loại hợp đồng"),
        NewMapping("NHOM_LUONG", "Text", "Picklist", null, null, "Danh mục Pay Group"),
        NewMapping("DIA_DIEM", "Text", "FunctionScreen", "HR", "Job Data")
    }.Select(WithId).ToArray();

    public static IReadOnlyList<Employee> CreateEmployees() => new[]
    {
        NewEmployee("FE-2204", "Nguyễn Thị Hương", "FPT", "Kỹ thuật phần mềm", RecordStatus.Active),
        NewEmployee("FE-1987", "Trần Văn An", "FPT IS", "Kinh doanh B2B", RecordStatus.Active),
        NewEmployee("FS-3312", "Lê Minh Khôi", "FSOFT", "Quản lý sản phẩm", RecordStatus.Active),
        NewEmployee("FT-0891", "Phạm Thị Lan", "FPT", "Nhân sự", RecordStatus.Inactive),
        NewEmployee("FE-2561", "Hoàng Văn Đức", "FPT", "Kỹ thuật hạ tầng", RecordStatus.Active)
    }.Select(WithId).ToArray();

    private static ParameterDefinition NewParameter(string code, string name, ParameterDataType dataType) => new()
    {
        Code = code,
        Name = name,
        DataCategory = "Value",
        DataType = dataType,
        EffectiveFrom = new DateOnly(2026, 1, 1),
        Status = RecordStatus.Active
    };

    private static ElementMapping NewMapping(
        string criteriaCode,
        string dataType,
        string valueType,
        string? module,
        string? function,
        string? picklist = null,
        string? note = null) => new()
    {
        CriteriaCode = criteriaCode,
        CriteriaName = criteriaCode switch
        {
            "CTY" => "Công ty",
            "PHONGBAN" => "Phòng ban",
            "CAPBAC" => "Cấp bậc",
            "LOAI_NV" => "Loại nhân viên",
            "TINHTRANG_HN" => "Tình trạng hôn nhân",
            "LOAI_HD" => "Loại hợp đồng",
            "NHOM_LUONG" => "Nhóm lương (Pay Group)",
            "DIA_DIEM" => "Địa điểm làm việc",
            _ => criteriaCode
        },
        DataType = dataType,
        ValueType = valueType,
        Module = module,
        Function = function,
        Picklist = picklist,
        Note = note,
        Status = RecordStatus.Active
    };

    private static Employee NewEmployee(
        string employeeCode,
        string fullName,
        string company,
        string department,
        RecordStatus status) => new()
    {
        EmployeeCode = employeeCode,
        EmployeeId = employeeCode,
        FullName = fullName,
        Company = company,
        Department = department,
        EmploymentStatus = status == RecordStatus.Active ? "Active" : "Inactive",
        Status = status
    };

    private static BenefitCatalog WithId(BenefitCatalog item) => new()
    {
        Id = Guid.NewGuid(),
        Code = item.Code,
        Name = item.Name,
        ShortName = item.ShortName ?? item.Name,
        LongName = item.LongName ?? item.Name,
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

    private static CompensationCatalog WithId(CompensationCatalog item) => new()
    {
        Id = Guid.NewGuid(),
        Code = item.Code,
        Name = item.Name,
        ShortName = item.ShortName ?? item.Name,
        LongName = item.LongName ?? item.Name,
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

    private static ParameterDefinition WithId(ParameterDefinition item) => new()
    {
        Id = Guid.NewGuid(),
        Code = item.Code,
        Name = item.Name,
        Description = item.Description,
        ExternalSource = item.ExternalSource,
        EffectiveFrom = item.EffectiveFrom,
        DataCategory = item.DataCategory,
        DataType = item.DataType,
        IsReferenced = item.IsReferenced || string.Equals(item.Code, "CTY", StringComparison.OrdinalIgnoreCase),
        Status = item.Status
    };

    private static ElementMapping WithId(ElementMapping item) => new()
    {
        Id = Guid.NewGuid(),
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

    private static Employee WithId(Employee item) => new()
    {
        Id = Guid.NewGuid(),
        EmployeeCode = item.EmployeeCode,
        EmployeeId = item.EmployeeId,
        FullName = item.FullName,
        Account = item.Account,
        Email = item.Email,
        Phone = item.Phone,
        NationalId = item.NationalId,
        Company = item.Company,
        Department = item.Department,
        Position = item.Position,
        EmploymentStatus = item.EmploymentStatus,
        Status = item.Status
    };
}
