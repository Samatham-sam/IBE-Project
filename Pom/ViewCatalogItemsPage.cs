using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using SpecFlowProject.BusinessObjects;
using static Microsoft.Playwright.Assertions;

namespace SpecFlowProject.Pom;
public class ViewCatalogItemsPage : Base
{
    private const int DefaultTimeoutMs = 30_000;
    private const int ShortTimeoutMs = 8_000;
    private const int PollMs = 200;
    protected ILocator _marketPlaceLink => Page.Locator("h2:has-text('Marketplace')").Nth(0);
    private ILocator _Offlinesupplierbtn => Page.Locator(".left-title button:nth-child(3)");
    private ILocator _Selectcatalog => Page.Locator("#main-catalogs-section > div.catalog-display > div:nth-child(1) > a");
    private ILocator _Offlinecatalog => Page.Locator("a[href='/Buyer/Catalog/ProductList?catalogId=1742209193']");
    private ILocator _favoritesProductsbtn => Page.Locator("h2:has-text('Favorite Products')");
    private ILocator openDropdownLocator =>Page.FrameLocator("#v4Container").Locator(".relative.catalog-tree-view-dropdown span:nth-child(2)").First;
    private ILocator _CartItems => Page.Locator(".cartItems");
    private ILocator _Xbtn => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.helpDialog.ui-draggable.ui-resizable.ui-dialog-buttons a");
    private ILocator favItemCells => Page.Locator("table#favoriteSummaryGrid td[aria-describedby='favoriteSummaryGrid_ItemNum']");
    private ILocator cartItemCells => Page.Locator(".itemNumber span");
    private ILocator _ManageFolders => Page.Locator("a:has-text('Manage Folders')");
    private ILocator _OwnedFolderName => Page.Locator("#favoriteFolderSelectCopy li:has-text('Owned Folder')");
    private ILocator _ownGLCode => Page.Locator("#favoriteFolderSelectGLCode li");
    private ILocator _NewFolder => Page.Locator("#newButton");
    private ILocator _FolderName => Page.Locator("#favMaintName");
    private ILocator _SelectGLCode => Page.Locator("#favoriteFolderSelectGLCode li:nth-child(1)");
    private ILocator _SaveFolder => Page.Locator("#saveButton");
    private IFrameLocator V4 => Page.FrameLocator("#v4Container");
    private ILocator _radiobtninselectafoldermodal => V4.Locator("div.flex.items-center.mb-1:has(input[type='radio'])");
    private ILocator _Addbtn => V4.Locator(".px-2.py-2.flex.justify-start.rounded-b-md button");
    private ILocator _AddtoCartbtn => V4.Locator("button:has-text('Add to Cart')");
    private ILocator _AddtoFavoritesbtn => V4.Locator("button:has-text('Add to Favorites')");
    private ILocator _Xicon => V4.Locator(".slide-pane__content button").First;
    private ILocator grid => V4.Locator(".k-widget.k-grid.product-list-view");
    private ILocator descButtons => grid.Locator("tbody tr td:nth-child(7) button");
    private ILocator itemCells => V4.Locator(".k-grid-container table tbody tr td:nth-child(5)");
    private ILocator filterInput => V4.Locator(".k-form-field.flex.flex-row.space-x-2 span input");
    private ILocator firstRowItemCell => V4.Locator(".k-grid-container table tbody tr:nth-child(1) td:nth-child(5)");
    private ILocator AddQtybtn => V4.Locator(".slide-pane__content button:nth-child(3)").First;
    private ILocator _AddtoFavoritesbtnindescription => V4.Locator(".slide-pane__content div:nth-child(2) div:nth-child(3) button:nth-child(1)").First;
    private ILocator _itemNumberInDesc => V4.Locator("div:nth-child(1) > div > div:nth-child(2) > span.text-black").First;
    private ILocator _AddtoCarticon => V4.Locator(".slide-pane__content div:nth-child(2) div div div:nth-child(2) div:nth-child(2) div:nth-child(2) div:nth-child(1)").First;
    private ILocator _Pictureviewbtn => V4.Locator(".k-tabstrip.k-tabstrip-top ul li:nth-child(2)").First;
    private ILocator cards => V4.Locator("article[id^='product-card-']");
    private ILocator buttons => V4.Locator("article[id^='product-card-'] button:has-text('View Info')");
    private ILocator _Editbtn => V4.Locator("div.flex.items-center.gap-2.mt-2.flex-wrap  > div > button > span").First;
    private ILocator Description => V4.Locator(".grid.grid div:nth-child(1) div:nth-child(1) span:nth-child(1) input:nth-child(1)").First;
    private ILocator Price => V4.Locator(".grid.grid div:nth-child(2) div:nth-child(1) span:nth-child(1) input:nth-child(1)").First;
    private ILocator Upc => V4.Locator(".grid.grid div:nth-child(1) div:nth-child(2) span:nth-child(1) input:nth-child(1)").First;
    private ILocator MfgName => V4.Locator(".grid.grid div:nth-child(1) div:nth-child(3) span:nth-child(1) input:nth-child(1)").First;
    private ILocator BrandName => V4.Locator(".grid.grid div:nth-child(1) div:nth-child(4) span:nth-child(1) input:nth-child(1)").First;
    private ILocator CasePack => V4.Locator(".grid.grid div:nth-child(1) div:nth-child(5) span:nth-child(1) input:nth-child(1)").First;
    private ILocator UNSPSC => V4.Locator(".grid.grid div:nth-child(2) div:nth-child(2) span:nth-child(1) input:nth-child(1)").First;
    private ILocator MfgNumber => V4.Locator(".grid.grid div:nth-child(2) div:nth-child(3) span:nth-child(1) input:nth-child(1)").First;
    private ILocator Weight => V4.Locator(".grid.grid div:nth-child(2) div:nth-child(5) span:nth-child(1) input:nth-child(1)").First;
    private ILocator UomDropdown => V4.Locator("#uom").First;
    private ILocator UomItems => V4.Locator(".k-list ul li");
    private ILocator Savebtn => V4.Locator(".slide-pane__content div button:nth-child(1)").First;
    private ILocator InfoDescription => V4.Locator(".flex.flex-col div h2").First;
    private ILocator InfoPrice => panel.Locator("span.text-lg.font-bold").First;
    private ILocator InfoUPC => V4.Locator("div:nth-child(1) > div > div:nth-child(6) > span:nth-child(2)").First;
    private ILocator InfoUNSPSC => V4.Locator("div:nth-child(1) > div > div:nth-child(7) > span:nth-child(2)").First;
    private ILocator InfoMfgName => V4.Locator("div:nth-child(2) > div > div:nth-child(1) > span:nth-child(2)").First;
    private ILocator InfoMfgNumber => V4.Locator("div:nth-child(2) > div > div:nth-child(2) > span:nth-child(2)").First;
    private ILocator InfoBrandName => V4.Locator("div:nth-child(2) > div > div:nth-child(3) > span:nth-child(2)").First;
    private ILocator InfoUom => V4.Locator("div:nth-child(2) > div > div:nth-child(7) > span:nth-child(2)").First;
    private ILocator InfoCasePackUnits => V4.Locator("div:nth-child(2) > div > div:nth-child(8) > span:nth-child(2)").First;
    private ILocator GridBrandName => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(6)").First;
    private ILocator GridDescription => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(7)").First;
    private ILocator GridUom => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(9)").First;
    private ILocator GridCasePack => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(10)").First;
    private ILocator GridMfgNumber => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(11)").First;
    private ILocator GridPrice => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(12)").First;
    private ILocator GridWeight => V4.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(13)").First;
    private ILocator popupInFrameLocator => V4.Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
    private ILocator popupInPageLocator => Page.Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
    private ILocator AllDropdown => V4.Locator("#catalog-category-dropdown > button > span").First;
    private ILocator ContractedItem => V4.GetByRole(AriaRole.Option, new() { Name = "Only Contracted Items" });
    private ILocator noItemsMsg => V4.GetByText("No items to display", new() { Exact = true }).First;
    private ILocator GridRows => V4.Locator(".k-grid-content tbody tr");
    private ILocator ContractedIconAnyRow => V4.Locator(".k-grid-content tbody [data-tooltip-content='Contracted Item']").First;
    private ILocator FilterIcon(int colIndex) => V4.Locator($".k-grid-header-wrap table thead tr:nth-child(1) th:nth-child({colIndex}) span div span").First;
    private ILocator FilterInputSearch => V4.Locator(".k-filter-menu-container input").First;
    private ILocator PopupFilterButton => V4.Locator(".k-filter-menu-container div button:nth-child(2)").First;
    private ILocator ColumnCells(int colIndex) => V4.Locator($"div.k-grid-container > div > div:nth-child(1) > table > tbody > tr > td:nth-child({colIndex})");
    private ILocator PopupClearButton => V4.Locator("button:has-text('Clear Filters')").First;
    private ILocator ClosebtninImage => V4.Locator(".flex-grow.flex.justify-end button").First;
    private ILocator panel => V4.Locator(".slide-pane__content:has-text('Item Information')").First;
    private ILocator noImageMsg => panel.Locator("text=/No\\s*Image\\s*Available/i").First;
    private ILocator itemImagePanel => V4.Locator(".slide-pane__content:has-text('Item Image')").First;
    private ILocator AttributeFilterButton => V4.Locator("th:nth-child(4) > span.k-cell-inner > div > span").First;
    private ILocator popupInFrame => V4.Locator(".k-tooltip, .k-animation-container .k-tooltip, .k-tooltip-content");
    private ILocator popupOnPage => Page.Locator(".k-tooltip, .k-animation-container .k-tooltip, .k-tooltip-content");
    private ILocator SortByDropdown => V4.Locator("#sort-by-dropdown").First;
    private ILocator Itemnumberdescending => V4.Locator(".k-list.k-list-md li:nth-child(2)").First;
    private ILocator Itemnumberascending => V4.Locator(".k-list.k-list-md li:nth-child(1)").First;
    private ILocator DescriptionAscending => V4.Locator(".k-list.k-list-md li:nth-child(3)").First;
    private ILocator DescriptionDescending => V4.Locator(".k-list.k-list-md li:nth-child(4)").First;
    private ILocator PriceAscending => V4.Locator(".k-list.k-list-md li:nth-child(5)").First;
    private ILocator PriceDescending => V4.Locator(".k-list.k-list-md li:nth-child(6)").First;
    private ILocator SortListBox => V4.Locator("ul[role='listbox']").First;
    private ILocator Cards => V4.Locator("article[id^='product-card-']");

