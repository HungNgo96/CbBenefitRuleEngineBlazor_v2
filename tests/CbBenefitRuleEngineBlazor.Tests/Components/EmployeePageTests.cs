using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Components.Pages.Employee;
using EmployeeBenefitPage = CbBenefitRuleEngineBlazor.Components.Pages.Employee.EmployeeBenefit;
using EmployeeBenefitEntity = CbBenefitRuleEngineBlazor.Domain.Entities.EmployeeBenefit;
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
    public async Task SaveAsync_RejectsNonPositiveMonetaryAmount()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        var invalidItem = new EmployeeBenefitEntity
        {
            EmployeeId = "FE-2204",
            Type = "Benefit",
            Element = "Voucher quà tặng",
            ValueType = "Cash",
            Amount = 0,
            EffectiveStartDate = new DateOnly(2026, 8, 13)
        };

        var action = () => sut.SaveAsync(invalidItem, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*positive number*");
    }

    [Fact]
    public async Task SaveAsync_RejectsNonPositiveAmountWhenTypeIsMissingOrUnknown()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        foreach (var type in new[] { null, "Other" })
        {
            var invalidItem = new EmployeeBenefitEntity
            {
                EmployeeId = "FE-2204",
                Type = type!,
                Element = "Voucher quà tặng",
                ValueType = "Non-Cash",
                Amount = -1,
                EffectiveStartDate = new DateOnly(2026, 8, 13)
            };

            var action = () => sut.SaveAsync(invalidItem, CancellationToken.None);

            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage("*positive number*");
        }
    }

    [Fact]
    public async Task SaveAsync_NormalizesNonQuantifiableAliasesAndZeroesAmount()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        foreach (var valueType in new[] { "NonQuantifiable", "non-quantifiable" })
        {
            var saved = await sut.SaveAsync(new EmployeeBenefitEntity
            {
                EmployeeId = "FE-2204",
                Type = "Other",
                Element = "Wellness Day",
                ValueType = valueType,
                Amount = 999,
                Note = "Wellness description",
                EffectiveStartDate = new DateOnly(2026, 8, 13)
            }, CancellationToken.None);

            saved.ValueType.Should().Be("Non-Quantifiable");
            saved.Amount.Should().Be(0);
        }
    }

    [Fact]
    public async Task SaveAsync_RejectsNonQuantifiableItemWithoutDescription()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        var invalidItem = new EmployeeBenefitEntity
        {
            EmployeeId = "FE-2204",
            Type = "Benefit",
            Element = "Wellness Day",
            ValueType = "Non-Quantifiable",
            Amount = 0,
            EffectiveStartDate = new DateOnly(2026, 8, 13),
            Note = "  "
        };

        var action = () => sut.SaveAsync(invalidItem, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*description*");
    }

    [Fact]
    public async Task SaveAttributeAsync_RejectsValueThatDoesNotMatchParameterDataType()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        var invalidAttribute = new EmployeeBenefitAttribute
        {
            EmployeeId = "FE-2204",
            ParameterCode = "SONAM_TNIEM",
            DataType = ParameterDataType.Integer,
            Value = "not-a-number",
            StartDate = new DateOnly(2026, 8, 13)
        };

        var action = () => sut.SaveAttributeAsync(invalidAttribute, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Integer*");
    }

    [Fact]
    public async Task SaveAttributeAsync_RejectsBooleanDecimalAndDateMismatches()
    {
        var store = new InMemoryAppStore();
        var catalog = new MockCatalogService(store);
        foreach (var (code, dataType) in new[]
        {
            ("VALID_BOOL", ParameterDataType.Boolean),
            ("VALID_DECIMAL", ParameterDataType.Decimal),
            ("VALID_DATE", ParameterDataType.Date)
        })
        {
            await catalog.SaveParameterAsync(new ParameterDefinition
            {
                Code = code,
                Name = code,
                DataCategory = "Value",
                DataType = dataType,
                EffectiveFrom = new DateOnly(2026, 1, 1)
            }, CancellationToken.None);
        }

        var sut = new MockEmployeeBenefitService(store);
        var invalidValues = new[]
        {
            ("VALID_BOOL", "yes", "Boolean"),
            ("VALID_DECIMAL", "not-decimal", "Decimal"),
            ("VALID_DATE", "not-a-date", "Date")
        };

        foreach (var (parameterCode, value, dataType) in invalidValues)
        {
            var action = () => sut.SaveAttributeAsync(new EmployeeBenefitAttribute
            {
                EmployeeId = "FE-2204",
                ParameterCode = parameterCode,
                Value = value,
                StartDate = new DateOnly(2026, 8, 13)
            }, CancellationToken.None);

            await action.Should().ThrowAsync<InvalidOperationException>()
                .WithMessage($"*{dataType}*");
        }
    }

    [Fact]
    public async Task SaveAsync_AndSaveAttributeAsync_AcceptValidValues()
    {
        var sut = new MockEmployeeBenefitService(new InMemoryAppStore());
        var benefit = await sut.SaveAsync(new EmployeeBenefitEntity
        {
            EmployeeId = "FE-2204",
            Type = "Benefit",
            Element = "Voucher quà tặng",
            ValueType = "Cash",
            Amount = 100,
            EffectiveStartDate = new DateOnly(2026, 8, 13)
        }, CancellationToken.None);
        var nonQuantifiable = await sut.SaveAsync(new EmployeeBenefitEntity
        {
            EmployeeId = "FE-2204",
            Type = "Benefit",
            Element = "Wellness Day",
            ValueType = "Non-Quantifiable",
            Note = "One wellness day per quarter.",
            EffectiveStartDate = new DateOnly(2026, 8, 13)
        }, CancellationToken.None);
        var attribute = await sut.SaveAttributeAsync(new EmployeeBenefitAttribute
        {
            EmployeeId = "FE-2204",
            ParameterCode = "SONAM_TNIEM",
            DataType = ParameterDataType.Integer,
            Value = "7",
            StartDate = new DateOnly(2026, 8, 13)
        }, CancellationToken.None);

        benefit.Amount.Should().Be(100);
        nonQuantifiable.Amount.Should().Be(0);
        attribute.Value.Should().Be("7");
    }

    [Fact]
    public void EmployeeBenefitForm_RejectsNonPositiveAmountInTheUi()
    {
        using var ctx = new BunitContext();
        EmployeeBenefitEntity? saved = null;
        var cut = ctx.RenderComponent<EmployeeBenefitForm>(p => p.Add(x => x.OnSave,
            Microsoft.AspNetCore.Components.EventCallback.Factory.Create<EmployeeBenefitEntity>(this, value => saved = value)));

        cut.Find("select#employee-benefit-employee").Change("FE-2204");
        cut.Find("input#employee-benefit-start-date").Change("2026-08-13");
        cut.Find("select#employee-benefit-type").Change("Benefit");
        cut.Find("select#employee-benefit-element").Change("Voucher quà tặng");
        cut.Find("input#employee-benefit-amount").Change("0");
        cut.Find("button[type='submit']").Click();

        saved.Should().BeNull();
        cut.Markup.Should().Contain("Amount must be a positive number");
    }

    [Fact]
    public void EmployeeBenefitAttributes_RejectsInvalidIntegerInTheUi()
    {
        using var ctx = CreateContext();
        var cut = ctx.RenderComponent<EmployeeBenefitAttributes>();
        cut.Find("button.create-employee-attribute").Click();
        cut.Find("select#employee-attribute-parameter").Change("SONAM_TNIEM");
        cut.Find("input#employee-attribute-value-integer").Change("not-a-number");
        cut.Find("button[type='submit']").Click();

        cut.Markup.Should().Contain("Integer value is invalid");
    }

    [Fact]
    public void EmployeeBenefitDetail_RequiresDescriptionForNonQuantifiableItems()
    {
        using var ctx = CreateContext();
        var employee = ctx.Services.GetRequiredService<InMemoryAppStore>().EmployeesSnapshot().Single(item => item.EmployeeId == "FE-2204");
        var cut = ctx.RenderComponent<EmployeeBenefitDetail>(p => p.Add(x => x.EmployeeId, employee.Id));
        cut.Find("button.add-employee-benefit-item").Click();
        cut.Find("input[name='employee-benefit-value-type'][value='Non-Quantifiable']").Change(true);
        cut.Find("input#detail-benefit-name").Change("New wellness item");
        cut.Find("input#detail-benefit-start-date").Change("2026-08-13");
        cut.Find("button[type='submit']").Click();

        cut.Markup.Should().Contain("Description is required for Non-Quantifiable items");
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
