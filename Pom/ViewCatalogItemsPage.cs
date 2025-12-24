using System;
using Microsoft.Playwright;
using NUnit.Framework;
using SpecFlowProject.BusinessObjects;
using System.Globalization;
using System.Collections;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static Microsoft.Playwright.Assertions;
using ClosedXML.Excel;
using NPOI.SS.UserModel;
using NPOI.HSSF.UserModel;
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
    private ILocator _Offlinesupplierbtn => Page.Locator(".left-title button:nth-child(3)");
    private ILocator _Selectcatalog => Page.Locator("#main-catalogs-section > div.catalog-display > div:nth-child(1) > a");
    private ILocator _Offlinecatalog => Page.Locator("a[href='/Buyer/Catalog/ProductList?catalogId=1742209193']");
    private ILocator _selectFolderModal => Page.FrameLocator("#v4Container").Locator("div:has-text('Select a Folder')").First;
    private ILocator _radiobtninselectafoldermodal => Page.FrameLocator("#v4Container").Locator("div.flex.items-center.mb-1:has(input[type='radio'])");
    private ILocator _Addbtn => Page.FrameLocator("#v4Container").Locator(".px-2.py-2.flex.justify-start.rounded-b-md button");
    private ILocator _AddtoCartbtn => Page.FrameLocator("#v4Container").Locator("button:has-text('Add to Cart')");
    private ILocator _Xicon => Page.FrameLocator("#v4Container").Locator(".slide-pane__content button svg");
    private ILocator itemCells => Page.FrameLocator("#v4Container").Locator(".k-grid-container table tbody tr td:nth-child(4)");
    private ILocator filterInput => Page.FrameLocator("#v4Container").Locator(".k-form-field.flex.flex-row.space-x-2 span input");
    private ILocator firstRowItemCell => Page.FrameLocator("#v4Container").Locator(".k-grid-container table tbody tr:nth-child(1) td:nth-child(4)");
    private ILocator _AddtoFavoritesbtn => Page.FrameLocator("#v4Container").Locator("button:has-text('Add to Favorites')");
    private ILocator _favoritesProductsbtn => Page.Locator("h2:has-text('Favorite Products')");
    private ILocator _CartItems => Page.Locator(".cartItems");
    private ILocator _Xbtn => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.helpDialog.ui-draggable.ui-resizable.ui-dialog-buttons a");
    private ILocator AddQtybtn => Page.FrameLocator("#v4Container").Locator(" .slide-pane__content button:nth-child(3)");
    private ILocator _AddtoFavoritesbtnindescription => Page.FrameLocator("#v4Container").Locator(".slide-pane__content div:nth-child(2) div:nth-child(3) button:nth-child(1)");
    private ILocator _itemNumberInDesc =>Page.FrameLocator("#v4Container").Locator("div:nth-child(1) > div > div:nth-child(2) > span.text-black");
    private ILocator _AddtoCarticon => Page.FrameLocator("#v4Container").Locator(".slide-pane__content div:nth-child(2) div div div:nth-child(2) div:nth-child(2) div:nth-child(2) div:nth-child(1)");
    private ILocator _Pictureviewbtn => Page.FrameLocator("#v4Container").Locator(".k-tabstrip.k-tabstrip-top ul li:nth-child(2)");
    private ILocator _Editbtn => Page.FrameLocator("#v4Container").Locator(" div.flex.items-center.gap-2.mt-2.flex-wrap  > div > button > span");
    private ILocator Description => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(1) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator Price => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(2) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator Upc => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(1) div:nth-child(2) span:nth-child(1) input:nth-child(1)");
    private ILocator MfgName => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(1) div:nth-child(3) span:nth-child(1) input:nth-child(1)");
    private ILocator BrandName => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(1) div:nth-child(4) span:nth-child(1) input:nth-child(1)");
    private ILocator CasePack => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(1) div:nth-child(5) span:nth-child(1) input:nth-child(1)");
    private ILocator UNSPSC => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(2) div:nth-child(2) span:nth-child(1) input:nth-child(1)");
    private ILocator MfgNumber => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(2) div:nth-child(3) span:nth-child(1) input:nth-child(1)");
    private ILocator Weight => Page.FrameLocator("#v4Container").Locator(".grid.grid div:nth-child(2) div:nth-child(5) span:nth-child(1) input:nth-child(1)");
    private ILocator UomDropdown => Page.FrameLocator("#v4Container").Locator("#uom");
    private ILocator UomItems => Page.FrameLocator("#v4Container").Locator(".k-list ul li:nth-child(1)");
    private ILocator Savebtn => Page.FrameLocator("#v4Container").Locator(".slide-pane__content div button:nth-child(1)");
    private ILocator InfoDescription => Page.FrameLocator("#v4Container").Locator(".flex.flex-col div h2");
    private ILocator InfoPrice => Page.FrameLocator("#v4Container").Locator(".flex.flex-col div p");
    private ILocator InfoUPC => Page.FrameLocator("#v4Container").Locator("div:nth-child(1) > div > div:nth-child(6) > span:nth-child(2)");
    private ILocator InfoUNSPSC => Page.FrameLocator("#v4Container").Locator("div:nth-child(1) > div > div:nth-child(7) > span:nth-child(2)");
    private ILocator InfoMfgName => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div:nth-child(1) > span:nth-child(2)");
    private ILocator InfoMfgNumber => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div:nth-child(2) > span:nth-child(2)");
    private ILocator InfoBrandName => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div:nth-child(3) > span:nth-child(2)");
    private ILocator InfoUom => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div:nth-child(7) > span:nth-child(2)");
    private ILocator InfoCasePackUnits => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div:nth-child(8) > span:nth-child(2)");
    private ILocator GridBrandName => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(5)");
    private ILocator GridDescription => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(6)");
    private ILocator GridUom => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(8)");
    private ILocator GridCasePack => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(9)");
    private ILocator GridMfgNumber => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(10)");
    private ILocator GridPrice => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(11)");
    private ILocator GridWeight => Page.FrameLocator("#v4Container").Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(12)");
    private ILocator openDropdownLocator => Page.FrameLocator("#v4Container").Locator(".relative.catalog-tree-view-dropdown span:nth-child(2)");
    private ILocator popupInFrameLocator => Page.FrameLocator("#v4Container").Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
    private ILocator popupInPageLocator => Page.Locator("div.k-popup.k-group.k-reset.k-list-container:visible");
    private ILocator favItemCells => Page.Locator("table#favoriteSummaryGrid td[aria-describedby='favoriteSummaryGrid_ItemNum']");
    private ILocator grid => Page.FrameLocator("#v4Container").Locator(".k-widget.k-grid.product-list-view");
    private ILocator descButtons => grid.Locator("tbody tr td:nth-child(6) button");
    private ILocator modal => Page.FrameLocator("#v4Container").Locator("div.k-popup:has-text('Select a Folder')").First;
    private ILocator rows => modal.Locator("div.flex.items-center.mb-1:has(input[type='radio'])");
    private ILocator cartItemCells => Page.Locator(".itemNumber span");
    private ILocator cards => Page.FrameLocator("#v4Container").Locator("article[id^='product-card-']");
    private ILocator buttons => Page.FrameLocator("#v4Container").Locator("article[id^='product-card-'] button:has-text('View Info')");
    private ILocator AllDropdown => Page.FrameLocator("#v4Container").Locator("#catalog-category-dropdown > button > span");
    private ILocator ContractedItem => Page.FrameLocator("#v4Container").GetByRole(AriaRole.Option, new() { Name = "Only Contracted Items" });
    private ILocator noItemsMsg => Page.FrameLocator("#v4Container").GetByText("No items to display", new() { Exact = true }).First;
    private ILocator FilterIcon(int colIndex) => Page.FrameLocator("#v4Container").Locator($".k-grid-header-wrap table thead tr:nth-child(1) th:nth-child({colIndex}) span div span");
    private ILocator FilterInputSearch => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container input");
    private ILocator PopupFilterButton => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div button:nth-child(2)");
    private ILocator ColumnCells(int colIndex) => Page.FrameLocator("#v4Container").Locator($"div.k-grid-container > div > div:nth-child(1) > table > tbody > tr > td:nth-child({colIndex})");
    private ILocator PopupClearButton => Page.FrameLocator("#v4Container").Locator("button:has-text('Clear Filters')");
    private ILocator GridRows => Page.FrameLocator("#v4Container").Locator(".k-grid-content tbody tr");
    private ILocator ContractedIconAnyRow => Page.FrameLocator("#v4Container").Locator(".k-grid-content tbody [data-tooltip-content='Contracted Items']").First;
    private ILocator _ManageFolders => Page.Locator("a:has-text('Manage Folders')");
    private ILocator _OwnedFolderName => Page.Locator("#favoriteFolderSelectCopy li:has-text('Owned Folder')");
    private ILocator _ownGLCode => Page.Locator("#favoriteFolderSelectGLCode li");
    private ILocator _NewFolder => Page.Locator("#newButton");
    private ILocator _FolderName => Page.Locator("#favMaintName");
    private ILocator _SelectGLCode => Page.Locator("#favoriteFolderSelectGLCode li:nth-child(1)");
    private ILocator _SaveFolder => Page.Locator("#saveButton");
    private ILocator ClosebtninImage => Page.FrameLocator("#v4Container").Locator(".flex-grow.flex.justify-end button");
    private ILocator panel => Page.FrameLocator("#v4Container").Locator(".slide-pane__content:has-text('Item Information')");
    private ILocator noImageMsg => panel.Locator("text=/No\\s*Image\\s*Available/i");
    private ILocator itemImagePanel => Page.FrameLocator("#v4Container").Locator(".slide-pane__content:has-text('Item Image')");
    private ILocator AttributeFilterButton => Page.FrameLocator("#v4Container").Locator("table > thead > tr > th:nth-child(3) > span.k-cell-inner > div > span");
    private ILocator SelectAllCheckbox => Page.FrameLocator("#v4Container").Locator(" .k-filter-menu-container div:nth-child(1) div:nth-child(1) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator ContractedItemsFilter => Page.FrameLocator("#v4Container").Locator(" .k-filter-menu-container div:nth-child(1) div:nth-child(2) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator Applybtn => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) button:nth-child(1)");
    private ILocator OfflineSupplierItemFilter => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) div:nth-child(3) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator InFavoriteFolderFilter => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) div:nth-child(4) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator SpecialOrderFilter => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) div:nth-child(5) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator PictureAvailableFilter => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) div:nth-child(6) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator CompanySpecifiedFilter => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container div:nth-child(1) div:nth-child(7) div:nth-child(1) span:nth-child(1) input:nth-child(1)");
    private ILocator SortByDropdown => Page.FrameLocator("#v4Container").Locator("#sort-by-dropdown").First;
    private ILocator Itemnumberdescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(2)");
    private ILocator Itemnumberascending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(1)");
    private ILocator DescriptionAscending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(3)");
    private ILocator DescriptionDescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(4)");
    private ILocator PriceAscending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(5)");
    private ILocator PriceDescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(6)");
    private ILocator SortListBox => Page.FrameLocator("iframe#v4Container").Locator("ul[role='listbox']").First;
    private ILocator Cards => Page.FrameLocator("iframe#v4Container").Locator("article[id^='product-card-']");

    public ViewCatalogItemsPage(IPage page) : base(page)
    {
        
    }
    private string? _selectedFolderName;
    private string? _selectedItemNumberFromDesc;
    private List<string> _selectedItemNumbers = new();
    private ILocator? _lastSelectedAttributeFilter;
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
            Console.WriteLine($"Clicked row index {idx}, Item # = {itemNo}");
            }
            _selectedItemNumbers = selectedItemNumbers;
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
        await Page.WaitForTimeoutAsync(2000);
        await favItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        foreach (var itemNo in _selectedItemNumbers)
        {
            var match = favItemCells.Filter(new() { HasTextString = itemNo });
            await Assertions.Expect(match).ToHaveCountAsync(1);
        }
    }
    public async Task AddtoCartfun()
    {
        await Page.WaitForTimeoutAsync(2000);
        await _AddtoCartbtn.ClickAsync();
        await Page.WaitForTimeoutAsync(2000);
        await Page.ReloadAsync();      
    }
    public async Task DescriptionLinkBtn()
    {
        await grid.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await descButtons.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int count = await descButtons.CountAsync();
        int index = Random.Shared.Next(count);
        var btn = descButtons.Nth(index);
        await btn.ScrollIntoViewIfNeededAsync();
        await btn.ClickAsync();
    }
    public async Task SelectedCatalog()
    {
        await openDropdownLocator.ClickAsync();
        ILocator popup;
        try
        {
            await popupInFrameLocator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
            popup = popupInFrameLocator;
        }
        catch
        {
            await popupInPageLocator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10000 });
            popup = popupInPageLocator;
        }

        var hostedGroup = popup.Locator(".k-treeview-item:has(span:has-text('HOSTED CATALOGS'))").First;
        await hostedGroup.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var hostedLeafTexts = hostedGroup.Locator("ul span.k-treeview-leaf-text");
        await hostedLeafTexts.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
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
    }
    public async Task<string> Filterbytext()
    {
        await itemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int count = await itemCells.CountAsync();
        if (count == 0)
        throw
        new Exception("No items to display");
        int index = new Random().Next(count);
        string itemNo = (await itemCells.Nth(index).InnerTextAsync()).Trim();
        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Selected Item # is empty.");
        await filterInput.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await filterInput.FillAsync(itemNo);
        await Page.WaitForTimeoutAsync(1500);
        await firstRowItemCell.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        string filteredItem = (await firstRowItemCell.InnerTextAsync()).Trim();
        if (!filteredItem.Contains(itemNo, StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Filter validation failed. Expected Item # '{itemNo}', but first row shows '{filteredItem}'.");
        await PopupClearButton.ClickAsync();   
        await Page.WaitForTimeoutAsync(2000); 
        return itemNo;
    }
    public async Task Validateitemsinaddtocart()
    {
        await _CartItems.ClickAsync();
        await _Xbtn.ClickAsync();
        if (_selectedItemNumbers == null || _selectedItemNumbers.Count == 0)
        throw new Exception("No selected items stored. Call Checkboxbtn() first.");
        await cartItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        foreach (var itemNo in _selectedItemNumbers)
        {
            var match = cartItemCells.Filter(new() { HasTextString = itemNo });
            await Assertions.Expect(match).ToHaveCountAsync(1);
        }
    }
    public async Task<(string FolderName, string ItemNo)> Addtofavoritesbtnindesc()
    {
        await AddQtybtn.ClickAsync();
        await _itemNumberInDesc.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        string itemNo = (await _itemNumberInDesc.InnerTextAsync()).Trim();
        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Item # in description is empty.");
        _selectedItemNumberFromDesc = itemNo;
        await _AddtoFavoritesbtnindescription.ClickAsync();
        await modal.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int count = await rows.CountAsync();
        if (count == 0) throw new Exception("No folder options found.");
        int idx = Random.Shared.Next(count);
        var row = rows.Nth(idx);
        string folderName = (await row.Locator("label").First.InnerTextAsync()).Trim();
        var radio = row.Locator("input[type='radio']").First;
        await radio.EvaluateAsync("el => el.click()");
        if (!await radio.IsCheckedAsync())
            throw new Exception($"Radio did not get selected for folder: {folderName}");
        var addBtn = modal.GetByRole(AriaRole.Button, new() { Name = "Add" });
        await Assertions.Expect(addBtn).ToBeEnabledAsync();
        await addBtn.ClickAsync();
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
        await folderLink.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await folderLink.First.ClickAsync();
        Console.WriteLine($"Clicked favorite folder: {_selectedFolderName}");
        await favItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var match = favItemCells.Filter(new() { HasTextString = _selectedItemNumberFromDesc });
        await Assertions.Expect(match).ToHaveCountAsync(1);
    }
    public async Task Addtocartbtnindescription()
    {
        await AddQtybtn.ClickAsync();
        Thread.Sleep(5000);
        await _AddtoCarticon.ClickAsync();
        await _itemNumberInDesc.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        string itemNo = (await _itemNumberInDesc.InnerTextAsync()).Trim();
        if (string.IsNullOrWhiteSpace(itemNo))
            throw new Exception("Item # in description is empty.");
        _selectedItemNumberFromDesc = itemNo;
        await _Xicon.ClickAsync();
        Thread.Sleep(5000);
        await Page.ReloadAsync();
    }
    public async Task CartItemsValidation()
    {
        await _CartItems.ClickAsync();
        await _Xbtn.ClickAsync();
        if (string.IsNullOrWhiteSpace(_selectedItemNumberFromDesc))
        throw new Exception("Item # not stored. Call Addtocartbtnindescription() first.");
        await cartItemCells.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var match = cartItemCells.Filter(new() { HasTextString = _selectedItemNumberFromDesc });
        await Assertions.Expect(match).ToHaveCountAsync(1);
    }   
    public async Task Pictureviewtab()
    {
        await _Pictureviewbtn.ClickAsync();
    }
    public async Task Selectcheckboxinpictureview()
    {
        await cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        int cardCount = await cards.CountAsync();
        if (cardCount == 0)
            throw new Exception("No product cards found in Picture View.");
        int idx = Random.Shared.Next(cardCount);
        var card = cards.Nth(idx);
        var checkbox = card.Locator("input[type='checkbox']").First;
        await checkbox.ScrollIntoViewIfNeededAsync();
        await checkbox.EvaluateAsync("el => el.click()");
        if (!await checkbox.IsCheckedAsync())
            throw new Exception($"Checkbox was not selected for card index {idx}.");
        string cardId = await card.GetAttributeAsync("id") ?? throw new Exception("Card id not found.");
        string itemNo = cardId.StartsWith("product-card-")
                        ? cardId.Substring("product-card-".Length): cardId;

            _selectedItemNumbers = new List<string> { itemNo };
    }
    public async Task ViewInfobtn()
    {
        await buttons.First.WaitForAsync(new() { State = WaitForSelectorState.Attached });
        int count = await buttons.CountAsync();
        if (count == 0)
            throw new Exception("No 'View Info' buttons found. (Check selector / ensure Picture View loaded)");
            int idx = Random.Shared.Next(count);
            var btn = buttons.Nth(idx);
            await btn.ScrollIntoViewIfNeededAsync();
            await btn.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await btn.ClickAsync();
    }
    public async Task OfflineSuppliers()
    {
        await _marketPlaceLink.ClickAsync();
        await _AllSuppliers.ClickAsync();
        await _Offlinesupplierbtn.ClickAsync();
        await _Offlinecatalog.ClickAsync();
        await WaitUntilLoaderHidden();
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
            await Page.WaitForTimeoutAsync(500);
            await Price.FillAsync(values.Price);
            await Page.WaitForTimeoutAsync(500);
            await Upc.FillAsync(values.UPC);
            await Page.WaitForTimeoutAsync(500);
            await MfgName.FillAsync(values.MfgName);
            await Page.WaitForTimeoutAsync(500);
            await BrandName.FillAsync(values.BrandName);
            await Page.WaitForTimeoutAsync(500);
            await CasePack.FillAsync(values.CasePackUnits);
            await Page.WaitForTimeoutAsync(500);
            await UNSPSC.FillAsync(values.UNSPSC);
            await Page.WaitForTimeoutAsync(500);
            await MfgNumber.FillAsync(values.MfgNumber);
            await Page.WaitForTimeoutAsync(500);
            await Weight.FillAsync(values.Weight);
            await Page.WaitForTimeoutAsync(500);
            values.UOM = await SelectRandomUomAsync();
            return values;
    }
    private static string RandomAlphaNumeric(int maxLen)
    {
            int len = System.Random.Shared.Next(1, maxLen + 1);
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Range(0, len).Select(_ => chars[System.Random.Shared.Next(chars.Length)]).ToArray());
    }

    private static string RandomDigits(int maxLen)
    {
            int len = System.Random.Shared.Next(1, maxLen + 1);
            const string digits = "0123456789";
            return new string(Enumerable.Range(0, len).Select(_ => digits[System.Random.Shared.Next(digits.Length)]).ToArray());
    }
    private static string NormalizePrice(string raw)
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
    private async Task<string> SelectRandomUomAsync()
    {
        await UomDropdown.ClickAsync();
        await UomItems.First.WaitForAsync(new() { State = WaitForSelectorState.Visible });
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
    public async Task ValidateValuesinItemInformation(CommonContext expected)
    {
        await Expect(InfoDescription).ToHaveTextAsync(new Regex(Regex.Escape(expected.Description)),new() { Timeout = 30000 });
        var actualDescription = (await InfoDescription.InnerTextAsync()).Trim();
        var actualPrice = NormalizePrice(await InfoPrice.InnerTextAsync());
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
    public async Task Validatevaluesinlistview(CommonContext expected)
    {
        await filterInput.ClickAsync();
        await filterInput.FillAsync(expected.Description);
        await Expect(GridDescription).ToHaveTextAsync(new Regex(Regex.Escape(expected.Description)),new() { Timeout = 30000 });
        var actualBrand = (await GridBrandName.InnerTextAsync()).Trim();
        var actualDesc = (await GridDescription.InnerTextAsync()).Trim();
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
    public async Task ValidateOnlyContractedItems()
    {
        await AllDropdown.ClickAsync();
        await ContractedItem.ClickAsync();
        await Page.WaitForTimeoutAsync(2000);
        bool noItemsVisible = await WaitVisibleAsync(noItemsMsg, 8000);    
        if (noItemsVisible)
        {
            // No contracted items case
            await Assertions.Expect(noItemsMsg).ToBeVisibleAsync();
            await Assertions.Expect(noItemsMsg).ToContainTextAsync("No items to display");
            return;
        }
        bool iconVisible = await WaitVisibleAsync(ContractedIconAnyRow, 8000);
        Assert.That(iconVisible, Is.True,
            "Expected contracted items icon to be visible, but neither contracted icon nor 'No items to display' appeared.");
        int rowCount = await GridRows.CountAsync();    
        Assert.That(rowCount, Is.GreaterThan(0), "Grid has no rows, but 'No items to display' was not shown.");

        for (int i = 0; i < rowCount; i++)
        {
            var iconInRow = GridRows.Nth(i).Locator("[data-tooltip-content='Contracted Items']");
            await Assertions.Expect(iconInRow).ToBeVisibleAsync();
            await iconInRow.HoverAsync();
            await Assertions.Expect(iconInRow).ToHaveAttributeAsync("data-tooltip-content", "Contracted Items");
        }
    }
    private static async Task<bool> WaitVisibleAsync(ILocator locator, int timeoutMs = 8000)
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
    public async Task ValidateColumnFilterAsync(int colIndex, string columnName)
    {
        await WaitUntilLoaderHidden();
        var colCells = ColumnCells(colIndex);
        var filterIcon = FilterIcon(colIndex);
        await colCells.First.WaitForAsync();
        var values = (await colCells.AllInnerTextsAsync())
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Distinct()
            .ToList();
        Assert.That(values.Count, Is.GreaterThan(0), $"No values found in column: {columnName}");
        var rnd = new Random();
        var selectedValue = values[rnd.Next(values.Count)];
        Console.WriteLine($"[{columnName}] Selected: {selectedValue}");
        await filterIcon.ClickAsync(new() { Force = true });
        await FilterInputSearch.FillAsync(selectedValue);
        await PopupFilterButton.ClickAsync();
        await Page.WaitForTimeoutAsync(1000);
        await colCells.Filter(new() { HasTextString = selectedValue }).First.WaitForAsync();
        var filteredValues = (await colCells.AllInnerTextsAsync())
            .Select(x => x.Trim())
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .ToList();
        Assert.That(filteredValues.Count, Is.GreaterThan(0), $"No rows shown after applying filter for: {columnName}");
        Assert.That(filteredValues.All(v => v.Contains(selectedValue)),
            $"[{columnName}] Filter validation failed. Expected all values to contain '{selectedValue}'. " +
            $"Actual: {string.Join(", ", filteredValues)}");
        await PopupClearButton.ClickAsync();    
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
        bool isFolderPresent = await _OwnedFolderName.IsVisibleAsync();
        if (isFolderPresent)
        {
            await _OwnedFolderName.ClickAsync();
            try
            {
                await _ownGLCode.First.WaitForAsync(new LocatorWaitForOptions 
                { 
                    State = WaitForSelectorState.Visible, 
                    Timeout = 30000 
                });
                commonContext.OwnedGLCode = await _ownGLCode.First.TextContentAsync();
                commonContext.OwnedGLCode = ExtractGLCode(commonContext.OwnedGLCode);
                commonContext.OwnedGLCode = NormalizeGLCode(commonContext.OwnedGLCode);
                Console.WriteLine($"GL Code: {commonContext.OwnedGLCode}");
            }
            catch (TimeoutException)
            {
                Console.WriteLine("Warning: GL Code elements not found, using default value");
                commonContext.OwnedGLCode = "DEFAULT-GL";
            }
        }
        else
        {
            await _NewFolder.ClickAsync();
            await _FolderName.FillAsync(commonContext.OwnedFolderName);
            await _SelectGLCode.ClickAsync();
            await _SaveFolder.ClickAsync();
            try
            {
                await _ownGLCode.First.WaitForAsync(new LocatorWaitForOptions 
                { 
                    State = WaitForSelectorState.Visible, 
                    Timeout = 30000 
                });
                commonContext.OwnedGLCode = await _ownGLCode.First.TextContentAsync();
                commonContext.OwnedGLCode = ExtractGLCode(commonContext.OwnedGLCode);
                commonContext.OwnedGLCode = NormalizeGLCode(commonContext.OwnedGLCode);
                Console.WriteLine($"GL Code: {commonContext.OwnedGLCode}");
            }
            catch (TimeoutException)
            {
                Console.WriteLine("Warning: GL Code elements not found after creating folder, using default value");
                commonContext.OwnedGLCode = "DEFAULT-GL";
            }
        }
    }
    private static string NormalizeGLCode(string glCode)
    {
        return glCode
        .Replace(".", "") 
        .Replace(" ", "") 
        .Trim();          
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
    public async Task ItemImagepanel()
    {
        await panel.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var imgInPanel = panel.Locator("img").First;
        var noImageText = panel.Locator("text=/No\\s*Image\\s*Available/i");
        await Page.WaitForTimeoutAsync(500); 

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
        await imgInPanel.ClickAsync(new() { Timeout = 10_000 });
        await itemImagePanel.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await Expect(ClosebtninImage).ToBeVisibleAsync();
        await ClosebtninImage.ClickAsync(new() { Timeout = 10_000 });
        await itemImagePanel.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }
    private async Task<string> WaitForNoImageOrAnyImgAsync(int timeoutMs)
    {
        var start = DateTime.UtcNow;
        while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
        {        
            if (await noImageMsg.IsVisibleAsync())
                return "NO_IMAGE";
            if (await panel.Locator("img").CountAsync() > 0)
                return "HAS_IMG";
            await Task.Delay(250);
        }
        return "TIMEOUT";
    }
    private async Task WaitForOverlayToClearAsync()
    {
        await Page.WaitForFunctionAsync(@"() => { const el = document.querySelector('.slide-pane__overlay');
                                        if (!el) return true;
                                        const s = getComputedStyle(el);
                                        return s.display === 'none' || s.visibility === 'hidden' || s.pointerEvents === 'none' || s.opacity === '0';}");
    }   
    public async Task ApplyAttributeFilterAndValidateAsync(ILocator filterCheckbox, string expectedTooltipText)
    {
        await AttributeFilterButton.ClickAsync();
        if (await SelectAllCheckbox.IsCheckedAsync())
            await SelectAllCheckbox.UncheckAsync();
        if (_lastSelectedAttributeFilter != null)
        {
            try
            {
                if (await _lastSelectedAttributeFilter.IsCheckedAsync())
                    await _lastSelectedAttributeFilter.UncheckAsync();
            }
            catch
            {
                
            }
        }
        if (!await filterCheckbox.IsCheckedAsync())
            await filterCheckbox.CheckAsync();
        _lastSelectedAttributeFilter = filterCheckbox;
        await Applybtn.ClickAsync();
        bool noItemsVisible = await WaitVisibleAsync(noItemsMsg, 8000);
        if (noItemsVisible)
        {
            await Expect(noItemsMsg).ToBeVisibleAsync();
            await Expect(noItemsMsg).ToContainTextAsync("No items to display");
            return;
        }
        int rowCount = await GridRows.CountAsync();
        Assert.That(rowCount, Is.GreaterThan(0),
            $"Grid has no rows, but 'No items to display' was not shown for filter '{expectedTooltipText}'.");

        for (int i = 0; i < rowCount; i++)
        {
            var row = GridRows.Nth(i);
            var attrCell = row.Locator("td:nth-child(3)");
            var iconInRow = attrCell.Locator($"div[data-tooltip-content='{expectedTooltipText}']").First;
            await Expect(iconInRow).ToBeVisibleAsync();
            await iconInRow.HoverAsync();
            await Expect(iconInRow).ToHaveAttributeAsync("data-tooltip-content", expectedTooltipText);
        }
    }
    public async Task ValidateAllAttributeFiltersAsync()
    {
        await ApplyAttributeFilterAndValidateAsync(ContractedItemsFilter, "Contracted Items");
        await ApplyAttributeFilterAndValidateAsync(OfflineSupplierItemFilter, "Offline Supplier Item");
        await ApplyAttributeFilterAndValidateAsync(InFavoriteFolderFilter, "In Favorite Folder");
        await ApplyAttributeFilterAndValidateAsync(SpecialOrderFilter, "Special Order - Item may incur additional shipping charges");
        await ApplyAttributeFilterAndValidateAsync(PictureAvailableFilter, "Picture Available");
        await ApplyAttributeFilterAndValidateAsync(CompanySpecifiedFilter, "Company Specified");
    }
    public enum SortField { ItemNumber, Description, Price }
    public enum SortDir { Asc, Desc }
    public async Task Sortbyfunctionalityandvalidation()
    {
        await WaitForAnyItemsAsync(timeoutMs: 30000);
        await ApplySortAndValidateAsync(Itemnumberdescending, SortField.ItemNumber, SortDir.Desc);
        await ApplySortAndValidateAsync(Itemnumberascending, SortField.ItemNumber, SortDir.Asc);
        await ApplySortAndValidateAsync(DescriptionAscending, SortField.Description, SortDir.Asc);
        await ApplySortAndValidateAsync(DescriptionDescending, SortField.Description, SortDir.Desc);
        await ApplySortAndValidateAsync(PriceAscending, SortField.Price, SortDir.Asc);
        await ApplySortAndValidateAsync(PriceDescending, SortField.Price, SortDir.Desc);
    }
    private async Task ApplySortAndValidateAsync(ILocator optionToClick, SortField field, SortDir dir)
    {
       
        await SortByDropdown.ClickAsync();
        await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });
        await optionToClick.ClickAsync();
        await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 30000 });
        await WaitUntilSortedAsync(field, dir, timeoutMs: 30000, pollMs: 400);
    }
    private async Task WaitForAnyItemsAsync(int timeoutMs)
    {
        await Cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
    }
    private async Task WaitUntilSortedAsync(SortField field, SortDir dir, int timeoutMs, int pollMs)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        List<int>? lastInts = null;
        List<string>? lastStrings = null;
        List<decimal>? lastPrices = null;
        while (DateTime.UtcNow < deadline)
        {
            bool ok;
            switch (field)
            {
                case SortField.ItemNumber:
                    lastInts = await GetItemNumbersAsync();
                    ok = lastInts.Count > 1 && IsSorted(lastInts, dir);
                    break;
                case SortField.Description:
                    lastStrings = await GetDescriptionsAsync();
                    ok = lastStrings.Count > 1 && IsSortedStrings(lastStrings, dir);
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
 
        if (field == SortField.ItemNumber && lastInts != null)
            Assert.Fail($"Timed out waiting for Item # sorted {dir}. Last seen: {string.Join(", ", lastInts)}");
        if (field == SortField.Description && lastStrings != null)
            Assert.Fail($"Timed out waiting for Description sorted {dir}. Last seen: {string.Join(" | ", lastStrings)}");
        if (field == SortField.Price && lastPrices != null)
            Assert.Fail($"Timed out waiting for Price sorted {dir}. Last seen: {string.Join(", ", lastPrices)}");
        Assert.Fail($"Timed out waiting for {field} sorted {dir}.");
    }
    private async Task<List<int>> GetItemNumbersAsync()
    {
        var ids = await Cards.EvaluateAllAsync<string[]>("els => els.map(e => e.id).filter(Boolean)");
        var rx = new Regex(@"product-card-(\d+)", RegexOptions.IgnoreCase);
        var nums = new List<int>();
        foreach (var id in ids)
        {
            var m = rx.Match(id);
            if (m.Success && int.TryParse(m.Groups[1].Value, out var n))
                nums.Add(n);
        }
        return nums;
    }
    private async Task<List<string>> GetDescriptionsAsync()
    {
        var count = await Cards.CountAsync();
        var list = new List<string>();
        for (int i = 0; i < count; i++)
        {
            var card = Cards.Nth(i);
            var descLoc = card.Locator("p[id$='-description']").First;
            if (await descLoc.CountAsync() == 0) continue;
            var desc = (await descLoc.InnerTextAsync()).Trim();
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





    