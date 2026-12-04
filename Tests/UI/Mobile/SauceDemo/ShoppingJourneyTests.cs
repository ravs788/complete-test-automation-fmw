using System.Runtime.CompilerServices;
using Core.Reporting;
using Core.Ui;
using Domain.TestData.SauceDemo;
using Pages.SauceDemo;
using Tests.UI.Mobile.Infrastructure;
using Tests.Workflows.SauceDemo;

namespace Tests.UI.Mobile.SauceDemo;

[ReportSuite("UI Mobile", "SauceDemo", "Shopping journeys")]
[ReportTags("ui", "mobile", "saucedemo", "regression")]
[Trait("Category", "regression")]
public class ShoppingJourneyTests : MobileTestBase
{
    [Fact]
    public Task Checkout_Should_CompleteWithEditedCartAndCorrectTotals() =>
        RunJourneyAsync(ShoppingJourneys.CompleteEditedCartAsync);

    [Fact]
    public Task Checkout_Should_CompleteAfterOverviewCancellation() =>
        RunJourneyAsync(ShoppingJourneys.RestartAfterOverviewCancellationAsync);

    [Fact]
    public Task Cart_Should_KeepSelectionsWhenShoppingContinues() =>
        RunJourneyAsync(ShoppingJourneys.ContinueShoppingAsync);

    [Fact]
    public Task CheckoutInformation_Should_ReturnToCartWhenCancelled() =>
        RunJourneyAsync(ShoppingJourneys.CancelCheckoutInformationAsync);

    [Theory]
    [MemberData(nameof(ShoppingJourneys.RequiredFields), MemberType = typeof(ShoppingJourneys))]
    public Task Checkout_Should_RecoverFromMissingField(string missingField, string expectedError) =>
        RunJourneyAsync(inventory => ShoppingJourneys.RecoverFromMissingFieldAsync(inventory, missingField, expectedError));

    [Theory]
    [MemberData(nameof(ShoppingJourneys.Products), MemberType = typeof(ShoppingJourneys))]
    public Task ProductDetails_Should_RemoveSelectedProductFromCart(string productName) =>
        RunJourneyAsync(inventory => ShoppingJourneys.RemoveFromProductDetailsAsync(inventory, productName));

    [Fact]
    public Task Login_Should_RejectLockedOutUser() => RunAsync(async () =>
    {
        var login = new LoginPage(Session);
        await ShoppingJourneys.RejectLockedOutUserAsync(login);
    });

    private Task RunJourneyAsync(Func<InventoryPage, Task> journey, [CallerMemberName] string testName = "") =>
        RunAsync(async () => await journey(await LoginAsStandardUserAsync()), testName);

    private async Task<InventoryPage> LoginAsStandardUserAsync()
    {
        var user = UserMother.Standard();
        var inventory = await new LoginPage(Session).LoginAsync(user.Username, user.Password);

        // Appium can preserve the browser profile for the next session.
        var cart = await inventory.OpenCartAsync();
        await Ui.Expect(cart.Title).ToHaveTextAsync("Your Cart");
        await cart.RemoveAllAsync();
        await Ui.Expect(cart.ItemNames).ToHaveCountAsync(0);
        return await cart.ContinueShoppingAsync();
    }
}
