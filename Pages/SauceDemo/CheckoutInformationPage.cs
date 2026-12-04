using Core.Ui;

namespace Pages.SauceDemo;

public sealed class CheckoutInformationPage(IUiSession session) : SauceDemoPage(session)
{
    public IElement ErrorMessage => TestId("error");

    public async Task<CheckoutOverviewPage> FillAndContinueAsync(string firstName, string lastName, string postalCode)
    {
        await SubmitAsync(firstName, lastName, postalCode);
        return new CheckoutOverviewPage(Session);
    }

    public Task SubmitExpectingErrorAsync(string firstName, string lastName, string postalCode) =>
        SubmitAsync(firstName, lastName, postalCode);

    public async Task<CartPage> CancelAsync()
    {
        await TestId("cancel").ClickAsync();
        return new CartPage(Session);
    }

    private async Task SubmitAsync(string firstName, string lastName, string postalCode)
    {
        await TestId("firstName").FillAsync(firstName);
        await TestId("lastName").FillAsync(lastName);
        await TestId("postalCode").FillAsync(postalCode);
        await TestId("continue").ClickAsync();
    }
}
