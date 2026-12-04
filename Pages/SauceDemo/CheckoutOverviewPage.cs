using Core.Ui;

namespace Pages.SauceDemo;

public sealed class CheckoutOverviewPage(IUiSession session) : SauceDemoPage(session)
{
    public IElement ItemNames => TestId("inventory-item-name");
    public IElement Subtotal => TestId("subtotal-label");
    public IElement Tax => TestId("tax-label");
    public IElement Total => TestId("total-label");

    public async Task<InventoryPage> CancelAsync()
    {
        await TestId("cancel").ClickAsync();
        return new InventoryPage(Session);
    }

    public async Task<CheckoutCompletePage> FinishAsync()
    {
        await TestId("finish").ClickAsync();
        return new CheckoutCompletePage(Session);
    }
}
