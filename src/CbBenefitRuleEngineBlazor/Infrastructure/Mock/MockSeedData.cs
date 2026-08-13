using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;

namespace CbBenefitRuleEngineBlazor.Infrastructure.Mock;

public static class MockSeedData
{
    public static BenefitRule NewDraftRule() => new()
    {
        RuleCode = "BR-NEW",
        RuleName = "Thưởng thâm niên",
        RuleCategory = "Benefit",
        BenefitCode = "B13",
        BenefitName = "Thưởng Tháng 13",
        BenefitType = BenefitType.Cash,
        Frequency = "Yearly",
        EffectiveFrom = new DateOnly(2026, 8, 13),
        Company = "FPT",
        Owner = "C&B Team",
        IfGroup = new RuleConditionGroup
        {
            Title = "Điều kiện áp dụng (IF)",
            LogicalOperator = LogicalOperator.And,
            Conditions =
            [
                new RuleCondition
                {
                    CriterionCode = "CTY",
                    CriterionName = "Công ty",
                    Operator = ConditionOperator.Equals,
                    Value = "FPT"
                }
            ]
        },
        ExclusionEnabled = false,
        ExclusionGroup = new RuleConditionGroup
        {
            Title = "Trường hợp loại trừ (Exclusion)",
            LogicalOperator = LogicalOperator.Or,
            Conditions = [new RuleCondition()]
        },
        ResultAttributes =
        [
            new RuleResultAttribute
            {
                Attribute = "Benefit",
                DeterminationMethod = "Fixed value",
                Value = "1",
                Unit = "Lần"
            }
        ],
        PaymentInformation = NewCashPaymentInformation()
    };

    public static IReadOnlyList<BenefitRule> CreateBenefitRules()
    {
        var draft = NewDraftRule();
        draft.Id = Guid.NewGuid();
        draft.RuleCode = "BR-001";
        draft.Status = RuleStatus.Draft;

        var active = NewDraftRule();
        active.Id = Guid.NewGuid();
        active.RuleCode = "BR-002";
        active.RuleName = "Phụ cấp điện thoại FPT IS";
        active.BenefitCode = "B-PHONE";
        active.BenefitName = "Phụ cấp điện thoại";
        active.Company = "FPT IS";
        active.Status = RuleStatus.Active;
        active.ResultAttributes[0].Value = "500000";
        active.ResultAttributes[0].Unit = "VND";

        return [draft, active];
    }

    public static RulePrioritySet PrioritySetWithDuplicateValues() => new()
    {
        Code = "PR-TEST",
        Name = "Duplicate priority test",
        MatchStrategy = "FirstMatch",
        Details =
        [
            new RulePriorityEntry { Rule = "BR-001", Priority = 1 },
            new RulePriorityEntry { Rule = "BR-002", Priority = 1 }
        ]
    };

    public static IReadOnlyList<RulePrioritySet> CreatePrioritySets() =>
    [
        new RulePrioritySet
        {
            Code = "00000000",
            Name = "Độ ưu tiên - Hưởng bảo hiểm năm 2026",
            MatchStrategy = "HighestPriority",
            Details =
            [
                new RulePriorityEntry { Rule = "BR-001", RuleName = "Thưởng Tháng 13", Priority = 1 },
                new RulePriorityEntry { Rule = "BR-002", RuleName = "Phụ cấp điện thoại FPT IS", Priority = 2 }
            ],
            Note = "Rule có Priority nhỏ hơn sẽ được xét trước."
        }
    ];

    public static PaymentInformation NewPaymentInformation() => new()
    {
        RuleId = Guid.Parse("00000000-0000-0000-0000-000000000001"),
        RuleCode = "BR-001",
        RuleName = "Thưởng Tháng 13",
        ConditionGroupId = Guid.Parse("00000000-0000-0000-0000-000000000011"),
        ConditionGroup = "Điều kiện áp dụng (IF)",
        PaymentMethod = "On-cycle",
        PayrollSubPeriod = "Tháng 01/2027 – Kỳ chính",
        OrganizationCompany = "FPT"
    };

