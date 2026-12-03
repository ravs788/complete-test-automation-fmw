namespace TestTargets.TaskBoard;

internal static class BoardHtml
{
    public const string Content = """
        <!doctype html>
        <html lang="en"><head><meta charset="utf-8"><title>Local task board</title></head>
        <body>
          <h1>Local task board</h1>
          <form><label>Title <input placeholder="New item" maxlength="200" required></label>
            <button type="submit">Add</button></form>
          <p role="status"></p><ul data-testid="items"></ul>
          <script>
            const form = document.querySelector('form');
            const input = document.querySelector('input');
            const status = document.querySelector('[role=status]');
            async function request(path, options) {
              const response = await fetch(path, options);
              if (!response.ok) throw new Error('Request failed: ' + response.status);
              return response.status === 204 ? null : await response.json();
            }
            async function render() {
              const items = await request('/api/items');
              const rows = items.map(item => {
                const row = document.createElement('li'); row.dataset.testid = 'item';
                const title = document.createElement('span'); title.dataset.testid = 'item-title';
                title.textContent = item.title;
                const remove = document.createElement('button'); remove.textContent = 'Remove';
                remove.addEventListener('click', async () => {
                  try { await request('/api/items/' + item.id, {method: 'DELETE'}); await render(); }
                  catch (error) { status.textContent = error.message; }
                });
                row.append(title, remove); return row;
              });
              document.querySelector('ul').replaceChildren(...rows);
            }
            form.addEventListener('submit', async event => {
              event.preventDefault();
              const submit = form.querySelector('button'); submit.disabled = true;
              try {
                await request('/api/items', {method: 'POST', headers: {'Content-Type': 'application/json'},
                  body: JSON.stringify({title: input.value})});
                input.value = ''; await render(); status.textContent = 'Added';
              } catch (error) { status.textContent = error.message; }
              finally { submit.disabled = false; }
            });
            render().catch(error => { status.textContent = error.message; });
          </script>
        </body></html>
        """;
}
