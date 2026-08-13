using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Components.Pages.Configuration;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class CatalogPageTests
{
    [Fact]
    public void BenefitPage_ShowsCashBenefitType()
    {
        using var ctx = CreateContext();

        var cut = ctx.RenderComponent<Benefit>();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Thưởng Tháng 13");
            cut.Markup.Should().Contain("Cash");
        });
    }

    [Fact]
    public void BenefitPage_SearchFiltersBenefits()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Benefit>();

        cut.WaitForAssertion(() => cut.Find("input[type='search']"));
        cut.Find("input[type='search']").Input("Voucher");

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Voucher quà tặng");
            cut.Markup.Should().NotContain("Thưởng Tháng 13");
        });
    }

    [Fact]
    public void BenefitPage_CreateOpensValidatedModalForm()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Benefit>();

        cut.WaitForAssertion(() => cut.Find("button.create-benefit"));
        cut.Find("button.create-benefit").Click();

        cut.Find("section[role='dialog']").TextContent.Should().Contain("Add New Benefit");
        cut.Find("input#benefit-code").Should().NotBeNull();
        cut.Find("input#benefit-effective-date").Should().NotBeNull();
        cut.Find("input[name='benefit-tax-calculation'][value='No']").Change(true);
        cut.Find("input#benefit-amount").Should().NotBeNull();
    }

    [Fact]
    public void BenefitForm_ShowsAmountOnlyForPreTaxWithoutTaxCalculation()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<BenefitForm>();

        cut.Find("input[name='benefit-tax-calculation'][value='No']").Change(true);
        cut.Find("input#benefit-amount").Should().NotBeNull();

        cut.Find("input[name='benefit-entry-type'][value='Post Tax']").Change(true);

        cut.FindAll("input#benefit-amount").Should().BeEmpty();
        cut.FindAll("input[name='benefit-tax-calculation']").Should().BeEmpty();
    }

    [Fact]
    public void BenefitForm_RequiresCodeCompanyNamesTaxAmountAndEffectiveDate()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<BenefitForm>();

        cut.Find("input[name='benefit-tax-calculation'][value='No']").Change(true);
        cut.Find("button[type='submit']").Click();

        cut.FindAll(".validation-message").Select(node => node.TextContent).Should().Contain(message => message.Contains("Benefit Code"));
        cut.Markup.Should().Contain("Company is required");
        cut.FindAll(".validation-message").Select(node => node.TextContent).Should().Contain(message => message.Contains("Short Name"));
        cut.FindAll(".validation-message").Select(node => node.TextContent).Should().Contain(message => message.Contains("Long Name"));
        cut.FindAll(".validation-message").Select(node => node.TextContent).Should().Contain(message => message.Contains("Amount"));
        cut.FindAll(".validation-message").Select(node => node.TextContent).Should().Contain(message => message.Contains("Effective Date"));
    }

    [Fact]
    public void BenefitPage_ShowsMappingTypeAndElement()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Benefit>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Earning - Thưởng Tháng 13"));
    }

    [Fact]
    public void CompensationPage_ShowsMappingTypeAndAllElements()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Compensation>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Earning - Lương cơ bản, Thưởng KPI"));
    }

    [Fact]
    public void CompensationPage_ShowsListAndSearchesByCode()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Compensation>();

        cut.WaitForAssertion(() => cut.Markup.Should().Contain("Lương cơ bản"));
        cut.Find("input[type='search']").Input("KPI001");

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Thưởng KPI");
            cut.Markup.Should().NotContain("Lương cơ bản");
        });
    }

    [Fact]
    public void BenefitForm_CascadesMappingElementsByType()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<BenefitForm>();

        cut.Find("select#benefit-mapping-type").Change("Allowance");
        cut.Find("select#benefit-mapping-element").TextContent.Should().Contain("Phụ cấp điện thoại");
        cut.Find("select#benefit-mapping-element").TextContent.Should().NotContain("Thưởng KPI");

        cut.Find("select#benefit-mapping-type").Change("Earning");
        cut.Find("select#benefit-mapping-element").TextContent.Should().Contain("Thưởng KPI");
        cut.Find("select#benefit-mapping-element").TextContent.Should().NotContain("Phụ cấp điện thoại");
    }

    [Fact]
    public void CatalogForms_ExposeEveryPrototypeUnitGroupAndCascadeItsUnits()
    {
        using var ctx = new BunitContext();
        var groups = new[] { "Currency", "Quantity", "Time", "Frequency", "Transportation", "Data", "Service", "Food", "Financial", "People", "Misc", "Boolean", "Unlimited" };
        var expectedUnits = new Dictionary<string, string>
        {
            ["Currency"] = "VND",
            ["Quantity"] = "Cái (Each)",
            ["Time"] = "Giờ (Hour)",
            ["Frequency"] = "Lần (Time/Occurrence)",
            ["Transportation"] = "Km",
            ["Data"] = "KB",
            ["Service"] = "Gói dịch vụ (Package)",
            ["Food"] = "Suất (Meal)",
            ["Financial"] = "%",
            ["People"] = "Người (Person)",
            ["Misc"] = "Phần quà (Gift)",
            ["Boolean"] = "Có",
            ["Unlimited"] = "Không giới hạn"
        };
        var cut = ctx.RenderComponent<BenefitForm>();

        foreach (var group in groups)
        {
            cut.Find("select#benefit-unit-group").Change(group);
            cut.Find("select#benefit-unit").TextContent.Should().Contain(expectedUnits[group]);
        }

        var compensationCut = ctx.RenderComponent<CompensationForm>();
        foreach (var group in groups)
        {
            compensationCut.Find("select#compensation-unit-group").Change(group);
            compensationCut.Find("select#compensation-unit").TextContent.Should().Contain(expectedUnits[group]);
        }
    }

    [Fact]
    public void CompensationForm_CascadesBenefitUnitOptions()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<CompensationForm>();
        var unit = cut.Find("select#compensation-unit");

        unit.HasAttribute("disabled").Should().BeTrue();
        cut.Find("select#compensation-unit-group").Change("Currency");
        cut.Find("select#compensation-unit").HasAttribute("disabled").Should().BeFalse();
        cut.Find("select#compensation-unit").TextContent.Should().Contain("VND");

        cut.Find("select#compensation-unit-group").Change("Time");
        cut.Find("select#compensation-unit").TextContent.Should().Contain("Hour");
        cut.Find("select#compensation-unit").TextContent.Should().NotContain("VND");
    }

    [Fact]
    public async Task EditingSeededRecordsPopulatesRequiredNames()
    {
        using var ctx = CreateContext();
        var service = ctx.Services.GetRequiredService<ICatalogService>();
        var benefit = (await service.SearchBenefitsAsync(new(1, 25, "B13"), CancellationToken.None)).Items.Single();
        var compensation = (await service.SearchCompensationsAsync(new(1, 25, "BASE001"), CancellationToken.None)).Items.Single();

        var benefitCut = ctx.RenderComponent<BenefitForm>(parameters => parameters.Add(component => component.Model, benefit));
        benefitCut.Find("input#benefit-short-name").GetAttribute("value").Should().Be("Thưởng Tháng 13");
        benefitCut.Find("input#benefit-long-name").GetAttribute("value").Should().Be("Thưởng Tháng 13");

        var compensationCut = ctx.RenderComponent<CompensationForm>(parameters => parameters.Add(component => component.Model, compensation));
        compensationCut.Find("input#compensation-short-name").GetAttribute("value").Should().Be("Lương cơ bản");
        compensationCut.Find("input#compensation-long-name").GetAttribute("value").Should().Be("Lương cơ bản theo hợp đồng lao động");
    }

    [Fact]
    public void CompensationForm_MappingElementsAreMultiselectAndPersistAllSelections()
    {
        using var ctx = new BunitContext();
        CompensationCatalog? saved = null;
        var cut = ctx.RenderComponent<CompensationForm>(parameters => parameters
            .Add(component => component.OnSave, EventCallback.Factory.Create<CompensationCatalog>(this, item => saved = item)));

        cut.Find("select#compensation-mapping-type").Change("Earning");
        cut.Find("input[name='compensation-mapping-element'][value='Thưởng KPI']").Change(true);
        cut.Find("input[name='compensation-mapping-element'][value='Thưởng hiệu suất']").Change(true);

        cut.Find("input#compensation-code").Change("C-MULTI");
        cut.Find("input#compensation-short-name").Change("Multi");
        cut.Find("input#compensation-long-name").Change("Multi long");
        cut.Find("input[name='compensation-company'][value='FPT']").Change(true);
        cut.Find("input#compensation-effective-date").Change("2026-08-13");
        cut.Find("button[type='submit']").Click();

        saved.Should().NotBeNull();
        saved!.MappingElements.Should().BeEquivalentTo(new[] { "Thưởng KPI", "Thưởng hiệu suất" });
    }

    [Fact]
    public async Task BenefitPage_SaveReloadsListAndShowsSavedToast()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Benefit>();
        cut.WaitForAssertion(() => cut.Find("button.create-benefit"));
        cut.Find("button.create-benefit").Click();

        cut.Find("input#benefit-code").Change("B-UI-TEST");
        cut.Find("input#benefit-short-name").Change("UI benefit");
        cut.Find("input#benefit-long-name").Change("UI benefit long name");
        cut.Find("input#benefit-effective-date").Change("2026-08-13");
        cut.Find("input[name='benefit-company'][value='FPT']").Change(true);
        cut.Find("button[type='submit']").Click();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("UI benefit");
            cut.Markup.Should().Contain("Saved");
            cut.FindAll("section[role='dialog']").Should().BeEmpty();
        });

        var service = ctx.Services.GetRequiredService<ICatalogService>();
        (await service.SearchBenefitsAsync(new(1, 25, "B-UI-TEST"), CancellationToken.None))
            .Items.Should().ContainSingle();
    }

    [Fact]
    public async Task BenefitPage_CancelDeleteLeavesStoreUnchanged()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<Benefit>();
        cut.WaitForAssertion(() => cut.Find("button.delete-benefit"));
        var service = ctx.Services.GetRequiredService<ICatalogService>();
        var before = (await service.SearchBenefitsAsync(new(1, 25), CancellationToken.None)).TotalCount;

        cut.Find("button.delete-benefit").Click();
        cut.Find("button.cancel").Click();

        var after = (await service.SearchBenefitsAsync(new(1, 25), CancellationToken.None)).TotalCount;
        after.Should().Be(before);
        cut.FindAll(".confirm-dialog").Should().BeEmpty();
    }

    private static BunitContext CreateContext()
    {
        var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        return ctx;
    }
}