    public static PaymentInformation NewCashPaymentInformation(Guid? ruleId = null) => new()
    {
        RuleId = ruleId ?? Guid.Empty,
        ConditionGroup = "Điều kiện áp dụng (IF)",
        PaymentMethod = "On-cycle",
        PayrollSubPeriod = "Tháng hiện tại – Kỳ chính"
    };

    public static IReadOnlyList<PaymentInformation> CreatePaymentInformations(IEnumerable<BenefitRule> rules) => rules
        .Where(rule => rule.BenefitType == BenefitType.Cash && rule.PaymentInformation is not null)
        .Select(rule =>
        {
            var payment = rule.PaymentInformation!;
            return new PaymentInformation
            {
                Id = payment.Id,
                RuleId = rule.Id,
                RuleCode = rule.RuleCode,
                RuleName = rule.RuleName,
                ConditionGroupId = payment.ConditionGroupId ?? rule.IfGroup.Id,
                ConditionGroupIds = payment.ConditionGroupIds.Count > 0 ? payment.ConditionGroupIds.ToList() : [rule.IfGroup.Id],
                ConditionGroup = string.IsNullOrWhiteSpace(payment.ConditionGroup) ? rule.IfGroup.Title : payment.ConditionGroup,
                OrganizationCompany = payment.OrganizationCompany,
                OrganizationLegalEntity = payment.OrganizationLegalEntity,
                OrganizationBusinessUnit = payment.OrganizationBusinessUnit,
                OrganizationDivision = payment.OrganizationDivision,
                OrganizationDepartment = payment.OrganizationDepartment,
                OrganizationPayGroup = payment.OrganizationPayGroup,
                PaymentMethod = payment.PaymentMethod,
                PayrollSubPeriod = payment.PayrollSubPeriod,
                FromDate = payment.FromDate,
                ToDate = payment.ToDate,
                IsRecurring = payment.IsRecurring,
                Frequency = payment.Frequency,
                RecurrenceRule = payment.RecurrenceRule
            };
        })
        .ToArray();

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
        NewEmployee("FE-2204", "Nguyễn Thị Hương", "huong.nt@fpt.com.vn", "0912345671", "079090012341", new DateOnly(1990, 3, 15), "FPT", "Kỹ thuật phần mềm", "L5", RecordStatus.Active),
        NewEmployee("FE-1987", "Trần Văn An", "an.tv@fpt.com.vn", "0912345672", "079088012342", new DateOnly(1988, 11, 22), "FPT IS", "Kinh doanh B2B", "L4", RecordStatus.Active),
        NewEmployee("FS-3312", "Lê Minh Khôi", "khoi.lm@fsoft.com.vn", "0912345673", "079085012343", new DateOnly(1985, 7, 8), "FSOFT", "Quản lý sản phẩm", "L6", RecordStatus.Active),
        NewEmployee("FT-0891", "Phạm Thị Lan", "lan.pt@fpt.com.vn", "0912345674", "079001012344", new DateOnly(2001, 1, 30), "FPT", "Nhân sự", "L3", RecordStatus.Inactive),
        NewEmployee("FE-2561", "Hoàng Văn Đức", "duc.hv@fpt.com.vn", "0912345675", "079091012345", new DateOnly(1991, 9, 12), "FPT", "Kỹ thuật hạ tầng", "L5", RecordStatus.Active)
    }.Select(WithId).ToArray();

    public static IReadOnlyList<EmployeeBenefit> CreateEmployeeBenefits() =>
    [
        NewEmployeeBenefit("FE-2204", "CB_SENIORITY_5Y", "Thưởng thâm niên 5 năm", "Cash", 1_000_000m, "Thưởng", "VND"),
        NewEmployeeBenefit("FE-2204", "BASE001", "Lương cơ bản", "Cash", 8_000_000m, "Lương", "VND"),
        NewEmployeeBenefit("FE-2204", "KPI001", "Thưởng KPI", "Cash", 4_500_000m, "Thưởng", "VND"),
        NewEmployeeBenefit("FE-2204", "B-FPTCARE", "FPTcare – Bảo hiểm sức khỏe", "Non-Cash", 12_000_000m, "Bảo hiểm", "Gói dịch vụ (Package)"),
        NewEmployeeBenefit("FE-2204", "B-VOUCHER", "Voucher quà tặng", "Non-Cash", 2_150_000m, "Phúc lợi", "VND"),
        NewEmployeeBenefit("FE-2204", "WELL001", "Wellness Day", "Non-Quantifiable", 0m, "Phúc lợi", "Ngày (Day)", "01 ngày nghỉ có lương mỗi quý để chăm sóc sức khỏe tinh thần."),
        NewEmployeeBenefit("FE-2204", "FLEX001", "Làm việc linh hoạt", "Non-Quantifiable", 0m, "Phúc lợi", "Ngày (Day)", "Được đăng ký làm việc từ xa tối đa 2 ngày mỗi tuần."),
        NewEmployeeBenefit("FE-1987", "KPI001", "Thưởng KPI", "Cash", 5_000_000m, "Thưởng", "VND"),
        NewEmployeeBenefit("FE-1987", "B-FPTCARE", "FPTcare – Bảo hiểm sức khỏe", "Non-Cash", 4_000_000m, "Bảo hiểm", "Gói dịch vụ (Package)"),
        NewEmployeeBenefit("FS-3312", "BASE001", "Lương cơ bản", "Cash", 18_200_000m, "Lương", "VND"),
        NewEmployeeBenefit("FS-3312", "B-VOUCHER", "Voucher quà tặng", "Non-Cash", 6_500_000m, "Phúc lợi", "VND")
    ];

    public static IReadOnlyList<EmployeeBenefitAttribute> CreateEmployeeBenefitAttributes() =>
    [
        new EmployeeBenefitAttribute
        {
            Id = Guid.NewGuid(), EmployeeId = "FE-2204", EmployeeName = "Nguyễn Thị Hương",
            ParameterCode = "CTY", ParameterName = "Công ty", DataType = ParameterDataType.Text,
            Value = "FPT", StartDate = new DateOnly(2026, 1, 1), Status = RecordStatus.Active
        },
        new EmployeeBenefitAttribute
        {
            Id = Guid.NewGuid(), EmployeeId = "FE-2204", EmployeeName = "Nguyễn Thị Hương",
            ParameterCode = "SONAM_TNIEM", ParameterName = "Số năm thâm niên", DataType = ParameterDataType.Integer,
            Value = "5", StartDate = new DateOnly(2026, 1, 1), Status = RecordStatus.Active
        }
    ];

    private static EmployeeBenefit NewEmployeeBenefit(
        string employeeId, string elementCode, string element, string valueType,
        decimal amount, string type, string unit, string? note = null) => new()
    {
        Id = Guid.NewGuid(), EmployeeId = employeeId, ElementCode = elementCode, Element = element,
        Type = type == "Thưởng" ? "Compensation" : "Benefit", ValueType = valueType, Amount = amount,
        Currency = "VND", Note = note ?? type, EffectiveStartDate = new DateOnly(2026, 1, 1),
        EffectiveEndDate = new DateOnly(2026, 12, 31), Status = RecordStatus.Active
    };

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
        string email,
        string phone,
        string nationalId,
        DateOnly dateOfBirth,
        string company,
        string department,
        string position,
        RecordStatus status) => new()
    {
        EmployeeCode = employeeCode,
        EmployeeId = employeeCode,
        FullName = fullName,
        Account = employeeCode.ToLowerInvariant(),
        Email = email,
        Phone = phone,
        NationalId = nationalId,
        DateOfBirth = dateOfBirth,
        Company = company,
        Department = department,
        Position = position,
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
        DateOfBirth = item.DateOfBirth,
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
