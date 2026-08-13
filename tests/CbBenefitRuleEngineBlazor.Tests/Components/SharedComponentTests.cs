using Bunit;
using BunitContext = Bunit.TestContext;
using CbBenefitRuleEngineBlazor.Components.Layout;
using CbBenefitRuleEngineBlazor.Components.Shared;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace CbBenefitRuleEngineBlazor.Tests.Components;

public sealed class SharedComponentTests
{
    [Fact]
    public void ConfirmDialog_RaisesTrue_WhenOkClicked()
    {
        using var ctx = new BunitContext();
        var decided = false;

        var cut = ctx.RenderComponent<ConfirmDialog>(parameters => parameters
            .Add(component => component.Title, "Delete")
            .Add(component => component.DecisionMade,
                EventCallback.Factory.Create<bool>(this, value => decided = value)));

        cut.Find("button.confirm").Click();

        decided.Should().BeTrue();
    }

    [Fact]
    public void ConfirmDialog_RaisesFalse_WhenCancelClicked()
    {
        using var ctx = new BunitContext();
        var decided = true;

        var cut = ctx.RenderComponent<ConfirmDialog>(parameters => parameters
            .Add(component => component.DecisionMade,
                EventCallback.Factory.Create<bool>(this, value => decided = value)));

        cut.Find("button.cancel").Click();

        decided.Should().BeFalse();
    }

    [Fact]
    public void LoadingState_RendersLoadingMessage()
    {
        using var ctx = new BunitContext();

        var cut = ctx.RenderComponent<LoadingState>();

        cut.Find(".loading-state").TextContent.Should().Contain("Loading");
    }

    [Fact]
    public void EmptyState_RendersEmptyMessage()
    {
        using var ctx = new BunitContext();

        var cut = ctx.RenderComponent<EmptyState>();

        cut.Find(".empty-state").TextContent.Should().Contain("No data");
    }

    [Fact]
    public void DataTable_RendersHeaderAndRows()
    {
        using var ctx = new BunitContext();
        var items = new[] { "Benefit A", "Benefit B" };

        var cut = ctx.RenderComponent<DataTable<string>>(parameters => parameters
            .Add(component => component.Items, items)
            .Add(component => component.HeaderTemplate,
                (RenderFragment)(builder => builder.AddMarkupContent(0, "<tr><th>Name</th></tr>")))
            .Add(component => component.RowTemplate,
                item => (RenderFragment)(builder =>
                    builder.AddMarkupContent(0, $"<tr><td>{item}</td></tr>"))));

        cut.Find("thead").TextContent.Should().Contain("Name");
        cut.FindAll("tbody tr").Should().HaveCount(2);
        cut.Find("tbody").TextContent.Should().Contain("Benefit A");
    }

    [Fact]
    public void DataTable_RendersLoadingState_InsteadOfRows()
    {
        using var ctx = new BunitContext();

        var cut = ctx.RenderComponent<DataTable<string>>(parameters => parameters
            .Add(component => component.Items, Array.Empty<string>())
            .Add(component => component.IsLoading, true));

        cut.Find(".loading-state").Should().NotBeNull();
        cut.FindAll("tbody tr").Should().BeEmpty();
    }

    [Fact]
    public void DataTable_RendersEmptyState_WhenThereAreNoItems()
    {
        using var ctx = new BunitContext();

        var cut = ctx.RenderComponent<DataTable<string>>(parameters => parameters
            .Add(component => component.Items, Array.Empty<string>()));

        cut.Find(".empty-state").TextContent.Should().Contain("No data");
    }

    [Fact]
    public void Pagination_RaisesNextPage_WhenNextClicked()
    {
        using var ctx = new BunitContext();
        var changedPage = 0;

        var cut = ctx.RenderComponent<Pagination>(parameters => parameters
            .Add(component => component.Page, 1)
            .Add(component => component.PageSize, 10)
            .Add(component => component.TotalItems, 25)
            .Add(component => component.PageChanged,
                EventCallback.Factory.Create<int>(this, value => changedPage = value)));

        cut.Find("button.page-next").Click();

        changedPage.Should().Be(2);
    }

    [Fact]
    public void NavMenu_ContainsRequiredSections()
    {
        using var ctx = new BunitContext();

        var cut = ctx.RenderComponent<NavMenu>();

        cut.Markup.Should().Contain("C&amp;B Configuration");
        cut.Markup.Should().Contain("Employee Benefit");
        cut.Markup.Should().Contain("Benefit Administration");
    }

    [Fact]
    public void BreadcrumbProvider_UpdatesMainLayoutBreadcrumb_AndClearsOnDispose()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddScoped<BreadcrumbState>();

        var layout = ctx.RenderComponent<MainLayout>();
        var page = ctx.RenderComponent<BreadcrumbProvider>(parameters => parameters
            .Add(component => component.BreadcrumbContent,
                (RenderFragment)(builder => builder.AddMarkupContent(
                    0, "<a href=\"/benefit\">C&amp;B Configuration</a><span>›</span><span>Benefit</span>"))));

        layout.WaitForAssertion(() =>
        {
            layout.Find(".breadcrumb").TextContent.Should().Contain("C&B Configuration");
            layout.Find(".breadcrumb").TextContent.Should().Contain("Benefit");
            layout.Find(".breadcrumb").TextContent.Should().NotContain("Workspace");
        });

        page.Instance.Dispose();

        layout.WaitForAssertion(() =>
            layout.Find(".breadcrumb").TextContent.Should().Contain("Workspace"));
    }

    [Fact]
    public void MainLayout_RendersTopbarIconsAsDecorativeElements()
    {
        using var ctx = new BunitContext();
        ctx.Services.AddScoped<BreadcrumbState>();

        var cut = ctx.RenderComponent<MainLayout>();

        cut.FindAll(".topbar-decoration[aria-hidden=\"true\"]").Should().HaveCount(2);
        cut.FindAll("button.topbar-icon").Should().BeEmpty();
    }
}
