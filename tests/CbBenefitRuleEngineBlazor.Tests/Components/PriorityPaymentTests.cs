using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Application.Validation;
using CbBenefitRuleEngineBlazor.Components.Pages.Rules;
using PaymentInformationPage = CbBenefitRuleEngineBlazor.Components.Pages.Rules.PaymentInformation;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class PriorityPaymentTests
{
    [Fact]
    public void PriorityForm_RejectsDuplicatePriority()
    {
        var set = MockSeedData.PrioritySetWithDuplicateValues();

        var result = PriorityValidator.Validate(set);

        result.Errors.Should().Contain(x => x.Code == "DuplicatePriority");
    }

    [Fact]
    public async Task PrioritySettings_ReorderAndSavePersistsNewOrderAndPriorities()
    {
        using var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<IPriorityService, MockPriorityService>();
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();

        var cut = ctx.RenderComponent<PrioritySettings>();
        cut.Find("button.edit-priority-set").Click();
        cut.Find("button.move-priority-down").Click();
        cut.Find("button.save-priority").Click();

        var persisted = (await new MockPriorityService(store).GetAllAsync(CancellationToken.None)).Single();
        persisted.Details.Select(detail => detail.Rule).Should().ContainInOrder("Phụ cấp điện thoại FPT IS", "Thưởng Tháng 13");
        persisted.Details.Select(detail => detail.Priority).Should().ContainInOrder(1, 2);
    }

    [Fact]
    public async Task PrioritySettings_DraggingEarlierRowOntoLaterRowPlacesItBeforeTarget()
    {
        using var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<IPriorityService, MockPriorityService>();
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();

        var cut = ctx.RenderComponent<PrioritySettings>();
        cut.Find("button.edit-priority-set").Click();
        cut.Find("button.add-priority-row").Click();
        var rows = cut.FindAll(".priority-row");
        rows[2].QuerySelector("select.priority-rule")!.Change("BR-001");
        cut.FindAll(".priority-row")[0].TriggerEvent("ondragstart", new DragEventArgs());
        cut.FindAll(".priority-row")[2].TriggerEvent("ondrop", new DragEventArgs());
        cut.Find("button.save-priority").Click();

        var persisted = (await new MockPriorityService(store).GetAllAsync(CancellationToken.None)).Single();
        persisted.Details.Select(detail => detail.Rule).Should().ContainInOrder("Phụ cấp điện thoại FPT IS", "Thưởng Tháng 13");
        persisted.Details.Select(detail => detail.Priority).Should().ContainInOrder(1, 2);
    }

    [Fact]
    public async Task PriorityService_ReordersAndPersistsPrioritySet()
    {
        var service = new MockPriorityService(new InMemoryAppStore());
        var value = MockSeedData.PrioritySetWithDuplicateValues();
        value.MatchStrategy = "AllMatch";

        var saved = await service.SaveAsync(value, CancellationToken.None);

        saved.Details.Select(x => x.Priority).Should().ContainInOrder(1, 1);
        (await service.GetAllAsync(CancellationToken.None)).Should().ContainSingle(x => x.Id == saved.Id);
    }

    [Fact]
    public void PaymentInformationValidator_RejectsEmptyConditionGroupId()
    {
        var value = MockSeedData.NewPaymentInformation();
        value.ConditionGroup = string.Empty;
        value.ConditionGroupId = Guid.Empty;
        value.ConditionGroupIds.Clear();

        var result = PaymentInformationValidator.Validate(value);

        result.Errors.Should().Contain(error => error.Code == "ConditionGroupRequired");
    }

    [Fact]
    public void PaymentInformationValidator_RejectsOnlyEmptyConditionGroupIds()
    {
        var value = MockSeedData.NewPaymentInformation();
        value.ConditionGroup = string.Empty;
        value.ConditionGroupId = null;
        value.ConditionGroupIds = [Guid.Empty];

        var result = PaymentInformationValidator.Validate(value);

        result.Errors.Should().Contain(error => error.Code == "ConditionGroupRequired");
    }

    [Fact]
    public async Task PaymentInformationService_RejectsDuplicateRuleConditionScope()
    {
        var service = new MockPaymentInformationService(new InMemoryAppStore());
        var first = MockSeedData.NewPaymentInformation();
        var second = MockSeedData.NewPaymentInformation();
        second.Id = Guid.NewGuid();

        await service.SaveAsync(first, CancellationToken.None);
        Func<Task> action = async () => await service.SaveAsync(second, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*already exists*");
    }

    [Fact]
    public async Task PaymentInformationService_DistinctConditionGroupIdsAreNotDuplicatesWhenTextMatches()
    {
        var store = new InMemoryAppStore();
        var service = new MockPaymentInformationService(store);
        var first = MockSeedData.NewPaymentInformation();
        var second = MockSeedData.NewPaymentInformation();
        second.Id = Guid.NewGuid();
        second.ConditionGroupId = Guid.NewGuid();
        second.ConditionGroupIds = [second.ConditionGroupId.Value];

        await service.SaveAsync(first, CancellationToken.None);
        var saved = await service.SaveAsync(second, CancellationToken.None);

        saved.ConditionGroupId.Should().Be(second.ConditionGroupId);
    }

    [Fact]
    public async Task PaymentInformationService_RejectsDuplicateWhenConditionGroupUsesTextInsteadOfId()
    {
        var store = new InMemoryAppStore();
        var service = new MockPaymentInformationService(store);
        var first = MockSeedData.NewPaymentInformation();
        var second = MockSeedData.NewPaymentInformation();
        second.Id = Guid.NewGuid();
        first.ConditionGroupId = null;
        first.ConditionGroupIds.Clear();
        second.ConditionGroupId = null;
        second.ConditionGroupIds.Clear();

        await service.SaveAsync(first, CancellationToken.None);
        var action = () => service.SaveAsync(second, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already exists*");
    }

    [Fact]
    public void PrioritySettings_RendersStrategiesAndSupportsAddingRows()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<IPriorityService, MockPriorityService>();
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();

        var cut = ctx.RenderComponent<PrioritySettings>();
        cut.Find("button.create-priority-set").Click();
        cut.Find("input[name='priority-name']").Input("New priority set");
        cut.Find("select[name='priority-strategy']").Change("AllMatch");
        cut.Find("button.add-priority-row").Click();

        cut.Find("select[name='priority-strategy']").GetAttribute("value").Should().Be("AllMatch");
        cut.FindAll(".priority-row").Should().HaveCount(2);
        cut.FindAll(".priority-input").Select(input => input.GetAttribute("value")).Should().ContainInOrder("1", "2");
    }

    [Fact]
    public void PaymentInformationValidator_RequiresOffCycleDateAndRecurrenceFields()
    {
        var value = MockSeedData.NewPaymentInformation();
        value.PaymentMethod = "Off-cycle";
        value.PayrollSubPeriod = null;
        value.IsRecurring = true;
        value.FromDate = null;
        value.ToDate = null;

        var result = PaymentInformationValidator.Validate(value);

        result.Errors.Select(error => error.Code).Should().Contain(["FromDateRequired", "ToDateRequired", "FrequencyRequired", "RecurrenceRuleRequired"]);
    }

    [Fact]
    public async Task PaymentInformationPage_SavesOnCycleConfiguration()
    {
        using var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
        ctx.Services.AddScoped<IPaymentInformationService, MockPaymentInformationService>();
        ctx.Services.AddScoped<IPaymentInformationDeletionService, MockPaymentInformationService>();

        var cut = ctx.RenderComponent<PaymentInformationPage>();
        cut.Find("button.create-payment-information").Click();
        var rule = (await new MockBenefitRuleService(store).SearchAsync(new(1, 100), CancellationToken.None)).Items.First();
        cut.Find("select[name='payment-rule']").Change(rule.Id.ToString());
        cut.Find("select[name='payment-payroll-sub-period']").Change("Tháng 01/2027 – Kỳ chính");
        cut.Find("input[name='payment-company']").Input("FPT IS");
        cut.Find("button.save-payment").Click();

        await cut.InvokeAsync(() => Task.CompletedTask);
        cut.Markup.Should().Contain("Đã lưu Thông tin chi trả");
        (await new MockPaymentInformationService(store).GetByRuleAsync(rule.Id, CancellationToken.None)).Should().HaveCount(2);
    }

    [Fact]
    public async Task PaymentInformationService_SynchronizesAllPaymentReferencesForRule()
    {
        var store = new InMemoryAppStore();
        var ruleService = new MockBenefitRuleService(store);
        var paymentService = new MockPaymentInformationService(store);
        var ruleId = (await ruleService.SearchAsync(new(1, 100), CancellationToken.None)).Items.First().Id;
        var first = (await paymentService.GetByRuleAsync(ruleId, CancellationToken.None)).Single();
        var second = MockSeedData.NewPaymentInformation();
        second.Id = Guid.NewGuid();
        second.RuleId = ruleId;
        second.ConditionGroupId = Guid.NewGuid();
        second.ConditionGroupIds = [second.ConditionGroupId.Value];
        second.ConditionGroup = "Điều kiện phụ";

        await paymentService.SaveAsync(second, CancellationToken.None);
        var hydrated = (await ruleService.GetAsync(ruleId, CancellationToken.None))!;

        hydrated.PaymentInformations.Select(payment => payment.Id).Should().Contain([first.Id, second.Id]);
        hydrated.PaymentInformation!.Id.Should().Be(hydrated.PaymentInformations.First().Id);
        using (var ctx = new BunitContext())
        {
            ctx.Services.AddSingleton(store);
            ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
            var editor = ctx.RenderComponent<BenefitRuleEditor>(parameters => parameters.Add(component => component.Rule, hydrated));
            editor.FindAll(".payment-information-list-item").Should().HaveCount(2);
        }

        await paymentService.DeleteAsync(first.Id, CancellationToken.None);
        hydrated = (await ruleService.GetAsync(ruleId, CancellationToken.None))!;
        hydrated.PaymentInformations.Should().ContainSingle(payment => payment.Id == second.Id);
        hydrated.PaymentInformation!.Id.Should().Be(second.Id);
    }

    [Fact]
    public async Task PaymentInformationService_SynchronizesRuleReferenceOnSaveAndDelete()
    {
        var store = new InMemoryAppStore();
        var ruleService = new MockBenefitRuleService(store);
        var paymentService = new MockPaymentInformationService(store);
        var ruleId = (await ruleService.SearchAsync(new(1, 100), CancellationToken.None)).Items.First().Id;
        var payment = (await paymentService.GetByRuleAsync(ruleId, CancellationToken.None)).Single();
        payment.PayrollSubPeriod = "Tháng 02/2027 – Kỳ chính";

        await paymentService.SaveAsync(payment, CancellationToken.None);
        (await ruleService.GetAsync(ruleId, CancellationToken.None))!.PaymentInformation!.PayrollSubPeriod.Should().Be("Tháng 02/2027 – Kỳ chính");

        await paymentService.DeleteAsync(payment.Id, CancellationToken.None);
        (await ruleService.GetAsync(ruleId, CancellationToken.None))!.PaymentInformation.Should().BeNull();
    }

    [Fact]
    public async Task MockBenefitRuleService_SaveSynchronizesPaymentServiceReference()
    {
        var store = new InMemoryAppStore();
        var ruleService = new MockBenefitRuleService(store);
        var paymentService = new MockPaymentInformationService(store);
        var ruleId = (await ruleService.SearchAsync(new(1, 100), CancellationToken.None)).Items.First().Id;
        var rule = (await ruleService.GetAsync(ruleId, CancellationToken.None))!;
        rule.PaymentInformation!.PayrollSubPeriod = "Tháng 03/2027 – Kỳ chính";

        await ruleService.SaveDraftAsync(rule, CancellationToken.None);

        (await paymentService.GetByRuleAsync(ruleId, CancellationToken.None)).Single().PayrollSubPeriod.Should().Be("Tháng 03/2027 – Kỳ chính");
    }

    [Fact]
    public async Task MockBenefitRuleService_RejectsDuplicatePaymentWhenSavingRule()
    {
        var store = new InMemoryAppStore();
        var service = new MockBenefitRuleService(store);
        var ruleId = (await service.SearchAsync(new(1, 100), CancellationToken.None)).Items.First().Id;
        var rule = (await service.GetAsync(ruleId, CancellationToken.None))!;
        rule.PaymentInformation = MockSeedData.NewPaymentInformation();
        rule.PaymentInformation.RuleId = rule.Id;
        rule.PaymentInformation.ConditionGroupId = rule.IfGroup.Id;
        rule.PaymentInformation.ConditionGroupIds = [rule.IfGroup.Id];
        rule.PaymentInformation.OrganizationCompany = null;

        var action = () => service.SaveDraftAsync(rule, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already exists*");
    }

    [Fact]
    public async Task MockBenefitRuleService_RemovesPaymentWhenRuleBecomesNonCash()
    {
        var store = new InMemoryAppStore();
        var service = new MockBenefitRuleService(store);
        var ruleId = (await service.SearchAsync(new(1, 100), CancellationToken.None)).Items.First().Id;
        var rule = (await service.GetAsync(ruleId, CancellationToken.None))!;
        rule.BenefitType = BenefitType.NonCashTaxable;
        rule.PaymentInformation = null;

        await service.SaveDraftAsync(rule, CancellationToken.None);

        (await new MockPaymentInformationService(store).GetByRuleAsync(rule.Id, CancellationToken.None)).Should().BeEmpty();
    }

    [Fact]
    public void BenefitRuleEditor_CashRequiresPaymentInformation()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var rule = MockSeedData.NewDraftRule();
        rule.PaymentInformation = null;
        var saved = false;

        var cut = ctx.RenderComponent<BenefitRuleEditor>(p => p
            .Add(x => x.Rule, rule)
            .Add(x => x.Saved, EventCallback.Factory.Create<BenefitRule>(this, _ => saved = true)));

        cut.Find("button.save-draft").Click();

        saved.Should().BeFalse();
        cut.Markup.Should().Contain("Payment Information is required for Cash benefits");
    }

    [Fact]
    public void BenefitRuleEditor_NonCashHidesPaymentAndSkipsPaymentValidation()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var rule = MockSeedData.NewDraftRule();
        rule.BenefitType = BenefitType.NonCashTaxable;
        rule.PaymentInformation = null;
        var saved = false;

        var cut = ctx.RenderComponent<BenefitRuleEditor>(p => p
            .Add(x => x.Rule, rule)
            .Add(x => x.Saved, EventCallback.Factory.Create<BenefitRule>(this, _ => saved = true)));

        cut.Find("button.save-draft").Click();

        saved.Should().BeTrue();
        cut.Markup.Should().NotContain("Payment Information is required");
        cut.Markup.Should().NotContain("payment-information-card");
    }
}
