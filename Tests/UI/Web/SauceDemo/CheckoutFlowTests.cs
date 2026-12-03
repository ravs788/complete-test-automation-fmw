using Core.Reporting;
using Core.Ui;
using Domain.Models.SauceDemo;
using Domain.TestData.SauceDemo;
using Tests.Fixtures;
using Tests.Workflows.SauceDemo;

namespace Tests.UI.Web.SauceDemo;

[ReportSuite("UI Web", "SauceDemo", "Checkout")]
[ReportTags("ui", "saucedemo", "checkout", "regression")]
[Trait("Category", "regression")]
public class CheckoutFlowTests(BrowserFixture fixture) : SauceDemoTestBase(fixture)
{
    [Fact]
    public Task Checkout_Should_CompleteOrder() => RunAsync(async () =>
    {
        // Arrange
        Product[] products = [ProductMother.Backpack(), ProductMother.BikeLight()];
        var checkoutInfo = CheckoutInfoMother.Standard();
        var checkout = new CheckoutFacade();

        var inventory = await LoginAsync(UserMother.Standard());

        // Assert: confirm the arranged session is on the inventory page.
        await Report.Step("Assert inventory page loaded after login", async () =>
            await Ui.Expect(inventory.Title).ToHaveTextAsync("Products"));

        // Act
        var cart = await checkout.PrepareCartAsync(inventory, products);

        // Assert
        await Report.Step("Assert cart contains the selected products", async () =>
        {
            await Ui.Expect(cart.Title).ToHaveTextAsync("Your Cart");
            await Ui.Expect(cart.ItemNames).ToHaveTextAsync(products.Select(p => p.Name).ToArray());
        });

        // Act: begin checkout.
        var information = await checkout.BeginCheckoutAsync(cart);

        // Assert: the checkout information page is displayed.
        await Report.Step("Assert checkout information page loaded", async () =>
            await Ui.Expect(information.Title).ToHaveTextAsync("Checkout: Your Information"));

        // Act: submit the customer information.
        var overview = await checkout.SubmitCustomerAsync(information, checkoutInfo);

        // Assert: the checkout overview is displayed.
        await Ui.Expect(overview.Title).ToHaveTextAsync("Checkout: Overview");

        // Act: finish the order.
        var complete = await checkout.CompleteOrderAsync(overview);

        // Assert: the order confirmation is displayed.
        await Report.Step("Assert order completion message displayed", async () =>
            await Ui.Expect(complete.Header).ToContainTextAsync("thank you for your order", ignoreCase: true));
    });
}
