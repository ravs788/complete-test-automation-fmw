using Core.Reporting;
using Core.Ui;
using Domain.TestData.SauceDemo;
using Pages.SauceDemo;

namespace Tests.Workflows.SauceDemo;

/// <summary>Shopping journeys exercised by both the desktop and mobile browser suites.</summary>
internal static class ShoppingJourneys
{
    private static readonly CheckoutFacade Checkout = new();

    public static TheoryData<string, string> RequiredFields => new()
    {
        { "firstName", "Error: First Name is required" },
        { "lastName", "Error: Last Name is required" },
        { "postalCode", "Error: Postal Code is required" },
    };

    public static TheoryData<string> Products => new()
    {
        ProductMother.Backpack().Name,
        ProductMother.BikeLight().Name,
    };

    public static async Task CompleteEditedCartAsync(InventoryPage inventory)
    {
        var backpack = ProductMother.Backpack();
        var light = ProductMother.BikeLight();
        var details = await OpenProductDetailsAsync(inventory, backpack.Name);

        await Report.Step("Verify the product details and add the backpack", async () =>
        {
            await Ui.Expect(details.Name).ToHaveTextAsync(backpack.Name);
            await Ui.Expect(details.Price).ToHaveTextAsync("$29.99");
            await details.AddToCartAsync();
        });

        inventory = await details.BackToProductsAsync();
        var cart = await Checkout.PrepareCartAsync(inventory, [light]);

        await Report.Step("Remove the backpack and verify the remaining cart", async () =>
        {
            await Ui.Expect(cart.ItemNames).ToHaveTextAsync([backpack.Name, light.Name]);
            await cart.RemoveAsync(backpack.Name);
            await Ui.Expect(cart.ItemNames).ToHaveTextAsync([light.Name]);
        });

        var overview = await EnterCheckoutAsync(cart);
        await Report.Step("Verify the order items, subtotal, tax and total", async () =>
        {
            await Ui.Expect(overview.ItemNames).ToHaveTextAsync([light.Name]);
            await Ui.Expect(overview.Subtotal).ToHaveTextAsync("Item total: $9.99");
            await Ui.Expect(overview.Tax).ToHaveTextAsync("Tax: $0.80");
            await Ui.Expect(overview.Total).ToHaveTextAsync("Total: $10.79");
        });

        var complete = await FinishAsync(overview);
        inventory = await complete.BackHomeAsync();
        await Ui.Expect(inventory.Title).ToHaveTextAsync("Products");
        cart = await inventory.OpenCartAsync();
        await Ui.Expect(cart.ItemNames).ToHaveCountAsync(0);
    }

    public static async Task RestartAfterOverviewCancellationAsync(InventoryPage inventory)
    {
        var product = ProductMother.Backpack();
        var cart = await Checkout.PrepareCartAsync(inventory, [product]);
        var overview = await EnterCheckoutAsync(cart);

        await Report.Step("Verify the order before cancelling", () =>
            Ui.Expect(overview.ItemNames).ToHaveTextAsync([product.Name]));
        inventory = await overview.CancelAsync();
        await Ui.Expect(inventory.Title).ToHaveTextAsync("Products");

        cart = await inventory.OpenCartAsync();
        await Report.Step("Verify cancellation preserved the cart", () =>
            Ui.Expect(cart.ItemNames).ToHaveTextAsync([product.Name]));

        overview = await EnterCheckoutAsync(cart);
        await Ui.Expect(overview.ItemNames).ToHaveTextAsync([product.Name]);
        await FinishAsync(overview);
    }

    public static async Task ContinueShoppingAsync(InventoryPage inventory)
    {
        var backpack = ProductMother.Backpack();
        var light = ProductMother.BikeLight();
        var cart = await Checkout.PrepareCartAsync(inventory, [backpack]);
        await Ui.Expect(cart.ItemNames).ToHaveTextAsync([backpack.Name]);

        inventory = await cart.ContinueShoppingAsync();
        await Ui.Expect(inventory.Title).ToHaveTextAsync("Products");
        cart = await Checkout.PrepareCartAsync(inventory, [light]);

        await Report.Step("Verify the cart contains both selections", () =>
            Ui.Expect(cart.ItemNames).ToHaveTextAsync([backpack.Name, light.Name]));
    }

