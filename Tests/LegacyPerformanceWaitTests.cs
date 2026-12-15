using System.Diagnostics;
using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

/// <summary>
/// Đã tái cấu trúc từ LegacyPerformanceWaitTests (Câu 2):
/// - Xóa bỏ hoàn toàn Thread.Sleep, thay bằng WebDriverWait trong POM.
/// - Kế thừa BaseTest để đọc cấu hình từ appsettings.json (TimeoutSeconds, Headless, BaseUrl).
/// - Bật chạy song song theo Fixture ([Parallelizable(ParallelScope.Fixtures)]).
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class LegacyPerformanceWaitTests : BaseTest
{
    [Test]
    public void LoginPerformanceGlitchUser_WithExplicitWait_ShouldDisplayProducts()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        var sw = Stopwatch.StartNew();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("performance_glitch_user", "secret_sauce");
        inventoryPage.WaitForPageLoaded();
        sw.Stop();

        var title = inventoryPage.GetTitle();
        TestContext.Progress.WriteLine(
            $"[PERF] Login performance_glitch_user | Elapsed={sw.Elapsed.TotalSeconds:F2}s | Title={title}");

        Assert.That(title, Is.EqualTo("Products"));
        Assert.That(sw.Elapsed.TotalSeconds, Is.LessThanOrEqualTo(Settings.TimeoutSeconds + 5));
    }

    [Test]
    public void CheckoutFlow_CompareStandardUserAndPerformanceGlitchUser_ShouldLogResponseTimes()
    {
        var standardElapsed = RunCheckoutFlow("standard_user", "secret_sauce");
        var glitchElapsed = RunCheckoutFlow("performance_glitch_user", "secret_sauce");

        var diffSeconds = glitchElapsed - standardElapsed;
        TestContext.Progress.WriteLine(
            $"[COMPARE] standard_user={standardElapsed:F2}s | performance_glitch_user={glitchElapsed:F2}s | Diff={diffSeconds:F2}s");

        Assert.That(standardElapsed, Is.GreaterThan(0));
        Assert.That(glitchElapsed, Is.GreaterThan(0));
        Assert.That(glitchElapsed, Is.GreaterThan(standardElapsed),
            "Kỳ vọng performance_glitch_user có thời gian phản hồi chậm hơn standard_user.");
    }

    private double RunCheckoutFlow(string username, string password)
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);
        var cartPage = new CartPage(Driver, Settings.TimeoutSeconds);
        var checkoutPage = new CheckoutPage(Driver, Settings.TimeoutSeconds);

        var sw = Stopwatch.StartNew();

        Driver.Manage().Cookies.DeleteAllCookies();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login(username, password);
        inventoryPage.WaitForPageLoaded();

        inventoryPage.AddBackpackToCart();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));

        inventoryPage.GoToCart();
        cartPage.WaitForPageLoaded();
        Assert.That(cartPage.GetItemCount(), Is.EqualTo(1));

        cartPage.ProceedToCheckout();
        checkoutPage.FillInformation("Nguyen", "Van A", "70000");
        checkoutPage.FinishCheckout();

        var completeHeader = checkoutPage.GetCompleteHeader();
        sw.Stop();

        Assert.That(completeHeader, Is.EqualTo("Thank you for your order!"));
        TestContext.Progress.WriteLine(
            $"[CHECKOUT] User={username} | Elapsed={sw.Elapsed.TotalSeconds:F2}s | Result={completeHeader}");

        return sw.Elapsed.TotalSeconds;
    }
}
