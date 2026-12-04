using System.Runtime.CompilerServices;
using Core.Reporting;
using Domain.TestData.SauceDemo;
using Pages.SauceDemo;
using Tests.Fixtures;
using Tests.Workflows.SauceDemo;

namespace Tests.UI.Web.SauceDemo;

[ReportSuite("UI Web", "SauceDemo", "Shopping journeys")]
[ReportTags("ui", "saucedemo", "regression")]
[Trait("Category", "regression")]
public class ShoppingJourneyTests(BrowserFixture fixture) : SauceDemoTestBase(fixture)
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
        await login.OpenAsync();
        await ShoppingJourneys.RejectLockedOutUserAsync(login);
    });

    private Task RunJourneyAsync(Func<InventoryPage, Task> journey, [CallerMemberName] string testName = "") =>
        RunAsync(async () => await journey(await LoginAsync(UserMother.Standard())), testName);
}
