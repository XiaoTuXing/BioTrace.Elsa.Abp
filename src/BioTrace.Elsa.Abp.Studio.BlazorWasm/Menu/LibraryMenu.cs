using Elsa.Studio;
using Elsa.Studio.Contracts;
using Elsa.Studio.Models;

namespace BioTrace.Elsa.Abp.Studio.Menu;

public class LibraryMenu : IMenuProvider
{
    public ValueTask<IEnumerable<MenuItem>> GetMenuItemsAsync(CancellationToken cancellationToken = default)
    {
        var menuItems = new[]
        {
            new MenuItem
            {
                Text = "Library",
                Href = "/library/books",
                Icon = "library_books",
                GroupName = MenuItemGroups.General.Name,
                Order = 30,
                SubMenuItems =
                [
                    new MenuItem { Text = "Books", Href = "/library/books", Icon = "menu_book", Order = 10 },
                    new MenuItem { Text = "Authors", Href = "/library/authors", Icon = "edit_note", Order = 20 },
                    new MenuItem { Text = "Categories", Href = "/library/categories", Icon = "category", Order = 30 },
                    new MenuItem { Text = "Readers", Href = "/library/readers", Icon = "groups", Order = 40 },
                    new MenuItem { Text = "Borrow requests", Href = "/library/borrow-requests", Icon = "assignment_turned_in", Order = 50 }
                ]
            }
        };

        return new ValueTask<IEnumerable<MenuItem>>(menuItems);
    }
}
