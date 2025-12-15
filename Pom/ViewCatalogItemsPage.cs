using System;
using Microsoft.Playwright;
using SpecFlowProject.BusinessObjects;
using System.Globalization;
using System.Collections;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using ClosedXML.Excel;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
//using SpecFlowProject.Utils;
using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using System.Linq.Expressions;
using static NPOI.HSSF.Util.HSSFColor;
using TechTalk.SpecFlow.Infrastructure;
using System.Reflection;


namespace SpecFlowProject.Pom;

public class ViewCatalogItemsPage: Base
{
    protected ILocator _marketPlaceLink => Page.Locator("h2:has-text('Marketplace')").Nth(0);
    private ILocator _AllSuppliers => Page.Locator(".nav-supplier-category ul li:nth-child(1)");
    private ILocator _Onlinesupplierbtn => Page.Locator("button:has-text('Online Suppliers')");
    private ILocator _Selectcatalog => Page.Locator("a[href='/Buyer/Catalog/ProductList?catalogId=4525797765']");
    private ILocator _AllCheckbox => Page.FrameLocator("#v4Container").Locator(".k-grid-header-wrap tr th:nth-child(1) input");
    private ILocator _selectFolderModal => Page.FrameLocator("#v4Container").Locator("div:has-text('Select a Folder')").First;
    private ILocator _radiobtninselectafoldermodal => Page.FrameLocator("#v4Container").Locator("div.flex.items-center.mb-1:has(input[type='radio'])");
    private ILocator _Addbtn => Page.FrameLocator("#v4Container").Locator(".px-2.py-2.flex.justify-start.rounded-b-md button");
    private ILocator _Staricon => Page.FrameLocator("#v4Container").Locator(".k-widget.k-grid.product-list-view table tbody tr:nth-child(1) td:nth-child(3) div img");
    private ILocator _AddtoCartbtn => Page.FrameLocator("#v4Container").Locator(".flex.items-center.justify-between.w-full div:nth-child(3) button:nth-child(1)");
    private ILocator _Toastermessageforaddtocart => Page.FrameLocator("#v4Container").Locator("div:has-text('Added 100 item(s) to cart successfully.')").Nth(0);
    private ILocator _Descriptionbtn => Page.FrameLocator("#v4Container").Locator("table tbody tr:nth-child(1) td:nth-child(6) button");
    private ILocator _Xicon => Page.FrameLocator("#v4Container").Locator(".slide-pane__content button svg");
    private ILocator itemCells => Page.FrameLocator("#v4Container").Locator(".k-grid-container table tbody tr td:nth-child(4)");
    private ILocator filterInput => Page.FrameLocator("#v4Container").Locator(".k-form-field.flex.flex-row.space-x-2 span input");
    private ILocator firstRowItemCell => Page.FrameLocator("#v4Container").Locator(".k-grid-container table tbody tr:nth-child(1) td:nth-child(4)");
    private ILocator _AddtoFavoritesbtn => Page.FrameLocator("#v4Container").Locator("button:has-text('Add to Favorites')");
    private ILocator _favoritesProductsbtn => Page.Locator("h2:has-text('Favorite Products')");

    public ViewCatalogItemsPage(IPage page) : base(page)
    {
        
    }
    private string? _selectedFolderName;
    private List<string> _selectedItemNumbers = new();
    public async Task Selectedhostedcatalog()
    {
        await _marketPlaceLink.ClickAsync();
        await _AllSuppliers.ClickAsync();
        await _Onlinesupplierbtn.ClickAsync();
        await _Selectcatalog.ClickAsync();
    }
    public async Task VerifyTitle(string name,bool forceElse = false)
        {
            if(!forceElse && name.IndexOf("Period")!=-1){
                await Assertions.Expect(Page.FrameLocator("#v4Container").Locator("table thead tr th .text-center:has-text('"+name+"')").Nth(0)).ToBeVisibleAsync();       
            }else{
                await Assertions.Expect(Page.FrameLocator("#v4Container").Locator("span[class='k-column-title']").GetByText(name, new() { Exact = true }).Nth(0)).ToBeVisibleAsync();
            }
        }
    public async Task VerifyDataGrid(string column)
    {
        await this.VerifyTitle(column);
    }
    public async Task<List<string>> Checkboxbtn()
    {
        var frame = Page.FrameLocator("#v4Container");
        var rows = frame.Locator(".k-grid-container tbody[role='presentation'] tr.k-master-row");
        await rows.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int rowCount = await rows.CountAsync();
        if (rowCount == 0) return new List<string>();
        var rng = new Random();
        int toPick = rng.Next(1, Math.Min(5, rowCount) + 1);
        var picked = Enumerable.Range(0, rowCount).OrderBy(_ => rng.Next()).Take(toPick).ToList();
        int itemNumberColumnIndex = 4;
        var selectedItemNumbers = new List<string>();
        foreach (var idx in picked)
        {
            var row = rows.Nth(idx);
            await row.ScrollIntoViewIfNeededAsync();
            var checkboxInput = row.Locator("td:nth-child(1) input[type='checkbox']");
            var checkboxUi = row.Locator("td:nth-child(1) label, td:nth-child(1) .k-checkbox-label, td:nth-child(1)");
            if (!await checkboxInput.IsCheckedAsync())
            {
                await checkboxUi.First.ClickAsync();
                await Page.WaitForTimeoutAsync(300);
                var freshCheckbox = row.Locator("td:nth-child(1) input[type='checkbox']");
                if (!await freshCheckbox.IsCheckedAsync())
                await freshCheckbox.CheckAsync();
            }
            var itemNo = (await row.Locator($"td:nth-child({itemNumberColumnIndex})").InnerTextAsync()).Trim();
            selectedItemNumbers.Add(itemNo);
            //Console.WriteLine($"Clicked row index {idx}, Item # = {itemNo}");
            }
        return selectedItemNumbers;
    }
    
