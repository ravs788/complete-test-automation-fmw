using Core.Ui;
using Pages.Common;

namespace Pages.TaskBoard;

public sealed class BoardPage(IUiSession session) : BasePage(session)
{
    public IElement ItemTitles => Session.Find(Locate.TestId("data-testid", "item-title"));

    public Task OpenAsync() => Session.NavigateAsync("/");

    public async Task AddAsync(string title)
    {
        await Session.Find(Locate.Placeholder("New item")).FillAsync(title);
        await Session.Find(Locate.Role(UiRole.Button, "Add")).ClickAsync();
    }

    public Task RemoveAsync(string title) => Session.Find(Locate.TestId("data-testid", "item"))
        .WithChild(Locate.TestId("data-testid", "item-title"), title)
        .Find(Locate.Role(UiRole.Button, "Remove")).ClickAsync();
}
