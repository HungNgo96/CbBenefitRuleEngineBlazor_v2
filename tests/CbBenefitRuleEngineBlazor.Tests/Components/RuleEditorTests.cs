using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Application.Abstractions;
using CbBenefitRuleEngineBlazor.Components.Pages.Rules;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class RuleEditorTests
{
    [Fact]
    public void ConditionBuilder_AddCondition_UpdatesRows()
    {
        using var ctx = new BunitContext();
        var rule = MockSeedData.NewDraftRule();
        var cut = ctx.RenderComponent<ConditionBuilder>(p => p.Add(x => x.Group, rule.IfGroup));

        cut.Find("button.add-condition").Click();

        cut.FindAll("tr.condition-row").Count.Should().Be(2);
    }

    [Fact]
    public void ConditionBuilder_CanRemoveConditionAndSwitchBetweenAndOr()
    {
        using var ctx = new BunitContext();
        var rule = MockSeedData.NewDraftRule();
        var cut = ctx.RenderComponent<ConditionBuilder>(p => p.Add(x => x.Group, rule.IfGroup));

        cut.Find("button.add-condition").Click();
        cut.FindAll("button.condition-or")[1].Click();
        cut.FindAll("button.remove-condition")[1].Click();

        cut.FindAll("tr.condition-row").Should().HaveCount(1);
        cut.Find("select[name='logical-operator']").GetAttribute("value").Should().Be("Or");
    }

    [Fact]
    public void ConditionBuilder_ExclusionRowsAreNotValidatedWhenDisabled()
    {
        using var ctx = new BunitContext();
        var rule = MockSeedData.NewDraftRule();
        rule.ExclusionEnabled = false;
        rule.ExclusionGroup.Conditions[0].CriterionCode = string.Empty;
        var cut = ctx.RenderComponent<ConditionBuilder>(p => p
            .Add(x => x.Group, rule.ExclusionGroup)
            .Add(x => x.Enabled, false)
            .Add(x => x.Title, "Exclusion"));

        cut.Find("button.add-condition").Click();

        cut.FindAll("tr.condition-row").Should().HaveCount(2);
        cut.Markup.Should().Contain("Exclusion");
    }

    [Fact]
    public async Task MockBenefitRuleService_ActivatesOnlyValidRule()
    {
        var sut = new MockBenefitRuleService(new InMemoryAppStore());
        var rule = MockSeedData.NewDraftRule();
        var saved = await sut.SaveDraftAsync(rule, CancellationToken.None);

        await sut.ActivateAsync(saved.Id, CancellationToken.None);

        (await sut.GetAsync(saved.Id, CancellationToken.None))!.Status.Should().Be(RuleStatus.Active);
    }

    [Fact]
    public async Task MockBenefitRuleService_RejectsActivationWithoutThenResult()
    {
        var sut = new MockBenefitRuleService(new InMemoryAppStore());
        var rule = MockSeedData.NewDraftRule();
        rule.ResultAttributes.Clear();
        var saved = await sut.SaveDraftAsync(rule, CancellationToken.None);

        var action = () => sut.ActivateAsync(saved.Id, CancellationToken.None);

        await action.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*result attribute*");
    }

    [Fact]
    public void BenefitRuleEditor_DoesNotMutateOriginalUntilSave()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var rule = MockSeedData.NewDraftRule();
        var originalName = rule.RuleName;
        var cut = ctx.RenderComponent<BenefitRuleEditor>(p => p.Add(x => x.Rule, rule));

        cut.Find("input[name='rule-name']").Input("Changed before save");

        rule.RuleName.Should().Be(originalName);
    }

    [Fact]
    public void BenefitRules_RendersPrototypeColumnsAndSeededRules()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
        var cut = ctx.RenderComponent<BenefitRules>();

        cut.WaitForAssertion(() =>
        {
            cut.Markup.Should().Contain("Rule Code");
            cut.Markup.Should().Contain("Danh mục quy tắc");
            cut.Markup.Should().Contain("BR-001");
        });
    }

    [Fact]
    public async Task BenefitRuleDetail_ToolbarSaveDraftUsesCurrentEditedDraft()
    {
        using var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var service = new MockBenefitRuleService(store);
        var rule = MockSeedData.NewDraftRule();
        rule.Id = Guid.NewGuid();
        var cut = ctx.RenderComponent<BenefitRuleDetail>(p => p.Add(x => x.Rule, rule));

        cut.Find("input[name='rule-name']").Input("Edited from toolbar");
        cut.Find("button.save-draft").Click();

        var saved = await service.GetAsync(rule.Id, CancellationToken.None);
        saved!.RuleName.Should().Be("Edited from toolbar");
        saved.Status.Should().Be(RuleStatus.Draft);
    }

    [Fact]
    public async Task BenefitRuleDetail_ToolbarActivateUsesCurrentEditedDraft()
    {
        using var ctx = new BunitContext();
        var store = new InMemoryAppStore();
        ctx.Services.AddSingleton(store);
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var service = new MockBenefitRuleService(store);
        var rule = MockSeedData.NewDraftRule();
        var savedRule = await service.SaveDraftAsync(rule, CancellationToken.None);
        var cut = ctx.RenderComponent<BenefitRuleDetail>(p => p.Add(x => x.Rule, savedRule));

        cut.Find("input[name='rule-name']").Input("Edited before activation");
        cut.Find("button.activate-rule").Click();

        var saved = await service.GetAsync(savedRule.Id, CancellationToken.None);
        saved!.RuleName.Should().Be("Edited before activation");
        saved.Status.Should().Be(RuleStatus.Active);
    }

    [Fact]
    public void RulePreview_UsesExclusionAndConnector()
    {
        var rule = MockSeedData.NewDraftRule();
        rule.ExclusionEnabled = true;
        rule.ExclusionGroup.LogicalOperator = LogicalOperator.And;
        rule.ExclusionGroup.Conditions =
        [
            new RuleCondition { CriterionName = "Maternity Leave", Value = "Có" },
            new RuleCondition { CriterionName = "Probation", Value = "Có" }
        ];

        var preview = CbBenefitRuleEngineBlazor.Application.Contracts.RulePreviewFormatter.Format(rule);

        preview.Should().Contain("loại trừ: có Maternity Leave là Có và có Probation là Có");
        preview.Should().NotContain("loại trừ: có Maternity Leave là Có hoặc có Probation là Có");
    }

    [Fact]
    public void BenefitRuleEditor_RefreshesSiblingPreviewAfterConditionEdit()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var cut = ctx.RenderComponent<BenefitRuleEditor>(p => p.Add(x => x.Rule, MockSeedData.NewDraftRule()));

        cut.Find("input.condition-value").Input("Preview changed immediately");

        cut.Find(".preview-copy").TextContent.Should().Contain("Preview changed immediately");
    }

    [Fact]
    public void BenefitRuleEditor_RefreshesSiblingPreviewAfterResultEdit()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var cut = ctx.RenderComponent<BenefitRuleEditor>(p => p.Add(x => x.Rule, MockSeedData.NewDraftRule()));

        cut.Find("input.result-value").Input("Updated result");

        cut.Find(".preview-copy").TextContent.Should().Contain("Updated result");
    }

    [Fact]
    public void BenefitRuleDetail_ShowsStatefulToolbarAndDisablesSyncForDraft()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddSingleton<InMemoryAppStore>();
        ctx.Services.AddScoped<IBenefitRuleService, MockBenefitRuleService>();
        ctx.Services.AddScoped<ICatalogService, MockCatalogService>();
        var cut = ctx.RenderComponent<BenefitRuleDetail>(p => p.Add(x => x.Rule, MockSeedData.NewDraftRule()));

        cut.Find("button.save-draft").TextContent.Should().Contain("Lưu nháp");
        cut.Find("button.sync-now").HasAttribute("disabled").Should().BeTrue();
        cut.Find("button.dry-run").Should().NotBeNull();
        cut.Find("button.activate-rule").Should().NotBeNull();
        cut.Find("button.delete-rule").Should().NotBeNull();
    }

    [Fact]
    public void ResultAttributeEditor_AlwaysKeepsOneRow()
    {
        using var ctx = new BunitContext();
        var rule = MockSeedData.NewDraftRule();
        var cut = ctx.RenderComponent<ResultAttributeEditor>(p => p.Add(x => x.Attributes, rule.ResultAttributes));

        cut.Find("button.remove-result").Click();

        cut.FindAll("tr.result-row").Should().HaveCount(1);
        cut.Markup.Should().Contain("At least one result attribute is required");
    }

    [Fact]
    public void RulePreview_UsesDeterministicFormatter()
    {
        using var ctx = new BunitContext();
        var rule = MockSeedData.NewDraftRule();
        var cut = ctx.RenderComponent<RulePreview>(p => p.Add(x => x.Rule, rule));
        cut.Markup.Should().Contain("Nhân viên");
        cut.Markup.Should().Contain("được cấp");
        cut.Markup.Should().Contain("FPT");
    }
}
