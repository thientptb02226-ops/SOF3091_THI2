using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SauceDemo.Exam.De10.Config;

namespace SauceDemo.Exam.De10.Tests;

/// <summary>
/// Lớp cơ sở cho mọi Test Fixture (Câu 3 & Câu 4).
/// - Khởi tạo ChromeDriver theo cấu hình từ appsettings.json (Browser, Headless, WindowSize, TimeoutSeconds).
/// - Ghi log bắt đầu/kết thúc từng test bằng TestContext.Progress.WriteLine.
/// - Tự động chụp ảnh màn hình vào thư mục screenshots/ khi test FAIL.
/// </summary>
public abstract class BaseTest
{
    protected IWebDriver Driver = null!;
    protected TestSettings Settings = null!;

    [SetUp]
    public void BaseSetUp()
    {
        Settings = TestSettings.Load();
        var options = new ChromeOptions();

        if (Settings.Headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={Settings.WindowSize}");
        options.AddArgument("--incognito");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--disable-gpu");

        Driver = new ChromeDriver(options);
        TestContext.Progress.WriteLine(
            $"[START] {TestContext.CurrentContext.Test.Name} | Browser={Settings.Browser} | Headless={Settings.Headless} | Timeout={Settings.TimeoutSeconds}s");
    }

    [TearDown]
    public void BaseTearDown()
    {
        var outcome = TestContext.CurrentContext.Result.Outcome.Status;
        var testName = TestContext.CurrentContext.Test.Name;
        TestContext.Progress.WriteLine($"[END]   {testName} | Status={outcome}");

        if (outcome == TestStatus.Failed && Driver is ITakesScreenshot screenshotDriver)
        {
            CaptureFailureScreenshot(screenshotDriver, testName);
        }

        Driver?.Quit();
        Driver?.Dispose();
    }

    private static void CaptureFailureScreenshot(ITakesScreenshot screenshotDriver, string testName)
    {
        try
        {
            var projectDir = Directory.GetParent(TestContext.CurrentContext.TestDirectory)?.Parent?.Parent?.FullName
                             ?? TestContext.CurrentContext.TestDirectory;
            var screenshotsDir = Path.Combine(projectDir, "screenshots");
            Directory.CreateDirectory(screenshotsDir);

            var safeTestName = string.Concat(testName.Split(Path.GetInvalidFileNameChars()));
            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            var filePath = Path.Combine(screenshotsDir, $"FAIL_{safeTestName}_{timestamp}.png");

            var screenshot = screenshotDriver.GetScreenshot();
            screenshot.SaveAsFile(filePath);

            TestContext.AddTestAttachment(filePath, "Screenshot on test failure");
            TestContext.Progress.WriteLine($"[SCREENSHOT] Saved failure screenshot: {filePath}");
        }
        catch (Exception ex)
        {
            TestContext.Progress.WriteLine($"[SCREENSHOT-ERROR] Could not capture screenshot: {ex.Message}");
        }
    }
}
