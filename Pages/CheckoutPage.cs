using OpenQA.Selenium;

namespace SauceDemo.Exam.De10.Pages;

/// <summary>
/// Page Object cho luồng Thanh toán (Checkout Step 1, Step 2 & Complete).
/// </summary>
public class CheckoutPage : BasePage
{
    private readonly By _firstNameInput = By.CssSelector("[data-test='firstName']");
    private readonly By _lastNameInput = By.CssSelector("[data-test='lastName']");
    private readonly By _postalCodeInput = By.CssSelector("[data-test='postalCode']");
    private readonly By _continueButton = By.CssSelector("[data-test='continue']");
    private readonly By _finishButton = By.CssSelector("[data-test='finish']");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 10) : base(driver, timeoutSeconds) { }

    public void FillInformation(string firstName, string lastName, string postalCode)
    {
        WaitUrlContains("checkout-step-one.html");
        Type(_firstNameInput, firstName);
        Type(_lastNameInput, lastName);
        Type(_postalCodeInput, postalCode);
        Click(_continueButton);
    }

    public void FinishCheckout()
    {
        WaitUrlContains("checkout-step-two.html");
        Click(_finishButton);
    }

    public string GetCompleteHeader()
    {
        WaitUrlContains("checkout-complete.html");
        return GetText(_completeHeader);
    }
}
