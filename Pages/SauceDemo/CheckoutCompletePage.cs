using Core.Ui;

namespace Pages.SauceDemo;

public sealed class CheckoutCompletePage(IUiSession session) : SauceDemoPage(session)
{
    public IElement Header => TestId("complete-header");

    public async Task<InventoryPage> BackHomeAsync()
    {
        await TestId("back-to-products").ClickAsync();
        return new InventoryPage(Session);
    }
}
