using System.Diagnostics;
using NUnit.Framework;
using SauceDemo.Exam.De10.Pages;

namespace SauceDemo.Exam.De10.Tests;

/// <summary>
/// Đã thẩm định và sửa lỗi từ bản nháp AI (Câu 5 - AI_Audit_Report.md):
/// 1. Sửa tài khoản bịa "slow_user" -> "performance_glitch_user".
/// 2. Xóa Thread.Sleep(10000) và ImplicitWait cục bộ -> dùng WebDriverWait qua POM.
/// 3. Không gọi trực tiếp By.* trong file Test; kế thừa BaseTest và chạy song song theo Fixture.
/// </summary>
[TestFixture]
[Parallelizable(ParallelScope.Fixtures)]
public class AI_Generated_PerformanceDraft : BaseTest
{
    [Test]
    public void HandleSlowLogin_FixedFromAIDraft_ShouldLoadInventoryWithExplicitWait()
    {
        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        var inventoryPage = new InventoryPage(Driver, Settings.TimeoutSeconds);

        var sw = Stopwatch.StartNew();
        loginPage.Open(Settings.BaseUrl);
        loginPage.Login("performance_glitch_user", "secret_sauce");
        inventoryPage.WaitForPageLoaded();
        sw.Stop();

        TestContext.Progress.WriteLine(
            $"[AI-FIXED] performance_glitch_user login elapsed={sw.Elapsed.TotalSeconds:F2}s");

        Assert.That(Driver.Url, Does.Contain("inventory.html"));
        Assert.That(inventoryPage.GetTitle(), Is.EqualTo("Products"));
    }
}
