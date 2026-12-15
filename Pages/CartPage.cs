using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang Giỏ hàng (Cart).
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _checkoutButton = By.CssSelector("[data-test='checkout']");
    private readonly By _cartItems = By.CssSelector("[data-test='inventory-item']");

    public CartPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void WaitForPageLoaded()
    {
        WaitUrlContains("cart.html");
        WaitVisible(_pageTitle);
    }

    public int GetItemCount() => FindElements(_cartItems).Count;

    public void ProceedToCheckout() => Click(_checkoutButton);
}
