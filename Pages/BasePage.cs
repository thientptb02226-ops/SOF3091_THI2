using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Lớp cơ sở cho Page Object Model (Câu 1).
/// Cung cấp các hàm thao tác và chờ tường minh (WebDriverWait) dùng chung,
/// loại bỏ hoàn toàn Thread.Sleep trong toàn bộ dự án.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
    {
        Driver = driver;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    protected IWebElement WaitVisible(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return el.Displayed ? el : null!;
        });
    }

    protected IWebElement WaitClickable(By locator)
    {
        return Wait.Until(d =>
        {
            var el = d.FindElement(locator);
            return (el.Displayed && el.Enabled) ? el : null!;
        });
    }

    protected bool WaitUrlContains(string urlFragment)
    {
        return Wait.Until(d => d.Url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase));
    }

    protected void Click(By locator) => WaitClickable(locator).Click();

    protected void Type(By locator, string text)
    {
        var el = WaitVisible(locator);
        el.Clear();
        el.SendKeys(text);
    }

    protected string GetText(By locator) => WaitVisible(locator).Text;

    protected void SelectByValue(By locator, string value)
    {
        var el = WaitVisible(locator);
        var select = new SelectElement(el);
        select.SelectByValue(value);
    }

    protected IReadOnlyCollection<IWebElement> FindElements(By locator)
    {
        WaitVisible(locator);
        return Driver.FindElements(locator);
    }
}