    public static async Task CancelCheckoutInformationAsync(InventoryPage inventory)
    {
        var product = ProductMother.BikeLight();
        var cart = await Checkout.PrepareCartAsync(inventory, [product]);

        var information = await Checkout.BeginCheckoutAsync(cart);
        await Ui.Expect(information.Title).ToHaveTextAsync("Checkout: Your Information");
        cart = await information.CancelAsync();

        await Report.Step("Verify checkout cancellation returns to the original cart", async () =>
        {
            await Ui.Expect(cart.Title).ToHaveTextAsync("Your Cart");
            await Ui.Expect(cart.ItemNames).ToHaveTextAsync([product.Name]);
        });
    }

    public static async Task RecoverFromMissingFieldAsync(InventoryPage inventory, string missingField, string expectedError)
    {
        var product = ProductMother.BikeLight();
        var customer = CheckoutInfoMother.Standard();
        var cart = await Checkout.PrepareCartAsync(inventory, [product]);
        var information = await Checkout.BeginCheckoutAsync(cart);

        await information.SubmitExpectingErrorAsync(
            missingField == "firstName" ? "" : customer.FirstName,
            missingField == "lastName" ? "" : customer.LastName,
            missingField == "postalCode" ? "" : customer.PostalCode);

        await Report.Step("Verify checkout identifies the missing field", async () =>
        {
            await Ui.Expect(information.Title).ToHaveTextAsync("Checkout: Your Information");
            await Ui.Expect(information.ErrorMessage).ToHaveTextAsync(expectedError);
        });

        var overview = await Checkout.SubmitCustomerAsync(information, customer);
        await Ui.Expect(overview.Title).ToHaveTextAsync("Checkout: Overview");
        await Ui.Expect(overview.ItemNames).ToHaveTextAsync([product.Name]);
        await FinishAsync(overview);
    }

    public static async Task RemoveFromProductDetailsAsync(InventoryPage inventory, string productName)
    {
        var details = await OpenProductDetailsAsync(inventory, productName);
        await Ui.Expect(details.Name).ToHaveTextAsync(productName);
        await details.AddToCartAsync();

        inventory = await details.BackToProductsAsync();
        var cart = await inventory.OpenCartAsync();
        await Ui.Expect(cart.ItemNames).ToHaveTextAsync([productName]);

        inventory = await cart.ContinueShoppingAsync();
        details = await OpenProductDetailsAsync(inventory, productName);
        await details.RemoveFromCartAsync();
        inventory = await details.BackToProductsAsync();
        cart = await inventory.OpenCartAsync();
        await Ui.Expect(cart.ItemNames).ToHaveCountAsync(0);
    }

    public static async Task RejectLockedOutUserAsync(LoginPage login)
    {
        var user = UserMother.LockedOut();
        await login.LoginExpectingErrorAsync(user.Username, user.Password);
        await Report.Step("Verify the locked-out user stays on the login page", async () =>
        {
            await Ui.Expect(login.Username).ToBeVisibleAsync();
            await Ui.Expect(login.ErrorMessage).ToContainTextAsync("this user has been locked out");
        });
    }

    private static async Task<ProductDetailsPage> OpenProductDetailsAsync(InventoryPage inventory, string productName)
    {
        var details = await inventory.OpenProductAsync(productName);
        // Wait for the details screen before querying test IDs that are also on the inventory list.
        await Ui.Expect(details.BackToProductsButton).ToBeVisibleAsync();
        return details;
    }

    private static async Task<CheckoutOverviewPage> EnterCheckoutAsync(CartPage cart)
    {
        var information = await Checkout.BeginCheckoutAsync(cart);
        var overview = await Checkout.SubmitCustomerAsync(information, CheckoutInfoMother.Standard());
        await Ui.Expect(overview.Title).ToHaveTextAsync("Checkout: Overview");
        return overview;
    }

    private static async Task<CheckoutCompletePage> FinishAsync(CheckoutOverviewPage overview)
    {
        var complete = await Checkout.CompleteOrderAsync(overview);
        await Report.Step("Verify the order confirmation", () =>
            Ui.Expect(complete.Header).ToHaveTextAsync("Thank you for your order!"));
        return complete;
    }
}