    public async Task<string> Addtofavorites()
    {
        await _AddtoFavoritesbtn.ClickAsync();
        await _selectFolderModal.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int count = await _radiobtninselectafoldermodal.CountAsync();
        if (count == 0)
            throw new Exception("No folder radio options found in Select a Folder modal.");
        var rng = new Random();
        int idx = rng.Next(0, count);
        var row = _radiobtninselectafoldermodal.Nth(idx);
        var label = row.Locator("label").First;
        string folderName = (await label.InnerTextAsync()).Trim();
        var radio = row.Locator("input[type='radio']").First;
        await radio.ScrollIntoViewIfNeededAsync();
        await radio.EvaluateAsync("el => el.click()");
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
        await _favoritesProductsbtn.ClickAsync();        
        var folder = Page.GetByText(_selectedFolderName, new() { Exact = true });
        await folder.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await folder.ClickAsync();
        Console.WriteLine($"Clicked folder in Favorite Products: {_selectedFolderName}");
    }
    public async Task AddtoCart()
    {
        await _AddtoCartbtn.ClickAsync();
        await Assertions.Expect(_Toastermessageforaddtocart).ToContainTextAsync("Added 100 item(s) to cart successfully.");        
    }
    public async Task DescriptionLinkBtn()
    {
        var grid = Page.FrameLocator("#v4Container").Locator(".k-widget.k-grid.product-list-view");
        await grid.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var descButtons = grid.Locator("tbody tr td:nth-child(6) button");
        await descButtons.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int count = await descButtons.CountAsync();
        int index = Random.Shared.Next(count);
        var btn = descButtons.Nth(index);
        await btn.ScrollIntoViewIfNeededAsync();
        await btn.ClickAsync();
        await _Xicon.ClickAsync();
    }
    public async Task SelectedCatalog()
    {
        var openDropdown = Page.FrameLocator("#v4Container").Locator(".relative.catalog-tree-view-dropdown span:nth-child(2)");
        await openDropdown.ClickAsync();
        var popupInFrame = Page.FrameLocator("#v4Container").Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
        var popupInPage = Page.Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
        ILocator popup;
        try
        {
            await popupInFrame.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
            popup = popupInFrame;
        }
        catch
        {
            await popupInPage.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            popup = popupInPage;
        }
        var leafTexts = popup.Locator("span.k-treeview-leaf-text");
        await leafTexts.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int total = await leafTexts.CountAsync();
        if (total == 0) throw new Exception("Treeview opened but no items found.");
        var candidateIndexes = new List<int>();
        for (int i = 0; i < total; i++)
        {
            var el = leafTexts.Nth(i);
            var text = (await el.InnerTextAsync()).Trim();
            if (string.IsNullOrWhiteSpace(text)) continue;
            if (text.Equals("HOSTED CATALOGS", StringComparison.OrdinalIgnoreCase)) continue;
            if (await el.IsVisibleAsync())candidateIndexes.Add(i);
        }
            if (candidateIndexes.Count == 0)
            throw new Exception("No selectable catalogs found (only header/hidden items detected).");
        var rnd = new Random();
        int pick = candidateIndexes[rnd.Next(candidateIndexes.Count)];
        var chosen = leafTexts.Nth(pick);
        string catalogName = (await chosen.InnerTextAsync()).Trim();
        await chosen.ScrollIntoViewIfNeededAsync();
        await chosen.ClickAsync();
    }
    public async Task<string> Filterbytext()
    {
        await itemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });

        int count = await itemCells.CountAsync();
        if (count == 0) 
        throw 
        new Exception("No Item # cells found in the grid.");
        int index = new Random().Next(count);
        string itemNo = (await itemCells.Nth(index).InnerTextAsync()).Trim();

        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Selected Item # is empty.");
        await filterInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await filterInput.FillAsync(itemNo);
        await filterInput.PressAsync("Enter");
        await Page.WaitForTimeoutAsync(800);

        await firstRowItemCell.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        string filteredItem = (await firstRowItemCell.InnerTextAsync()).Trim();

        if (!filteredItem.Contains(itemNo, StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Filter validation failed. Expected Item # '{itemNo}', but first row shows '{filteredItem}'.");

        return itemNo;
    }
}

    