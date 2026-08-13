using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Components.Pages.Configuration;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using ElementMappingEntity = CbBenefitRuleEngineBlazor.Domain.Entities.ElementMapping;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class ConfigurationPageTests
{
    [Fact]
    public void ParameterForm_ShowsDataType_WhenCategoryIsValue()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ParameterForm>(p => p.Add(x => x.Model,
            MockSeedData.NewValueParameter("P-1", "KPI", ParameterDataType.Decimal)));

        cut.Find("select[name='data-type']").Should().NotBeNull();
        cut.Markup.Should().Contain("value-format-help");
    }

    [Fact]
    public void ParameterForm_HidesDataType_WhenCategoryIsBoolean()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ParameterForm>(p => p.Add(x => x.Model, new ParameterDefinition
        {
            Code = "P-1",
            Name = "Completed",
            DataCategory = "Boolean",
            DataType = ParameterDataType.Boolean
        }));

        cut.FindAll("select[name='data-type']").Should().BeEmpty();
        cut.Markup.Should().NotContain("value-format-help");
    }

    [Fact]
    public void ParameterForm_DoesNotAllowCategoryChange_WhenParameterIsReferenced()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ParameterForm>(p => p.Add(x => x.Model, new ParameterDefinition
        {
            Code = "P-1",
            Name = "Referenced",
            DataCategory = "Boolean",
            DataType = ParameterDataType.Boolean,
            IsReferenced = true
        }));

        cut.Find("select[name='data-category']").HasAttribute("disabled").Should().BeTrue();
        cut.Markup.Should().Contain("referenced-warning");
    }

    [Fact]
    public void ElementMappingForm_ShowsOnlyPicklistFields_ForPicklist()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ElementMappingForm>(p => p.Add(x => x.Model, new ElementMappingEntity
        {
            CriteriaCode = "CTY",
            ValueType = "Picklist",
            Picklist = "Danh mục Công ty"
        }));

        cut.Find("select[name='picklist']").Should().NotBeNull();
        cut.FindAll("select[name='module']").Should().BeEmpty();
        cut.FindAll("select[name='function']").Should().BeEmpty();
        cut.FindAll("select[name='free-input-data-type']").Should().BeEmpty();
    }

    [Fact]
    public void ElementMappingForm_CascadesFunctionByModule()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ElementMappingForm>(p => p.Add(x => x.Model, new ElementMappingEntity
        {
            CriteriaCode = "CTY",
            ValueType = "ModuleCategory",
            Module = "HR",
            Function = "Job Data"
        }));

        cut.Find("select[name='module']").Change("PR");
        cut.Find("select[name='function']").TextContent.Should().Contain("Define Benefit Rule");
        cut.Find("select[name='function']").TextContent.Should().NotContain("Job Data");
    }

    [Fact]
    public void ElementMappingForm_ShowsFreeInputDataType_ForValue()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ElementMappingForm>(p => p.Add(x => x.Model, new ElementMappingEntity
        {
            CriteriaCode = "SONAM_TNIEM",
            ValueType = "Value",
            FreeInputDataType = ParameterDataType.Integer
        }));

        cut.Find("select[name='free-input-data-type']").Should().NotBeNull();
        cut.Markup.Should().Contain("free-input-help");
        cut.FindAll("select[name='picklist']").Should().BeEmpty();
    }

    [Fact]
    public void ParameterForm_ReportsRequiredFields()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ParameterForm>();

        cut.Find("button[type='submit']").Click();

        cut.Markup.Should().Contain("Parameter Code is required");
        cut.Markup.Should().Contain("Parameter Name is required");
        cut.Markup.Should().Contain("Data Category is required");
        cut.Markup.Should().Contain("Effective Date is required");
    }

    [Fact]
    public void ElementMappingForm_ReportsRequiredConditionalFields()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<ElementMappingForm>();

        cut.Find("select[name='value-type']").Change("Picklist");
        cut.Find("button[type='submit']").Click();

        cut.Markup.Should().Contain("Criteria is required");
        cut.Markup.Should().Contain("Picklist is required");
    }

    [Fact]
    public async Task MockCatalogService_RejectsValueParameterWithoutDataType()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var parameter = new ParameterDefinition
        {
            Code = "P-NO-TYPE",
            Name = "Missing type",
            DataCategory = "Value",
            EffectiveFrom = new DateOnly(2026, 8, 13)
        };

        var action = () => sut.SaveParameterAsync(parameter, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Data Type*");
    }

    [Fact]
    public async Task MockCatalogService_NormalizesBooleanParameterWithoutVisibleDataType()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var parameter = new ParameterDefinition
        {
            Code = "P-BOOLEAN",
            Name = "Boolean parameter",
            DataCategory = "Boolean",
            EffectiveFrom = new DateOnly(2026, 8, 13)
        };

        var saved = await sut.SaveParameterAsync(parameter, CancellationToken.None);

        saved.DataType.Should().Be(ParameterDataType.Boolean);
    }

    [Fact]
    public async Task MockCatalogService_NormalizesCaseInsensitiveConfigurationValues()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var parameter = new ParameterDefinition
        {
            Code = "P-NORMALIZED",
            Name = "Normalized",
            DataCategory = "value",
            DataType = ParameterDataType.Decimal,
            EffectiveFrom = new DateOnly(2026, 8, 13)
        };
        var mapping = new ElementMappingEntity
        {
            CriteriaCode = "NEW-CRITERION",
            ValueType = "picklist",
            Picklist = "Danh mục Công ty"
        };

        var savedParameter = await sut.SaveParameterAsync(parameter, CancellationToken.None);
        var savedMapping = await sut.SaveElementMappingAsync(mapping, CancellationToken.None);

        savedParameter.DataCategory.Should().Be("Value");
        savedMapping.ValueType.Should().Be("Picklist");
    }

    [Fact]
    public async Task MockCatalogService_RejectsDuplicateParameterCode()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var duplicate = new ParameterDefinition
        {
            Code = " CTY ",
            Name = "Duplicate",
            DataCategory = "Boolean",
            DataType = ParameterDataType.Boolean,
            EffectiveFrom = new DateOnly(2026, 8, 13)
        };

        var action = () => sut.SaveParameterAsync(duplicate, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task MockCatalogService_RejectsDuplicateMappingForCriterion()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var duplicate = new ElementMappingEntity
        {
            CriteriaCode = " cty",
            ValueType = "Picklist",
            Picklist = "Danh mục Công ty"
        };

        var action = () => sut.SaveElementMappingAsync(duplicate, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public void ParameterPage_SaveAddsRecordAndShowsToast()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Parameter>();

        cut.WaitForAssertion(() => cut.Find("button.create-parameter"));
        cut.Find("button.create-parameter").Click();
        cut.Find("input[name='parameter-code']").Change("P-UI-TEST");
        cut.Find("input[name='parameter-name']").Change("UI Parameter");
        cut.Find("select[name='data-category']").Change("Boolean");
        cut.Find("input[name='effective-date']").Change("2026-08-13");
        cut.Find("button[type='submit']").Click();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("UI Parameter");
            cut.Markup.Should().Contain("Saved");
            cut.FindAll("section[role='dialog']").Should().BeEmpty();
        });
    }

    [Fact]
    public void ElementMappingPage_RendersPrototypeDataTypeAndNoteColumns()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<CbBenefitRuleEngineBlazor.Components.Pages.Configuration.ElementMapping>();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Data type");
            cut.Markup.Should().Contain("Ghi chú");
            cut.Markup.Should().Contain("Text");
            cut.Markup.Should().Contain("PR_105 source confirmed");
        });
    }

    [Fact]
    public void ElementMappingPage_SearchShowsSeededCriteria()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<CbBenefitRuleEngineBlazor.Components.Pages.Configuration.ElementMapping>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("CTY"));
        cut.Find("input[type='search']").Input("CAPBAC");

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("CAPBAC");
            cut.Markup.Should().NotContain("PHONGBAN");
        });
    }

    private static BunitContext CreateContext()
    {
        var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        return ctx;
    }
}
