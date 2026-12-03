using Domain.Models.SauceDemo;
using Pages.SauceDemo;

namespace Tests.Workflows.SauceDemo;

/// <summary>Business operations for checkout; the caller retains each page for explicit checkpoint assertions.</summary>
public sealed class CheckoutFacade
{
    public async Task<CartPage> PrepareCartAsync(InventoryPage inventory, IEnumerable<Product> products)
    {
        foreach (var product in products)
        {
            await inventory.AddToCartAsync(product.Name);
        }
        return await inventory.OpenCartAsync();
    }

    public Task<CheckoutInformationPage> BeginCheckoutAsync(CartPage cart) => cart.CheckoutAsync();

    public Task<CheckoutOverviewPage> SubmitCustomerAsync(CheckoutInformationPage information, CheckoutInfo customer) =>
        information.FillAndContinueAsync(customer.FirstName, customer.LastName, customer.PostalCode);

    public Task<CheckoutCompletePage> CompleteOrderAsync(CheckoutOverviewPage overview) => overview.FinishAsync();
}
