using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho trang danh sách sản phẩm (Inventory) của SauceDemo.
/// Toàn bộ locator đặt private và sử dụng thuộc tính data-test ổn định.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _sortDropdown = By.CssSelector("[data-test='product-sort-container']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _addBackpackButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-backpack']");
    private readonly By _addBikeLightButton = By.CssSelector("[data-test='add-to-cart-sauce-labs-bike-light']");
    private readonly By _inventoryItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _inventoryItemPrices = By.CssSelector("[data-test='inventory-item-price']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void WaitForPageLoaded()
    {
        WaitUrlContains("inventory.html");
        WaitVisible(_pageTitle);
    }

    public string GetTitle() => GetText(_pageTitle);

    public void SortBy(string sortValue)
    {
        SelectByValue(_sortDropdown, sortValue);
        WaitVisible(_inventoryItemNames);
    }

    public void AddBackpackToCart() => Click(_addBackpackButton);

    public void AddBikeLightToCart() => Click(_addBikeLightButton);

    public string GetCartBadgeCount() => GetText(_cartBadge);

    public void GoToCart() => Click(_cartLink);

    public string GetFirstItemName() => FindElements(_inventoryItemNames).First().Text;

    public string GetFirstItemPrice() => FindElements(_inventoryItemPrices).First().Text;
}