    public ViewCatalogItemsPage(IPage page) : base(page) { }
    private string? _selectedFolderName;
    private string? _selectedItemNumberFromDesc;
    private List<string> _selectedItemNumbers = new();
    private async Task WaitUntilLoaderHidden(int timeoutMs = DefaultTimeoutMs)
    {
        var loaders = V4.Locator(".k-loading-mask, .k-loading-image, .k-loader, .k-loading-color");
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                if (await loaders.CountAsync() == 0)
                    return;
                bool anyVisible = false;
                int c = await loaders.CountAsync();
                for (int i = 0; i < Math.Min(c, 5); i++)
                {
                    if (await loaders.Nth(i).IsVisibleAsync())
                    {
                        anyVisible = true;
                        break;
                    }
                }
                if (!anyVisible) return;
            }
            catch
            {            
            }
            await Task.Delay(PollMs);
        }
    }
/*public async Task WaitForGridToLoadAsync(int timeoutMs = 25000)
{
    var endTime = DateTime.Now.AddMilliseconds(timeoutMs);

    while (DateTime.Now < endTime)
    {
        int rows = await GridRows.CountAsync();

        bool noItemsVisible = await noItemsMsg.IsVisibleAsync();

        Console.WriteLine($"Rows Count: {rows}");
        Console.WriteLine($"No Items Visible: {noItemsVisible}");

        if (rows > 0 || noItemsVisible)
        {
            return;
        }

        await Task.Delay(1000);
    }

    Assert.Fail(
        $"Grid did not load within {timeoutMs}ms. " +
        $"Rows={await GridRows.CountAsync()}, " +
        $"NoItemsVisible={await noItemsMsg.IsVisibleAsync()}");
} */

