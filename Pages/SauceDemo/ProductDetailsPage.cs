using Core.Ui;

namespace Pages.SauceDemo;

public sealed class ProductDetailsPage(IUiSession session) : SauceDemoPage(session)
{
    public IElement BackToProductsButton => TestId("back-to-products");
    public IElement Name => TestId("inventory-item-name");
    public IElement Price => TestId("inventory-item-price");

    public Task AddToCartAsync() => TestId("add-to-cart").ClickAsync();

    public Task RemoveFromCartAsync() => TestId("remove").ClickAsync();

    public async Task<InventoryPage> BackToProductsAsync()
    {
        await BackToProductsButton.ClickAsync();
        return new InventoryPage(Session);
    }
}
