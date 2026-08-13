using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Components.Pages.Employee;
using EmployeeBenefitPage = CbBenefitRuleEngineBlazor.Components.Pages.Employee.EmployeeBenefit;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class EmployeePageTests
{
    [Fact]
    public async Task SearchAsync_FiltersByEmployeeId()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());

        var result = await sut.SearchAsync(
            new EmployeeBenefitSearchQuery("FE-2204", null, null),
            CancellationToken.None);

        result.Items.Should().OnlyContain(item => item.EmployeeId == "FE-2204");
    }

    [Fact]
    public void EmployeeBenefitPage_ShowsPrototypeColumnsAndSearchFields()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<EmployeeBenefitPage>();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Employee ID");
            cut.Markup.Should().Contain("Date of Birth");
            cut.Markup.Should().Contain("Non-Cash");
            cut.Find("input[name='employee-id']").Should().NotBeNull();
            cut.Find("input[name='national-id']").Should().NotBeNull();
        });
    }

    [Fact]
    public void EmployeeBenefitCompensationPage_CreateShowsPrototypeFormFields()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<EmployeeBenefitCompensation>();

        cut.Find("button.create-employee-benefit").Click();

        cut.Find("section[role='dialog']").TextContent.Should().Contain("Employee Benefit & Compensation");
        cut.Find("select#employee-benefit-employee").Should().NotBeNull();
        cut.Find("input#employee-benefit-start-date").Should().NotBeNull();
        cut.Find("input#employee-benefit-end-date").Should().NotBeNull();
        cut.Find("select#employee-benefit-type").Should().NotBeNull();
        cut.Find("select#employee-benefit-element").Should().NotBeNull();
        cut.Find("input#employee-benefit-amount").Should().NotBeNull();
        cut.Find("select#employee-benefit-currency").Should().NotBeNull();
        cut.Find("input[name='employee-benefit-have-decision']").Should().NotBeNull();
        cut.Find("textarea#employee-benefit-note").Should().NotBeNull();
    }

    [Fact]
    public void EmployeeBenefitForm_CascadesElementsByType()
    {
        using var ctx = new BunitContext();
        var cut = ctx.RenderComponent<EmployeeBenefitForm>();

        cut.Find("select#employee-benefit-type").Change("Compensation");
        cut.Find("select#employee-benefit-element").TextContent.Should().Contain("Thưởng KPI");
        cut.Find("select#employee-benefit-element").TextContent.Should().NotContain("Voucher quà tặng");

        cut.Find("select#employee-benefit-type").Change("Benefit");
        cut.Find("select#employee-benefit-element").TextContent.Should().Contain("Voucher quà tặng");
    }

    [Fact]
    public void EmployeeBenefitAttributes_UsesSelectedParameterDataType()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<EmployeeBenefitAttributes>();
        cut.Find("button.create-employee-attribute").Click();

        cut.Find("select#employee-attribute-parameter").Change("SONAM_TNIEM");
        cut.Find("input#employee-attribute-value-integer").Should().NotBeNull();
        cut.FindAll("input#employee-attribute-value-text").Should().BeEmpty();

        cut.Find("select#employee-attribute-parameter").Change("CTY");
        cut.Find("input#employee-attribute-value-text").Should().NotBeNull();
    }

    [Fact]
    public void EmployeeBenefitDetail_ShowsTotalsAndValueTypeChoices()
    {
        using var ctx = CreateContext();
        var employee = ctx.Services.GetRequiredService<InMemoryAppStore>().EmployeesSnapshot().Single(item => item.EmployeeId == "FE-2204");
        var cut = ctx.RenderComponent<EmployeeBenefitDetail>(p => p.Add(x => x.EmployeeId, employee.Id));

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Nguyễn Thị Hương");
            cut.Markup.Should().Contain("Tổng Cash");
            cut.Markup.Should().Contain("13.500.000");
            cut.Markup.Should().Contain("Non-Quantifiable");
        });

        cut.Find("button.add-employee-benefit-item").Click();
        cut.Find("input[name='employee-benefit-value-type'][value='Non-Quantifiable']").Should().NotBeNull();
    }

    private static BunitContext CreateContext()
    {
        var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        ctx.Services.AddScoped<IEmployeeService, MockEmployeeService>();
        ctx.Services.AddScoped<IEmployeeBenefitService, MockEmployeeBenefitService>();
        return ctx;
    }
}

internal static class InMemoryAppStoreTestExtensions
{
    public static IReadOnlyList<Employee> EmployeesSnapshot(this InMemoryAppStore store)
    {
        var service = new MockEmployeeService(store);
        return service.SearchEmployeesAsync(new(1, 100), CancellationToken.None).GetAwaiter().GetResult().Items;
    }
}