public async Task WaitForGridToLoadAsync(int timeoutMs = 40000)
{
    var timeout = DateTime.Now.AddMilliseconds(timeoutMs);

    while (DateTime.Now < timeout)
    {
        int rows = await GridRows.CountAsync();
        bool noItemsVisible = await noItemsMsg.IsVisibleAsync();

        if (rows > 0 || noItemsVisible)
        {
            return;
        }

        await Page.WaitForTimeoutAsync(1000);
    }

    int finalRows = await GridRows.CountAsync();
    bool finalNoItems = await noItemsMsg.IsVisibleAsync();

    Assert.Fail(
        $"Grid did not load within {timeoutMs}ms. Rows={finalRows}, NoItemsVisible={finalNoItems}");
}
    private async Task<string> SnapshotFirstRowAsync()
    {
        try
        {
            if (await noItemsMsg.IsVisibleAsync())
                return "NO_ITEMS";
            if (await firstRowItemCell.CountAsync() > 0)
                return ((await firstRowItemCell.InnerTextAsync()) ?? "").Trim();
            if (await itemCells.CountAsync() > 0)
                return ((await itemCells.First.InnerTextAsync()) ?? "").Trim();
        }
        catch {}
        return Guid.NewGuid().ToString("N");
    }
    private async Task WaitForGridChangeAsync(string before, int timeoutMs = DefaultTimeoutMs)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            await WaitUntilLoaderHidden(ShortTimeoutMs);
            await WaitForGridToLoadAsync(ShortTimeoutMs);
            if (await noItemsMsg.IsVisibleAsync())
                return;
            var after = await SnapshotFirstRowAsync();
            if (!string.Equals(before, after, StringComparison.Ordinal))
                return;
            await Task.Delay(PollMs);
        }
        TestContext.Progress.WriteLine("Warning: Grid did not change after action (continuing).");
    }
    private static List<int> PickRandomIndices(int count, int maxPick)
    {
        if (count <= 0) return new();
        int toPick = Random.Shared.Next(1, Math.Min(maxPick, count) + 1);
        return Enumerable.Range(0, count).OrderBy(_ => Random.Shared.Next()).Take(toPick).ToList();
    }
    private static async Task EnsureCheckedAsync(ILocator checkbox, ILocator clickSurface)
    {
        if (await checkbox.IsCheckedAsync()) return;
        await clickSurface.ClickAsync(new() { Force = true });
        if (!await checkbox.IsCheckedAsync())
            await checkbox.CheckAsync(new() { Force = true });
    }
    private static async Task<bool> WaitVisibleAsync(ILocator locator, int timeoutMs = 8_000)
    {
        try
        {
            await locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
    public async Task Selectedhostedcatalog()
    {
        await _marketPlaceLink.ClickAsync();
        await _AllSuppliers.ClickAsync();
        await _Onlinesupplierbtn.ClickAsync();
        await _Selectcatalog.ClickAsync();
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
    }
    public async Task VerifyTitle(string name, bool forceElse = false)
    {
        if (!forceElse && name.IndexOf("Period", StringComparison.OrdinalIgnoreCase) != -1)
        {
            await Expect(V4.Locator($"table thead tr th .text-center:has-text('{name}')").First)
                .ToBeVisibleAsync();
        }
        else
        {
            await Expect(V4.Locator("span[class='k-column-title']").GetByText(name, new() { Exact = true }).First)
                .ToBeVisibleAsync();
        }
    }
    public async Task VerifyDataGrid(string column)
    {
        await VerifyTitle(column);
    }
    public async Task<List<string>> Checkboxbtn()
    {
        await WaitForGridToLoadAsync();
        if (await noItemsMsg.IsVisibleAsync())
            return new List<string>();
        var rows = V4.Locator(".k-grid-container tbody[role='presentation'] tr.k-master-row");
        await rows.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        int rowCount = await rows.CountAsync();
        if (rowCount == 0) return new List<string>();
        var picked = PickRandomIndices(rowCount, maxPick: 5);
        int itemNumberColumnIndex = 5;
        var selectedItemNumbers = new List<string>();
        foreach (var idx in picked)
        {
            var row = rows.Nth(idx);
            await row.ScrollIntoViewIfNeededAsync();
            var checkboxInput = row.Locator("td:nth-child(1) input[type='checkbox']").First;
            var checkboxUi = row.Locator("td:nth-child(1) label, td:nth-child(1) .k-checkbox-label, td:nth-child(1)").First;
            await EnsureCheckedAsync(checkboxInput, checkboxUi);
            var itemNo = (await row.Locator($"td:nth-child({itemNumberColumnIndex})").InnerTextAsync()).Trim();
            if (!string.IsNullOrWhiteSpace(itemNo))
                selectedItemNumbers.Add(itemNo);
            Console.WriteLine($"Clicked row index {idx}, Item # = {itemNo}");
        }
        _selectedItemNumbers = selectedItemNumbers;
        return selectedItemNumbers;
    }
    public async Task<string> Addtofavorites()
    {
        await _AddtoFavoritesbtn.ClickAsync();
        int count = await _radiobtninselectafoldermodal.CountAsync();
        if (count == 0)
            throw new Exception("No folder radio options found in Select a Folder modal.");
        int idx = Random.Shared.Next(0, count);
        var row = _radiobtninselectafoldermodal.Nth(idx);
        string folderName = (await row.Locator("label").First.InnerTextAsync()).Trim();
        var radio = row.Locator("input[type='radio']").First;
        await radio.ScrollIntoViewIfNeededAsync();
        await radio.CheckAsync(new() { Force = true });
        if (!await radio.IsCheckedAsync())
            throw new Exception($"Radio did not get selected for folder: {folderName}");
        await _Addbtn.ClickAsync();
        Console.WriteLine($"Selected folder: {folderName}");
        _selectedFolderName = folderName;
        return folderName;
    }
    public async Task ValidateFavoriteIcon()
    {
        if (string.IsNullOrWhiteSpace(_selectedFolderName))
            throw new Exception("Folder name not set. Call Addtofavorites() first.");
        if (_selectedItemNumbers == null || _selectedItemNumbers.Count == 0)
            throw new Exception("No selected items stored. Call Checkboxbtn() first.");
        await _favoritesProductsbtn.ClickAsync();
        
        var folder = Page.GetByText(_selectedFolderName).First;
        await folder.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await folder.ClickAsync();
        
        await favItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        foreach (var itemNo in _selectedItemNumbers)
        {
            var match = favItemCells.Filter(new() { HasTextString = itemNo });
            await Expect(match).ToHaveCountAsync(1);
        }
    }
/*    public async Task AddtoCartfun()
    {
        var before = await SnapshotFirstRowAsync();
        await _AddtoCartbtn.ClickAsync();
        await Page.ReloadAsync();
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
    } */

    public async Task AddtoCartfun()
    {
        await _AddtoCartbtn.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        await _AddtoCartbtn.ClickAsync();

    }
    public async Task DescriptionLinkBtn()
    {
        await WaitForGridToLoadAsync();
        await WaitUntilLoaderHidden();
        await grid.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        
        if (await noItemsMsg.IsVisibleAsync())
            throw new Exception("No items to display in grid.");
        
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            int count = await descButtons.CountAsync();
            if (count > 0)
            {
                var btn = descButtons.Nth(Random.Shared.Next(count));
                await btn.ScrollIntoViewIfNeededAsync();
                try
                {
                    await btn.ClickAsync(new() { Timeout = 5000 });
                    return;
                }
                catch
                {
                    await Task.Delay(200);
                }
            }
            await Task.Delay(200);
        }
        throw new Exception($"Could not find or click Description button within {DefaultTimeoutMs}ms.");
    }
    public async Task SelectedCatalog()
    {
        await openDropdownLocator.ClickAsync();
        ILocator popup;
        try
        {
            await popupInFrameLocator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5_000 });
            popup = popupInFrameLocator;
        }
        catch
        {
            await popupInPageLocator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10_000 });
            popup = popupInPageLocator;
        }
        var hostedGroup = popup.Locator(".k-treeview-item:has(span:has-text('HOSTED CATALOGS'))").First;
        await hostedGroup.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        var hostedLeafTexts = hostedGroup.Locator("ul span.k-treeview-leaf-text");
        await hostedLeafTexts.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        int total = await hostedLeafTexts.CountAsync();
        if (total == 0)
            throw new Exception("No selectable catalogs found under HOSTED CATALOGS.");
        int limit = Math.Min(5, total);
        int pick = Random.Shared.Next(0, limit);
        var chosen = hostedLeafTexts.Nth(pick);
        string catalogName = (await chosen.InnerTextAsync()).Trim();
        await chosen.ScrollIntoViewIfNeededAsync();
        await chosen.ClickAsync();
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
        Console.WriteLine($"Selected catalog: {catalogName}");
    }
    public async Task<string> Filterbytext()
    {
        await WaitForGridToLoadAsync();
        if (await noItemsMsg.IsVisibleAsync())
            throw new Exception("No items to display");
        await itemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        int count = await itemCells.CountAsync();
        if (count == 0)
            throw new Exception("No items to display");
        int index = Random.Shared.Next(count);
        string itemNo = (await itemCells.Nth(index).InnerTextAsync()).Trim();
        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Selected Item # is empty.");
        string before = await SnapshotFirstRowAsync();
        await filterInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await filterInput.FillAsync(itemNo);
        await WaitForGridChangeAsync(before);
        await firstRowItemCell.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        string filteredItem = (await firstRowItemCell.InnerTextAsync()).Trim();
        if (!filteredItem.Contains(itemNo, StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Filter validation failed. Expected Item # '{itemNo}', but first row shows '{filteredItem}'.");
        string beforeClear = await SnapshotFirstRowAsync();
        await PopupClearButton.ClickAsync();
        await WaitForGridChangeAsync(beforeClear);
        return itemNo;
    }
    public async Task Validateitemsinaddtocart()
    {
        await _CartItems.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = DefaultTimeoutMs
    });
        await _CartItems.ClickAsync();
        await _Xbtn.ClickAsync();
        if (_selectedItemNumbers == null || _selectedItemNumbers.Count == 0)
            throw new Exception("No selected items stored. Call Checkboxbtn() first.");
        await cartItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        foreach (var itemNo in _selectedItemNumbers)
        {
            var match = cartItemCells.Filter(new() { HasTextString = itemNo });
            await Expect(match).ToHaveCountAsync(1);
        }
    } 

