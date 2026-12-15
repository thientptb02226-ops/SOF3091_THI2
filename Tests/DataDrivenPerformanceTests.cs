using System.Diagnostics;
using System.Text.Json;
using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

public record PerformanceScenario(
    string CaseName,
    string Username,
    string Password,
    string Action,
    string SortOption,
    int MaxAllowedSeconds)
{
    public override string ToString() => $"{CaseName} ({Username} - {Action})";
}

/// <summary>
/// Bộ test Data-Driven nạp từ TestData/performance_users.json qua [TestCaseSource] (Câu 3 & Câu 4).
/// Chạy song song theo Fixture với LegacyPerformanceWaitTests.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class DataDrivenPerformanceTests : BaseTest
{
    public static IEnumerable<PerformanceScenario> LoadScenarios()
    {
        var jsonPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "TestData", "performance_users.json");
        var json = File.ReadAllText(jsonPath);
        var scenarios = JsonSerializer.Deserialize<List<PerformanceScenario>>(json)
                        ?? throw new InvalidOperationException("Không thể đọc dữ liệu từ performance_users.json");

        return scenarios;
    }

    [TestCaseSource(nameof(LoadScenarios))]
    public void ExecutePerformanceScenario_ShouldPassWithinThreshold(PerformanceScenario scenario)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutPage(Driver, Settings.TimeoutSeconds);

        var sw = Stopwatch.StartNew();

        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(scenario.Username, scenario.Password);
        inventoryPage.WaitForPageLoaded();

        Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));

        switch (scenario.Action)
        {
            case "Login":
                break;

            case "Sort":
                inventoryPage.SortBy(scenario.SortOption);
                var firstPrice = inventoryPage.GetFirstItemPrice();
                Assert.That(firstPrice, Does.StartWith("$"));
                TestContext.Progress.WriteLine($"[DATA] {scenario.CaseName} | Sort={scenario.SortOption} | FirstPrice={firstPrice}");
                break;

            case "AddToCart":
                inventoryPage.AddBackpackToCart();
                Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));
                break;

            case "Checkout":
                inventoryPage.AddBackpackToCart();
                Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));
                inventoryPage.GoToCart();
                cartPage.WaitForPageLoaded();
                Assert.That(cartPage.GetItemCount(), Is.EqualTo(1));
                cartPage.ProceedToCheckout();
                checkoutPage.FillInformation("Test", "User", "70000");
                checkoutPage.FinishCheckout();
                Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));
                break;

            default:
                Assert.Fail($"Hành động không được hỗ trợ: {scenario.Action}");
                break;
        }

        sw.Stop();
        var elapsedSeconds = sw.Elapsed.TotalSeconds;
        TestContext.Progress.WriteLine(
            $"[PERF] {scenario.CaseName} | User={scenario.Username} | Action={scenario.Action} | Elapsed={elapsedSeconds:F2}s (Limit={scenario.MaxAllowedSeconds}s)");

        Assert.That(elapsedSeconds, Is.LessThanOrEqualTo(scenario.MaxAllowedSeconds),
            $"Kịch bản {scenario.CaseName} vượt quá ngưỡng {scenario.MaxAllowedSeconds}s (thực tế: {elapsedSeconds:F2}s).");
    }
}
