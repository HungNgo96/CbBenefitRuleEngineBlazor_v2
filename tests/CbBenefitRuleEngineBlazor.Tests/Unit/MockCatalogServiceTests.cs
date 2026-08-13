using CbBenefitRuleEngineBlazor.Application.Contracts;
using CbBenefitRuleEngineBlazor.Domain.Entities;
using CbBenefitRuleEngineBlazor.Domain.Enums;
using CbBenefitRuleEngineBlazor.Infrastructure.Mock;

namespace CbBenefitRuleEngineBlazor.Tests.Unit;

public sealed class MockCatalogServiceTests
{
    [Fact]
    public async Task SaveBenefitAsync_AddsBenefit_AndSearchReturnsIt()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var benefit = MockSeedData.NewCashBenefit("B-TEST", "Test Benefit");

        await sut.SaveBenefitAsync(benefit, CancellationToken.None);
        var result = await sut.SearchBenefitsAsync(new PageQuery(1, 25, "Test"), CancellationToken.None);

        result.Items.Should().ContainSingle(x => x.Code == "B-TEST");
    }

    [Fact]
    public async Task SaveBenefitAsync_WithExistingId_ReplacesBenefit()
    {
        var store = new InMemoryAppStore();
        var sut = new MockCatalogService(store);
        var original = (await sut.SearchBenefitsAsync(new PageQuery(1, 25, "Tháng 13"), CancellationToken.None))
            .Items.Single();
        var updated = new BenefitCatalog
        {
            Id = original.Id,
            Code = original.Code,
            Name = "Updated benefit",
            BenefitType = original.BenefitType,
            Status = original.Status
        };

        var saved = await sut.SaveBenefitAsync(updated, CancellationToken.None);
        var loaded = await sut.GetBenefitAsync(original.Id, CancellationToken.None);

        saved.Name.Should().Be("Updated benefit");
        loaded.Should().NotBeNull();
        loaded!.Name.Should().Be("Updated benefit");
        (await sut.SearchBenefitsAsync(new PageQuery(1, 25, "Updated benefit"), CancellationToken.None))
            .Items.Should().ContainSingle();
    }

    [Fact]
    public async Task DeleteBenefitAsync_RemovesBenefit()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        var benefit = await sut.SaveBenefitAsync(
            MockSeedData.NewCashBenefit("B-DELETE", "Delete me"), CancellationToken.None);

        await sut.DeleteBenefitAsync(benefit.Id, CancellationToken.None);

        (await sut.GetBenefitAsync(benefit.Id, CancellationToken.None)).Should().BeNull();
    }

    [Fact]
    public async Task SeedData_ContainsRequiredCatalogAndEmployeeCounts()
    {
        var store = new InMemoryAppStore();
        var catalog = new MockCatalogService(store);
        var employee = new MockEmployeeService(store);

        (await catalog.SearchBenefitsAsync(new PageQuery(1, 25), CancellationToken.None)).TotalCount.Should().Be(5);
        (await catalog.SearchCompensationsAsync(new PageQuery(1, 25), CancellationToken.None)).TotalCount.Should().Be(3);
        (await catalog.SearchParametersAsync(new PageQuery(1, 25), CancellationToken.None)).TotalCount.Should().Be(6);
        (await catalog.SearchElementMappingsAsync(new PageQuery(1, 25), CancellationToken.None)).TotalCount.Should().Be(8);
        (await employee.SearchEmployeesAsync(new EmployeeSearchQuery(1, 25), CancellationToken.None)).TotalCount.Should().Be(5);
    }

    [Fact]
    public async Task SearchBenefitsAsync_PaginatesAndMatchesCaseInsensitively()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());

        var result = await sut.SearchBenefitsAsync(new PageQuery(1, 1, "voucher"), CancellationToken.None);

        result.Items.Should().ContainSingle();
        result.Items[0].Name.Should().Contain("Voucher");
        result.TotalPages.Should().Be(1);
    }

    [Fact]
    public async Task Services_HonorCancellation()
    {
        var sut = new MockCatalogService(new InMemoryAppStore());
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        var action = () => sut.SearchBenefitsAsync(new PageQuery(), cancellation.Token);

        await action.Should().ThrowAsync<OperationCanceledException>();
    }

    [Fact]
    public async Task EmployeeSearch_MatchesEmployeeCodeAndName()
    {
        var sut = new MockEmployeeService(new InMemoryAppStore());

        var byCode = await sut.SearchEmployeesAsync(new EmployeeSearchQuery(1, 25, "FE-2204"), CancellationToken.None);
        var byName = await sut.SearchEmployeesAsync(new EmployeeSearchQuery(1, 25, "Hương"), CancellationToken.None);

        byCode.Items.Should().ContainSingle(x => x.EmployeeCode == "FE-2204");
        byName.Items.Should().ContainSingle(x => x.FullName.Contains("Hương", StringComparison.Ordinal));
    }

    [Fact]
    public async Task EmployeeSearch_AppliesEmployeeCodeAndFullNameAsIndependentFilters()
    {
        var sut = new MockEmployeeService(new InMemoryAppStore());
        var query = new EmployeeSearchQuery
        {
            Page = 1,
            PageSize = 25,
            EmployeeCode = "FE-2204",
            FullName = "Nguyễn Thị Hương"
        };

        var result = await sut.SearchEmployeesAsync(query, CancellationToken.None);

        result.Items.Should().ContainSingle(x => x.EmployeeCode == "FE-2204");
    }
}