/*public async Task Validateitemsinaddtocart()
{
    await _CartItems.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = DefaultTimeoutMs
    });

    await _CartItems.ScrollIntoViewIfNeededAsync();

    await _CartItems.ClickAsync(new()
    {
        Force = true
    });

    await _Xbtn.ClickAsync();
    await WaitUntilLoaderHidden();

    await cartItemCells.First.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = DefaultTimeoutMs
    });

    if (_selectedItemNumbers == null || _selectedItemNumbers.Count == 0)
        throw new Exception("No selected items stored. Call Checkboxbtn() first.");

    foreach (var itemNo in _selectedItemNumbers)
    {
        var match = cartItemCells.Filter(new()
        {
            HasTextString = itemNo
        });

        await Expect(match).ToHaveCountAsync(1);
    }
} */

    public async Task<(string FolderName, string ItemNo)> Addtofavoritesbtnindesc()
    {
        await AddQtybtn.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await AddQtybtn.ClickAsync();
        await _itemNumberInDesc.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        string itemNo = (await _itemNumberInDesc.InnerTextAsync()).Trim();
        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Item # in description is empty.");
        _selectedItemNumberFromDesc = itemNo;
        await _AddtoFavoritesbtnindescription.ClickAsync();
        int count = await _radiobtninselectafoldermodal.CountAsync();
        if (count == 0) throw new Exception("No folder options found.");
        int idx = Random.Shared.Next(count);
        var row = _radiobtninselectafoldermodal.Nth(idx);
        string folderName = (await row.Locator("label").First.InnerTextAsync()).Trim();
        var radio = row.Locator("input[type='radio']").First;
        await radio.CheckAsync(new() { Force = true });
        if (!await radio.IsCheckedAsync())
            throw new Exception($"Radio did not get selected for folder: {folderName}");
        await Expect(_Addbtn).ToBeEnabledAsync();
        await _Addbtn.ClickAsync();
        _selectedFolderName = folderName;
        Console.WriteLine($"Selected folder: {folderName}");
        Console.WriteLine($"Captured Item #: {itemNo}");
        return (folderName, itemNo);
    }
    public async Task ValidateAddtoFavindesc()
    {
        if (string.IsNullOrWhiteSpace(_selectedFolderName))
            throw new Exception("Folder name not set. Call Addtofavoritesbtnindesc() first.");
        if (string.IsNullOrWhiteSpace(_selectedItemNumberFromDesc))
            throw new Exception("Item # not set. Capture it in Addtofavoritesbtnindesc() first.");
        await _favoritesProductsbtn.ClickAsync();
        var folderLink = Page.GetByRole(AriaRole.Link, new() { Name = _selectedFolderName });
        if (await folderLink.CountAsync() == 0)
            folderLink = Page.GetByText(_selectedFolderName, new() { Exact = true });
        await folderLink.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await folderLink.First.ClickAsync();
        await favItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        var match = favItemCells.Filter(new() { HasTextString = _selectedItemNumberFromDesc });
        await Expect(match).ToHaveCountAsync(1);
    }

    public async Task Addtocartbtnindescription()
    {
        await AddQtybtn.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        await AddQtybtn.ClickAsync();

        await _itemNumberInDesc.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        string itemNo = (await _itemNumberInDesc.InnerTextAsync()).Trim();

        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Item # in description is empty.");

        _selectedItemNumberFromDesc = itemNo;

        Console.WriteLine($"Captured Item #: {_selectedItemNumberFromDesc}");

        await _AddtoCarticon.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = DefaultTimeoutMs
        });

        await _AddtoCarticon.ClickAsync();

        await Task.Delay(2000);

        if (await _Xicon.IsVisibleAsync())
        {
            await _Xicon.ClickAsync();
        }
    }

    public async Task CartItemsValidation()
    {
        await _CartItems.ClickAsync();
        await _Xbtn.ClickAsync();
        if (string.IsNullOrWhiteSpace(_selectedItemNumberFromDesc))
            throw new Exception("Item # not stored. Call Addtocartbtnindescription() first.");
        await cartItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            var match = cartItemCells.Filter(new() { HasTextString = _selectedItemNumberFromDesc });
            int count = await match.CountAsync();
            if (count >= 1)
            {
                await Expect(match).ToHaveCountAsync(1);
                return;
            }
            await Task.Delay(200);
        }
        var matchFinal = cartItemCells.Filter(new() { HasTextString = _selectedItemNumberFromDesc });
        await Expect(matchFinal).ToHaveCountAsync(1);
    }
    public async Task Pictureviewtab()
    {
        await _Pictureviewbtn.ClickAsync();
        await cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
    }
    public async Task Selectcheckboxinpictureview()
    {
        await cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        int cardCount = await cards.CountAsync();
        if (cardCount == 0)
            throw new Exception("No product cards found in Picture View.");
        int idx = Random.Shared.Next(cardCount);
        var card = cards.Nth(idx);
        var checkbox = card.Locator("input[type='checkbox']").First;
        await checkbox.ScrollIntoViewIfNeededAsync();
        await checkbox.CheckAsync(new() { Force = true });
        if (!await checkbox.IsCheckedAsync())
            throw new Exception($"Checkbox was not selected for card index {idx}.");
        string cardId = await card.GetAttributeAsync("id") ?? throw new Exception("Card id not found.");
        string itemNo = cardId.StartsWith("product-card-", StringComparison.OrdinalIgnoreCase)
            ? cardId.Substring("product-card-".Length)
            : cardId;
        _selectedItemNumbers = new List<string> { itemNo };
    }
    public async Task ViewInfobtn()
    {
        await buttons.First.WaitForAsync(new() { State = WaitForSelectorState.Attached, Timeout = DefaultTimeoutMs });
        int count = await buttons.CountAsync();
        if (count == 0)
            throw new Exception("No 'View Info' buttons found. (Check selector / ensure Picture View loaded)");
        int idx = Random.Shared.Next(count);
        var btn = buttons.Nth(idx);
        await btn.ScrollIntoViewIfNeededAsync();
        await btn.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await btn.ClickAsync();
    }
    public async Task OfflineSuppliers()
    {
        await _marketPlaceLink.ClickAsync();
        await _AllSuppliers.ClickAsync();
        await _Offlinesupplierbtn.ClickAsync();
        await _Offlinecatalog.ClickAsync();
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
    }
    public async Task Editbutton()
    {
        await _Editbtn.ClickAsync();
    }
    public async Task<CommonContext> Valuesenter()
    {
        var values = new CommonContext
        {
            Description = RandomAlphaNumeric(10),
            Price = RandomDigits(3),
            UPC = RandomAlphaNumeric(5),
            MfgName = RandomAlphaNumeric(5),
            BrandName = RandomAlphaNumeric(5),
            CasePackUnits = RandomAlphaNumeric(5),
            UNSPSC = RandomAlphaNumeric(5),
            MfgNumber = RandomAlphaNumeric(5),
            Weight = RandomAlphaNumeric(5)
        };
        await Description.FillAsync(values.Description);
        await Price.FillAsync(values.Price);
        await Upc.FillAsync(values.UPC);
        await MfgName.FillAsync(values.MfgName);
        await BrandName.FillAsync(values.BrandName);
        await CasePack.FillAsync(values.CasePackUnits);
        await UNSPSC.FillAsync(values.UNSPSC);
        await MfgNumber.FillAsync(values.MfgNumber);
        await Weight.FillAsync(values.Weight);
        values.UOM = await SelectRandomUomAsync();
        return values;
    }
    private static string RandomAlphaNumeric(int maxLen)
    {
        int len = Random.Shared.Next(1, maxLen + 1);
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        return new string(Enumerable.Range(0, len).Select(_ => chars[Random.Shared.Next(chars.Length)]).ToArray());
    }
    private static string RandomDigits(int maxLen)
    {
        int len = Random.Shared.Next(1, maxLen + 1);
        const string digits = "0123456789";
        return new string(Enumerable.Range(0, len).Select(_ => digits[Random.Shared.Next(digits.Length)]).ToArray());
    }
    private async Task<string> SelectRandomUomAsync()
    {
        await UomDropdown.ClickAsync();
        await UomItems.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        int count = await UomItems.CountAsync();
        if (count == 0)
            throw new Exception("UOM dropdown opened but no items were found.");
        int index = Random.Shared.Next(0, count);
        var option = UomItems.Nth(index);
        string selected = (await option.InnerTextAsync()).Trim();
        await option.ClickAsync();
        return selected;
    }
    public async Task Savebtnfun()
    {
        await Savebtn.ClickAsync();
    }


    private static string NormalizePrice(string raw)
    {
        var match = Regex.Match(raw, @"\d+(\.\d+)?");

        if (!match.Success)
            return raw.Trim();

        var number = match.Value;

        if (decimal.TryParse(number, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
        {
            if (d == decimal.Truncate(d))
                return decimal.Truncate(d).ToString(CultureInfo.InvariantCulture);

            return d.ToString(CultureInfo.InvariantCulture);
        }

        return number;
    }

    private static string NormalizeNumber(string raw)
    {
        var text = raw.Trim();
        text = Regex.Replace(text, @"[^\d\.\-]", "");
        if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
        {
            if (d == decimal.Truncate(d))
                return decimal.Truncate(d).ToString(CultureInfo.InvariantCulture);
            return d.ToString(CultureInfo.InvariantCulture);
        }
        return raw.Trim();
    }
    public async Task ValidateValuesinItemInformation(CommonContext expected)
    {
        await Expect(InfoDescription).ToHaveTextAsync(new Regex(Regex.Escape(expected.Description)), new() { Timeout = DefaultTimeoutMs });
        var actualDescription = (await InfoDescription.InnerTextAsync()).Trim();
        var rawPrice = await InfoPrice.InnerTextAsync();
        Console.WriteLine($"RAW UI PRICE: {rawPrice}");
        var actualPrice = NormalizePrice(rawPrice);
        Console.WriteLine($"EXPECTED PRICE: {expected.Price}");
        Console.WriteLine($"ACTUAL PRICE: {actualPrice}");

        var actualUpc = (await InfoUPC.InnerTextAsync()).Trim();
        var actualUnspsc = (await InfoUNSPSC.InnerTextAsync()).Trim();
        var actualMfgName = (await InfoMfgName.InnerTextAsync()).Trim();
        var actualMfgNumber = (await InfoMfgNumber.InnerTextAsync()).Trim();
        var actualBrandName = (await InfoBrandName.InnerTextAsync()).Trim();
        var actualUom = (await InfoUom.InnerTextAsync()).Trim();
        var actualCasePack = (await InfoCasePackUnits.InnerTextAsync()).Trim();
        Assert.Multiple(() =>
        {
            Assert.That(actualDescription, Is.EqualTo(expected.Description), "Description mismatch");
            Assert.That(actualPrice, Is.EqualTo(expected.Price), "Price mismatch (UI shows currency)");
            Assert.That(actualUpc, Is.EqualTo(expected.UPC), "UPC mismatch");
            Assert.That(actualUnspsc, Is.EqualTo(expected.UNSPSC), "UNSPSC mismatch");
            Assert.That(actualMfgName, Is.EqualTo(expected.MfgName), "MfgName mismatch");
            Assert.That(actualMfgNumber, Is.EqualTo(expected.MfgNumber), "MfgNumber mismatch");
            Assert.That(actualBrandName, Is.EqualTo(expected.BrandName), "BrandName mismatch");
            Assert.That(actualUom, Is.EqualTo(expected.UOM), "UOM mismatch");
            Assert.That(actualCasePack, Is.EqualTo(expected.CasePackUnits), "Case Pack Units mismatch");
        });
        await _Xicon.ClickAsync();
    }

        public async Task ValidateValuesInListView(CommonContext expected)
    {
        await filterInput.ClickAsync();
        await filterInput.FillAsync(expected.Description);
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
        await Task.Delay(500);
        
        var deadline = DateTime.UtcNow.AddMilliseconds(DefaultTimeoutMs);
        string actualDesc = "";
        while (DateTime.UtcNow < deadline)
        {
            try
            {
                actualDesc = (await GridDescription.InnerTextAsync()).Trim();
                if (actualDesc.Equals(expected.Description, StringComparison.OrdinalIgnoreCase))
                    break;
            }
            catch { }
            await Task.Delay(200);
        }
        
        var actualBrand = (await GridBrandName.InnerTextAsync()).Trim();
        var actualUom = (await GridUom.InnerTextAsync()).Trim();
        var actualCasePack = (await GridCasePack.InnerTextAsync()).Trim();
        var actualMfg = (await GridMfgNumber.InnerTextAsync()).Trim();
        var actualPrice = NormalizeNumber(await GridPrice.InnerTextAsync());
        var actualWeight = NormalizeNumber(await GridWeight.InnerTextAsync());
        Assert.Multiple(() =>
        {
            Assert.That(actualDesc, Is.EqualTo(expected.Description), "Grid Description mismatch");
            Assert.That(actualBrand, Is.EqualTo(expected.BrandName), "Grid BrandName mismatch");
            Assert.That(actualMfg, Is.EqualTo(expected.MfgNumber), "Grid Mfg# mismatch");
            Assert.That(actualUom, Is.EqualTo(expected.UOM), "Grid UOM mismatch");
            Assert.That(actualCasePack, Is.EqualTo(expected.CasePackUnits), "Grid CasePack mismatch");
            Assert.That(actualPrice, Is.EqualTo(NormalizeNumber(expected.Price)), "Grid Price mismatch");
            Assert.That(actualWeight, Is.EqualTo(NormalizeNumber(expected.Weight)), "Grid Weight mismatch");
        });
    }
public async Task ValidateOnlyContractedItems()
{
    await AllDropdown.ClickAsync();

    try
    {
        await ContractedItem.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 5000
        });

        await ContractedItem.ClickAsync();
    }
    catch
    {
        Assert.Fail("Contracted Items are not showing.");
    }

    await WaitUntilLoaderHidden();
    await WaitForGridToLoadAsync();

    if (await noItemsMsg.IsVisibleAsync())
    {
        string message = (await noItemsMsg.InnerTextAsync())?.Trim();

        Assert.Fail(
            $"No contracted items found. Application displayed: '{message}'");
    }

    int rowCount = await GridRows.CountAsync();

    Assert.That(rowCount, Is.GreaterThan(0),
        "Grid has no rows and no 'No items to display' message appeared.");

    for (int i = 0; i < rowCount; i++)
    {
        var currentRow = GridRows.Nth(i);

        var iconInRow = currentRow
            .Locator("div[data-tooltip-content='Contracted Item']");

        int iconCount = await iconInRow.CountAsync();

        Assert.That(iconCount, Is.GreaterThan(0),
            $"Contracted Item flag icon not displayed in row {i + 1}");

        await iconInRow.First.HoverAsync();

        await Expect(iconInRow.First)
            .ToHaveAttributeAsync("data-tooltip-content", "Contracted Item");
    }
}
    public async Task ValidateColumnFilterAsync(int colIndex, string columnName)
    {
        await WaitUntilLoaderHidden();
        await WaitForGridToLoadAsync();
        var colCells = ColumnCells(colIndex);
        var filterIcon = FilterIcon(colIndex);
        await colCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        var values = (await colCells.AllInnerTextsAsync())
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();
        if (values.Count == 0)
        {
            Console.WriteLine($"[{columnName}] Skipping filter validation because the column has no values.");
            return;
        }
        var valueCounts = values.GroupBy(v => v).ToDictionary(g => g.Key, g => g.Count());
        var candidates = valueCounts.Where(kvp => kvp.Value > 1).Select(kvp => kvp.Key).ToList();
        if (candidates.Count == 0)
        {
            Console.WriteLine($"[{columnName}] Skipping filter validation because no values appear more than once.");
            return;
        }
        var selectedValue = candidates[Random.Shared.Next(candidates.Count)];
        Console.WriteLine($"[{columnName}] Selected: {selectedValue}");
        string before = await SnapshotFirstRowAsync();
        await filterIcon.ClickAsync(new() { Force = true });
        await FilterInputSearch.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await FilterInputSearch.FillAsync(selectedValue);
        await PopupFilterButton.ClickAsync();
        await WaitForGridChangeAsync(before);
        if (await noItemsMsg.IsVisibleAsync())
            Assert.Fail($"No items to display after applying filter for: {columnName} = '{selectedValue}'");
        var filteredValues = (await colCells.AllInnerTextsAsync())
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
        Assert.That(filteredValues.Count, Is.GreaterThan(0), $"No rows shown after applying filter for: {columnName}");
        Assert.That(filteredValues.All(v => v.Contains(selectedValue, StringComparison.OrdinalIgnoreCase)),
            $"[{columnName}] Filter validation failed. Expected all values to contain '{selectedValue}'. " +
            $"Actual: {string.Join(", ", filteredValues.Take(25))}");
        string beforeClear = await SnapshotFirstRowAsync();
        await PopupClearButton.ClickAsync();
        await WaitForGridChangeAsync(beforeClear);
    }
    public async Task Filtersvalidation()
    {
        await ValidateColumnFilterAsync(4, "Item #");
        await ValidateColumnFilterAsync(5, "Brand Name");
        await ValidateColumnFilterAsync(6, "Description");
        await ValidateColumnFilterAsync(7, "UOM");
        await ValidateColumnFilterAsync(8, "Case Pack");
        await ValidateColumnFilterAsync(9, "Mfg #");
        await ValidateColumnFilterAsync(10, "Price");
        await ValidateColumnFilterAsync(11, "Wt.");
    }
    public async Task AddNewOwnedFolder(CommonContext commonContext)
    {
        await _favoritesProductsbtn.ClickAsync();
        await _ManageFolders.ClickAsync();
        int ownedFolderCount = await _OwnedFolderName.CountAsync();
        if (ownedFolderCount > 0)
        {
            Console.WriteLine($"Owned folder(s) found: {ownedFolderCount}. Selecting existing one.");
            await _OwnedFolderName.First.ClickAsync();
        }
        else
        {
            Console.WriteLine("No owned folders found. Creating a new one.");
            await _NewFolder.ClickAsync();
            await _FolderName.FillAsync(commonContext.OwnedFolderName);
            await _SelectGLCode.ClickAsync();
            await _SaveFolder.ClickAsync();
            await _OwnedFolderName.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs
            });
            await _OwnedFolderName.First.ClickAsync();
        }
        await CaptureOwnedGLCode(commonContext);
    }
    private static string NormalizeGLCode(string glCode)
    {
        return glCode.Replace(".", "").Replace(" ", "").Trim();
    }
    private static string ExtractGLCode(string glCode)
    {
        var parts = glCode.Split('-');
        if (parts.Length >= 2)
        {
            string extractedCode = $"{parts[0]}-{parts[1]}".Trim();
            return extractedCode.Split(' ')[0];
        }
        return glCode.Trim();
    }
    private async Task CaptureOwnedGLCode(CommonContext commonContext)
    {
        try
        {
            await _ownGLCode.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = DefaultTimeoutMs
            });
            var raw = await _ownGLCode.First.TextContentAsync() ?? "";
            commonContext.OwnedGLCode = NormalizeGLCode(ExtractGLCode(raw));
            Console.WriteLine($"GL Code: {commonContext.OwnedGLCode}");
        }
        catch (TimeoutException)
        {
            Console.WriteLine("Warning: GL Code elements not found, using default value");
            commonContext.OwnedGLCode = "DEFAULT-GL";
        }
    }
    public async Task ItemImagepanel()
    {
        await panel.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        var imgInPanel = panel.Locator("img").First;
        var noImageText = panel.Locator("text=/No\\s*Image\\s*Available/i").First;
        if (await imgInPanel.CountAsync() == 0)
        {
            await Expect(noImageText).ToBeVisibleAsync();
            return;
        }
        var src = (await imgInPanel.GetAttributeAsync("src", new() { Timeout = 1000 })) ?? "";
        var alt = (await imgInPanel.GetAttributeAsync("alt", new() { Timeout = 1000 })) ?? "";
        bool isFallback =
            src.Contains("fallback", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("fallback.svg", StringComparison.OrdinalIgnoreCase) ||
            src.Contains("noimage", StringComparison.OrdinalIgnoreCase) ||
            Regex.IsMatch(alt, "no\\s*image\\s*available", RegexOptions.IgnoreCase);
        if (isFallback)
        {
            if (await noImageText.IsVisibleAsync())
                await Expect(noImageText).ToBeVisibleAsync();
            return;
        }
        Assert.That(src, Is.Not.Empty, "Expected a real product image with non-empty src.");
        await imgInPanel.ScrollIntoViewIfNeededAsync();
        await imgInPanel.ClickAsync(new() { Timeout = DefaultTimeoutMs });
        await itemImagePanel.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await Expect(ClosebtninImage).ToBeVisibleAsync();
        await ClosebtninImage.ClickAsync(new() { Timeout = DefaultTimeoutMs });
        await itemImagePanel.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = DefaultTimeoutMs });
    }
    public async Task ValidateAllAttributeFiltersAsync()
    {
        async Task<HashSet<string>> GetTooltipsFromAttrCellAsync(ILocator attrCell)
        {
            var tips = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var candidates = attrCell.Locator("i,span,div,svg,button,a,[data-tooltip-content],[title],[aria-label]");
            int count = await candidates.CountAsync();
            int max = Math.Min(count, 7);
            for (int i = 0; i < max; i++)
            {
                var el = candidates.Nth(i);
                string? t1 = await el.GetAttributeAsync("data-tooltip-content");
                string? t2 = await el.GetAttributeAsync("title");
                string? t3 = await el.GetAttributeAsync("aria-label");
                if (!string.IsNullOrWhiteSpace(t1)) tips.Add(t1.Trim());
                if (!string.IsNullOrWhiteSpace(t2)) tips.Add(t2.Trim());
                if (!string.IsNullOrWhiteSpace(t3)) tips.Add(t3.Trim());
                try
                {
                    await el.HoverAsync(new() { Force = true });
                    if (await popupInFrame.IsVisibleAsync())
                    {
                        var txt = (await popupInFrame.InnerTextAsync())?.Trim();
                        if (!string.IsNullOrWhiteSpace(txt)) tips.Add(txt);
                    }
                    else if (await popupOnPage.IsVisibleAsync())
                    {
                        var txt = (await popupOnPage.InnerTextAsync())?.Trim();
                        if (!string.IsNullOrWhiteSpace(txt)) tips.Add(txt);
                    }
                }
                catch
                {
                }
            }
            return tips;
        }
        async Task<(ILocator MenuScope, ILocator AndOp, ILocator OrOp, ILocator ApplyBtn)> OpenFilterAndGetScopeAsync()
        {
            await AttributeFilterButton.ScrollIntoViewIfNeededAsync();
            await AttributeFilterButton.ClickAsync(new() { Force = true });
            var frameMenu = Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container");
            var pageMenu = Page.Locator(".k-filter-menu-container");
            var start = DateTime.UtcNow;
            while ((DateTime.UtcNow - start).TotalMilliseconds < 10_000)
            {
                if (await frameMenu.IsVisibleAsync())
                {
                    return (
                        frameMenu,
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(1) input").First,
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(2) input").First,
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container button:has-text('Apply')").First
                    );
                }
                if (await pageMenu.IsVisibleAsync())
                {
                    return (
                        pageMenu,
                        Page.Locator(".k-filter-menu-container ul li:nth-child(1) input").First,
                        Page.Locator(".k-filter-menu-container ul li:nth-child(2) input").First,
                        Page.Locator(".k-filter-menu-container button:has-text('Apply')").First
                    );
                }
            await Task.Delay(200);
        }
        Assert.Fail("Attribute filter menu did not open.");
        return default;
    }
    async Task SelectCheckboxByTextAsync(ILocator menuScope, string text)
    {
        var label = menuScope.Locator($"label:has-text('{text}')").First;
        if (await label.CountAsync() > 0)
        {
            await label.ClickAsync(new() { Force = true });
            return;
        }
        var textNode = menuScope.Locator($":text-is('{text}')").First;
        if (await textNode.CountAsync() > 0)
        {
            await textNode.ClickAsync(new() { Force = true });
            return;
        }
        Assert.Fail($"Could not find filter option text in dropdown: '{text}'");
    }
    async Task ClearAllCheckedAttributeOptionsAsync(ILocator menuScope)
    {
        for (int guard = 0; guard < 50; guard++)
        {
            var checkedBoxes = menuScope.Locator("input[type='checkbox']:checked");
            if (await checkedBoxes.CountAsync() == 0)
                return;
            var cb = checkedBoxes.First;
            try
            {
                await cb.UncheckAsync(new() { Force = true });
            }
            catch
            {
                var label = cb.Locator("xpath=ancestor::label[1]");
                if (await label.CountAsync() > 0)
                    await label.ClickAsync(new() { Force = true });
                else
                    break;
            }
        }
    }
    async Task WaitForGridStableAsync(int timeoutMs = 25_000)
    {
        var start = DateTime.UtcNow;
        while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
        {
            if (await noItemsMsg.IsVisibleAsync())
                return;
            if (await GridRows.CountAsync() > 0)
                return;
            try { await WaitUntilLoaderHidden(5_000); } catch { }
            await Task.Delay(250);
        }
        Assert.Fail("Grid did not stabilize after applying filter.");
    }
    async Task ApplyAttributeFilterAsync(bool useOr, List<string> tooltips)
    {
        var (menuScope, andOp, orOp, applyBtn) = await OpenFilterAndGetScopeAsync();
        if (useOr)
        {
            if (!await orOp.IsCheckedAsync())
                await orOp.CheckAsync(new() { Force = true });
        }
        else
        {
            if (!await andOp.IsCheckedAsync())
                await andOp.CheckAsync(new() { Force = true });
        }
        await ClearAllCheckedAttributeOptionsAsync(menuScope);
        foreach (var t in tooltips)
            await SelectCheckboxByTextAsync(menuScope, t);
        await applyBtn.ClickAsync();
        await WaitForGridStableAsync(25_000);
    }
    async Task<bool> RowSatisfiesAnyAsync(int rowIndex, List<string> tooltips)
    {
        var cellTips = await GetTooltipsFromAttrCellAsync(GridRows.Nth(rowIndex).Locator("td:nth-child(4)"));
        return tooltips.Any(t => cellTips.Contains(t));
    }
    async Task<bool> RowSatisfiesAllAsync(int rowIndex, List<string> tooltips)
    {
        var cellTips = await GetTooltipsFromAttrCellAsync(GridRows.Nth(rowIndex).Locator("td:nth-child(4)"));
        return tooltips.All(t => cellTips.Contains(t));
    }
    await WaitForGridToLoadAsync(25_000);
    if (await noItemsMsg.IsVisibleAsync())
        Assert.Fail("Grid shows 'No items to display' before validation.");
        int rowCount = await GridRows.CountAsync();
        Assert.That(rowCount, Is.GreaterThan(0), "Grid has no rows.");
        var allFound = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var startIcons = DateTime.UtcNow;
        while ((DateTime.UtcNow - startIcons).TotalMilliseconds < 20_000)
        {
            allFound.Clear();
            rowCount = await GridRows.CountAsync();
            for (int i = 0; i < Math.Min(rowCount, 30); i++)
            {
                var attrCell = GridRows.Nth(i).Locator("td:nth-child(4)");
                var tips = await GetTooltipsFromAttrCellAsync(attrCell);
                foreach (var t in tips)
                    allFound.Add(t);
                if (allFound.Count >= 2)
                    break;
            }
        if (allFound.Count >= 1)
            break;
        await Task.Delay(100);
    }
    var selectedTooltips = allFound.Take(2).ToList();
    if (selectedTooltips.Count == 0)
        Assert.Fail("No attribute icons/tooltips were found in the grid. Nothing to validate.");
    TestContext.Progress.WriteLine("Captured attribute tooltips: " + string.Join(" | ", selectedTooltips));
    bool baselineHasBoth = false;
    if (selectedTooltips.Count >= 2)
    {
        rowCount = await GridRows.CountAsync();
        for (int i = 0; i < Math.Min(rowCount, 50); i++)
        {
            if (await RowSatisfiesAllAsync(i, selectedTooltips))
            {
                baselineHasBoth = true;
                break;
            }
        }
    }
    await ApplyAttributeFilterAsync(useOr: true, selectedTooltips);
    if (await noItemsMsg.IsVisibleAsync())
        Assert.Fail($"No items to display after applying OR for: {string.Join(", ", selectedTooltips)}");
    int orRows = await GridRows.CountAsync();
    Assert.That(orRows, Is.GreaterThan(0), "Grid has no rows after OR.");
    for (int i = 0; i < Math.Min(orRows, 50); i++)
    {
        bool any = await RowSatisfiesAnyAsync(i, selectedTooltips);
        Assert.That(any, Is.True,
            $"Row {i + 1} does not satisfy OR. Expected at least one of: {string.Join(", ", selectedTooltips)}");
    }
    if (selectedTooltips.Count < 2)
    {
        TestContext.Progress.WriteLine(
            $"Only one attribute type available ({selectedTooltips[0]}). AND is same as OR, skipping AND validation.");
        return;
    }
    await ApplyAttributeFilterAsync(useOr: false, selectedTooltips);
    if (await noItemsMsg.IsVisibleAsync())
    {
        if (baselineHasBoth)
            Assert.Fail(
                $"AND returned no rows, but baseline grid had at least one row containing BOTH: {string.Join(", ", selectedTooltips)}");
        TestContext.Progress.WriteLine(
            $"AND returned no rows and baseline had no row with BOTH attributes. Valid for: {string.Join(", ", selectedTooltips)}");
        return;
    }
    int andRows = await GridRows.CountAsync();
    Assert.That(andRows, Is.GreaterThan(0), "Grid has no rows after AND.");
    for (int i = 0; i < Math.Min(andRows, 50); i++)
    {
        bool hasAll = await RowSatisfiesAllAsync(i, selectedTooltips);
        Assert.That(hasAll, Is.True,
            $"Row {i + 1} does not satisfy AND. Expected ALL of: {string.Join(", ", selectedTooltips)}");
    }
    }
    public enum SortField { ItemNumber, Description, Price }
    public enum SortDir { Asc, Desc }
    public async Task Sortbyfunctionalityandvalidation()
    {
        await WaitForAnyItemsAsync(timeoutMs: DefaultTimeoutMs);
        await ApplySortAndValidateAsync(Itemnumberdescending, SortField.ItemNumber, SortDir.Desc);
        await ApplySortAndValidateAsync(Itemnumberascending, SortField.ItemNumber, SortDir.Asc);
        await ApplySortAndValidateAsync(DescriptionAscending, SortField.Description, SortDir.Asc);
        await ApplySortAndValidateAsync(DescriptionDescending, SortField.Description, SortDir.Desc);
        await ApplySortAndValidateAsync(PriceAscending, SortField.Price, SortDir.Asc);
        await ApplySortAndValidateAsync(PriceDescending, SortField.Price, SortDir.Desc);
    }
    private async Task ApplySortAndValidateAsync(ILocator optionToClick, SortField field, SortDir dir)
    {
        await WaitForAnyItemsAsync(timeoutMs: DefaultTimeoutMs);
        string beforeSnapshot = await SnapshotCardsAsync();
        await SortByDropdown.ClickAsync();
        await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = DefaultTimeoutMs });
        await optionToClick.ClickAsync();
        await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = DefaultTimeoutMs });
        await WaitForCardsToReorderAsync(beforeSnapshot, timeoutMs: DefaultTimeoutMs);
        await WaitUntilSortedAsync(field, dir, timeoutMs: DefaultTimeoutMs, pollMs: 300);
    }
    private async Task WaitForAnyItemsAsync(int timeoutMs)
    {
        await Cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
    }
    private async Task<string> SnapshotCardsAsync()
    {
        try
        {
            return await Cards.EvaluateAllAsync<string>(
                "els => els.slice(0, 5).map(e => e.id).join('|')"
            );
        }
        catch
        {
            return Guid.NewGuid().ToString("N");
        }
    }
    private async Task WaitForCardsToReorderAsync(string beforeSnapshot, int timeoutMs)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            if (await Cards.CountAsync() == 0)
            {
                await Task.Delay(PollMs);
                continue;
            }
            var now = await SnapshotCardsAsync();
            if (!string.Equals(beforeSnapshot, now, StringComparison.Ordinal))
                return;
            await Task.Delay(PollMs);
        }
        TestContext.Progress.WriteLine("Warning: card order did not change after sort selection. Continuing anyway.");
    }
    private async Task WaitUntilSortedAsync(SortField field, SortDir dir, int timeoutMs, int pollMs)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        List<string>? lastItemStrings = null;
        List<string>? lastDescriptions = null;
        List<decimal>? lastPrices = null;
        while (DateTime.UtcNow < deadline)
        {
            bool ok;
            switch (field)
            {
                case SortField.ItemNumber:
                    lastItemStrings = await GetItemNumberStringsAsync();
                    ok = lastItemStrings.Count > 1 && IsSortedStrings(lastItemStrings, dir);
                    break;
                case SortField.Description:
                    lastDescriptions = await GetDescriptionsAsync();
                    ok = lastDescriptions.Count > 1 && IsSortedStrings(lastDescriptions, dir);
                    break;
                case SortField.Price:
                    lastPrices = await GetPricesAsync();
                    ok = lastPrices.Count > 1 && IsSorted(lastPrices, dir);
                    break;
                default:
                    ok = false;
                    break;
            }
            if (ok) return;
            await Task.Delay(pollMs);
        }
        if (field == SortField.ItemNumber && lastItemStrings != null)
            Assert.Fail($"Timed out waiting for Item # sorted {dir}. Last seen: {string.Join(", ", lastItemStrings)}");
        if (field == SortField.Description && lastDescriptions != null)
            Assert.Fail($"Timed out waiting for Description sorted {dir}. Last seen: {string.Join(" | ", lastDescriptions.Take(15))}");
        if (field == SortField.Price && lastPrices != null)
            Assert.Fail($"Timed out waiting for Price sorted {dir}. Last seen: {string.Join(", ", lastPrices)}");
        Assert.Fail($"Timed out waiting for {field} sorted {dir}.");
    }
    private async Task<List<string>> GetItemNumberStringsAsync()
    {
        var count = await Cards.CountAsync();
        var list = new List<string>();
        for (int i = 0; i < count; i++)
        {
            var card = Cards.Nth(i);
            var itemDd = card.Locator("dt:has-text('Item #') + dd").First;
            if (await itemDd.CountAsync() == 0)
                continue;
            string? raw = await itemDd.GetAttributeAsync("data-tooltip-content");
            if (string.IsNullOrWhiteSpace(raw))
                raw = (await itemDd.InnerTextAsync())?.Trim();
            if (string.IsNullOrWhiteSpace(raw))
                continue;
            var normalized = Regex.Replace(raw.Trim(), @"\s+", " ");
            list.Add(normalized);
        }
        return list;
    }
    private async Task<List<string>> GetDescriptionsAsync()
    {
        var labels = await Cards.EvaluateAllAsync<string[]>(
            "els => els.map(e => e.getAttribute('aria-label') || '').filter(Boolean)"
        );
        var list = new List<string>();
        var rx = new Regex(@"^Product card:\s*(.+?)(?:\.\s*Not selected|\.\s*Selected|$)", RegexOptions.IgnoreCase);
        foreach (var a in labels)
        {
            var t = a.Trim();
            if (string.IsNullOrWhiteSpace(t)) continue;
            var m = rx.Match(t);
            var desc = m.Success ? m.Groups[1].Value.Trim() : t;
            if (!string.IsNullOrWhiteSpace(desc))
                list.Add(desc);
        }
        return list;
    }
    private async Task<List<decimal>> GetPricesAsync()
    {
        var count = await Cards.CountAsync();
        var list = new List<decimal>();
        var moneyRx = new Regex(@"\$\s*(\d+(?:,\d{3})*(?:\.\d{2})?)");
        for (int i = 0; i < count; i++)
        {
            var card = Cards.Nth(i);
            var priceLoc = card.Locator("text=/\\$\\s*\\d+(?:,\\d{3})*(?:\\.\\d{2})?/").First;
            if (await priceLoc.CountAsync() == 0) continue;
            var t = await priceLoc.InnerTextAsync();
            var m = moneyRx.Match(t);
            if (!m.Success) continue;
            var raw = m.Groups[1].Value.Replace(",", "");
            if (decimal.TryParse(raw, NumberStyles.Number, CultureInfo.InvariantCulture, out var v))
                list.Add(v);
        }
        return list;
    }
    private static bool IsSorted<T>(List<T> list, SortDir dir) where T : IComparable<T>
    {
        if (list.Count < 2) return false;
        for (int i = 1; i < list.Count; i++)
        {
            int cmp = list[i].CompareTo(list[i - 1]);
            if (dir == SortDir.Asc && cmp < 0) return false;
            if (dir == SortDir.Desc && cmp > 0) return false;
        }
        return true;
    }
    private static bool IsSortedStrings(List<string> list, SortDir dir)
    {
        if (list.Count < 2) return false;
        for (int i = 1; i < list.Count; i++)
        {
            int cmp = string.Compare(list[i], list[i - 1], StringComparison.OrdinalIgnoreCase);
            if (dir == SortDir.Asc && cmp < 0) return false;
            if (dir == SortDir.Desc && cmp > 0) return false;
        }
        return true;
    }


    
}
