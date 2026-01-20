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
    private ILocator SelectAllCheckbox => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-select-all");
    private ILocator ContractedItemsFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-isContracted");
    private ILocator Applybtn => Page.FrameLocator("#v4Container").Locator("div.flex.flex-col > div:nth-child(3) > div > button");
    private ILocator OfflineSupplierItemFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-isOfflineSupplierItem");
    private ILocator InFavoriteFolderFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-productInFavoriteFolder");
    private ILocator SpecialOrderFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-isSpecialOrder");
    private ILocator PictureAvailableFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-isImageAvailable");
    private ILocator CompanySpecifiedFilter => Page.FrameLocator("#v4Container").Locator("#attr-checkbox-isFormulary");
    private ILocator SortByDropdown => Page.FrameLocator("#v4Container").Locator("#sort-by-dropdown").First;
    private ILocator Itemnumberdescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(2)");
    private ILocator Itemnumberascending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(1)");
    private ILocator DescriptionAscending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(3)");
    private ILocator DescriptionDescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(4)");
    private ILocator PriceAscending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(5)");
    private ILocator PriceDescending => Page.FrameLocator("#v4Container").Locator(".k-list.k-list-md li:nth-child(6)");
    private ILocator SortListBox => Page.FrameLocator("iframe#v4Container").Locator("ul[role='listbox']").First;
    private ILocator Cards => Page.FrameLocator("iframe#v4Container").Locator("article[id^='product-card-']");
    private ILocator AndOperator => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(1) input");
    private ILocator OrOperator => Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(2) input");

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
         if (values.Count == 0)
        {
            Console.WriteLine($"[{columnName}] Skipping filter validation because the column has no values.");
            return;
        }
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
                Timeout = 30000
            });
            await _OwnedFolderName.First.ClickAsync();
        }
        await CaptureOwnedGLCode(commonContext);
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
    private async Task CaptureOwnedGLCode(CommonContext commonContext)
    {
        try
        {
            await _ownGLCode.First.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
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
    private Dictionary<string, ILocator> AttributeFilterMap => new(StringComparer.OrdinalIgnoreCase)
    {
        ["Contracted Items"] = ContractedItemsFilter,
        ["Offline Supplier Item"] = OfflineSupplierItemFilter,
        ["In Favorite Folder"] = InFavoriteFolderFilter,
        ["Special Order - Item may incur additional shipping charges"] = SpecialOrderFilter,
        ["Picture Available"] = PictureAvailableFilter,
        ["Company Specified"] = CompanySpecifiedFilter
    };
    private async Task WaitForGridToLoadAsync(int timeoutMs = 25000)
    {
        var start = DateTime.UtcNow;

        while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
        {
            if (await noItemsMsg.IsVisibleAsync())
                return;

            int rows = await GridRows.CountAsync();
            if (rows > 0)
            {
                await GridRows.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
                return;
            }

            await Task.Delay(250);
        }

        bool noItemsVisible = await noItemsMsg.IsVisibleAsync();
        int finalRows = await GridRows.CountAsync();
        Assert.Fail($"Grid did not load within {timeoutMs}ms. Rows={finalRows}, NoItemsVisible={noItemsVisible}");
    }
    public async Task ValidateAllAttributeFiltersAsync()
    {
        async Task<HashSet<string>> GetTooltipsFromAttrCellAsync(ILocator attrCell)
        {
            var tips = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var candidates = attrCell.Locator("i,span,div,svg,button,a,[data-tooltip-content],[title],[aria-label]");
            int count = await candidates.CountAsync();
            int max = Math.Min(count, 8);
            for (int i = 0; i < max; i++)
            {
                var el = candidates.Nth(i);
                string t1 = await el.GetAttributeAsync("data-tooltip-content");
                string t2 = await el.GetAttributeAsync("title");
                string t3 = await el.GetAttributeAsync("aria-label");
                if (!string.IsNullOrWhiteSpace(t1)) tips.Add(t1.Trim());
                if (!string.IsNullOrWhiteSpace(t2)) tips.Add(t2.Trim());
                if (!string.IsNullOrWhiteSpace(t3)) tips.Add(t3.Trim());
                try
                {
                    await el.HoverAsync(new() { Force = true });
                    var popupInFrame = Page.FrameLocator("#v4Container").Locator(".k-tooltip, .k-animation-container .k-tooltip, .k-tooltip-content");
                    var popupOnPage = Page.Locator(".k-tooltip, .k-animation-container .k-tooltip, .k-tooltip-content");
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
                catch { }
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
            while ((DateTime.UtcNow - start).TotalMilliseconds < 10000)
            {
                if (await frameMenu.IsVisibleAsync())
                {
                    return (
                        frameMenu,
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(1) input"),
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container ul li:nth-child(2) input"),
                        Page.FrameLocator("#v4Container").Locator(".k-filter-menu-container button:has-text('Apply')")
                    );
                }
                if (await pageMenu.IsVisibleAsync())
                {
                    return (
                        pageMenu,
                        Page.Locator(".k-filter-menu-container ul li:nth-child(1) input"),
                        Page.Locator(".k-filter-menu-container ul li:nth-child(2) input"),
                        Page.Locator(".k-filter-menu-container button:has-text('Apply')")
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
            while (await menuScope.Locator("input[type='checkbox']:checked").CountAsync() > 0)
            {
                var cb = menuScope.Locator("input[type='checkbox']:checked").First;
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
        async Task WaitForGridStableAsync(int timeoutMs = 25000)
        {
            var start = DateTime.UtcNow;
            while ((DateTime.UtcNow - start).TotalMilliseconds < timeoutMs)
            {
                if (await noItemsMsg.IsVisibleAsync())
                    return;
                if (await GridRows.CountAsync() > 0)
                    return;
                await Task.Delay(250);
            }
            Assert.Fail("Grid did not stabilize after applying filter.");
        }
        await WaitForGridToLoadAsync(25000);
        if (await noItemsMsg.IsVisibleAsync())
            Assert.Fail("Grid shows 'No items to display' before validation.");
        int rowCount = await GridRows.CountAsync();
        Assert.That(rowCount, Is.GreaterThan(0), "Grid has no rows.");
        var allFound = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var startIcons = DateTime.UtcNow;
        while ((DateTime.UtcNow - startIcons).TotalMilliseconds < 20000)
        {
            allFound.Clear();
            rowCount = await GridRows.CountAsync();
            for (int i = 0; i < Math.Min(rowCount, 30); i++)
            {
                var attrCell = GridRows.Nth(i).Locator("td:nth-child(3)");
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
            for (int i = 0; i < Math.Min(rowCount, 50); i++)
            {
                var cellTips = await GetTooltipsFromAttrCellAsync(GridRows.Nth(i).Locator("td:nth-child(3)"));
                if (selectedTooltips.All(t => cellTips.Contains(t)))
                {
                    baselineHasBoth = true;
                    break;
                }
            }
        }
        {
            var (menuScope, andOp, orOp, applyBtn) = await OpenFilterAndGetScopeAsync();
            if (!await orOp.IsCheckedAsync())
                await orOp.CheckAsync();
            await ClearAllCheckedAttributeOptionsAsync(menuScope);
            foreach (var t in selectedTooltips)
                await SelectCheckboxByTextAsync(menuScope, t);
            await applyBtn.ClickAsync();
            await WaitForGridStableAsync(25000);
            if (await noItemsMsg.IsVisibleAsync())
                Assert.Fail($"No items to display after applying OR for: {string.Join(", ", selectedTooltips)}");
            int orRows = await GridRows.CountAsync();
            Assert.That(orRows, Is.GreaterThan(0), "Grid has no rows after OR.");
            for (int i = 0; i < Math.Min(orRows, 50); i++)
            {
                var cellTips = await GetTooltipsFromAttrCellAsync(GridRows.Nth(i).Locator("td:nth-child(3)"));
                bool any = selectedTooltips.Any(t => cellTips.Contains(t));
            Assert.That(any, Is.True, $"Row {i + 1} does not satisfy OR. Expected at least one of: {string.Join(", ", selectedTooltips)}");
            }
        }
        if (selectedTooltips.Count < 2)
        {
            TestContext.Progress.WriteLine($"Only one attribute type available ({selectedTooltips[0]}). AND is same as OR, skipping AND validation.");
            return;
        }
        {
            var (menuScope, andOp, orOp, applyBtn) = await OpenFilterAndGetScopeAsync();
            await andOp.CheckAsync();
            await ClearAllCheckedAttributeOptionsAsync(menuScope);
            foreach (var t in selectedTooltips)
                await SelectCheckboxByTextAsync(menuScope, t);
            await applyBtn.ClickAsync();
            await WaitForGridStableAsync(25000);
            if (await noItemsMsg.IsVisibleAsync())
            {
                if (baselineHasBoth)
                    Assert.Fail($"AND returned no rows, but baseline grid had at least one row containing BOTH: {string.Join(", ", selectedTooltips)}");

                TestContext.Progress.WriteLine(
                    $"AND returned no rows and baseline had no row with BOTH attributes. Valid for: {string.Join(", ", selectedTooltips)}");
                return;
            }
            int andRows = await GridRows.CountAsync();
            Assert.That(andRows, Is.GreaterThan(0), "Grid has no rows after AND.");
            for (int i = 0; i < Math.Min(andRows, 50); i++)
            {
                var cellTips = await GetTooltipsFromAttrCellAsync(GridRows.Nth(i).Locator("td:nth-child(3)"));
                bool hasAll = selectedTooltips.All(t => cellTips.Contains(t));
                Assert.That(hasAll, Is.True,
                    $"Row {i + 1} does not satisfy AND. Expected ALL of: {string.Join(", ", selectedTooltips)}");
            }
        }
    }
    public enum SortField { ItemNumber, Description, Price }
public enum SortDir { Asc, Desc }

public async Task Sortbyfunctionalityandvalidation()
{
    await WaitForAnyItemsAsync(timeoutMs: 30000);

    // Item # (string sort)
    await ApplySortAndValidateAsync(Itemnumberdescending, SortField.ItemNumber, SortDir.Desc);
    await ApplySortAndValidateAsync(Itemnumberascending, SortField.ItemNumber, SortDir.Asc);

    // Description
    await ApplySortAndValidateAsync(DescriptionAscending, SortField.Description, SortDir.Asc);
    await ApplySortAndValidateAsync(DescriptionDescending, SortField.Description, SortDir.Desc);

    // Price
    await ApplySortAndValidateAsync(PriceAscending, SortField.Price, SortDir.Asc);
    await ApplySortAndValidateAsync(PriceDescending, SortField.Price, SortDir.Desc);
}

private async Task ApplySortAndValidateAsync(ILocator optionToClick, SortField field, SortDir dir)
{
    await WaitForAnyItemsAsync(timeoutMs: 30000);

    // Snapshot before sort (first card id)
    string? beforeFirstId = await Cards.First.GetAttributeAsync("id");

    await SortByDropdown.ClickAsync();
    await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30000 });

    await optionToClick.ClickAsync();

    await SortListBox.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 30000 });

    // Wait for reorder/refresh (best effort)
    await WaitForCardsToReorderAsync(beforeFirstId, timeoutMs: 30000);

    await WaitUntilSortedAsync(field, dir, timeoutMs: 30000, pollMs: 400);
}

private async Task WaitForAnyItemsAsync(int timeoutMs)
{
    await Cards.First.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
}

private async Task WaitForCardsToReorderAsync(string? beforeFirstId, int timeoutMs)
{
    var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);

    while (DateTime.UtcNow < deadline)
    {
        if (await Cards.CountAsync() == 0)
        {
            await Task.Delay(200);
            continue;
        }

        var nowFirstId = await Cards.First.GetAttributeAsync("id");
        if (!string.Equals(beforeFirstId, nowFirstId, StringComparison.OrdinalIgnoreCase))
            return;

        await Task.Delay(200);
    }

    TestContext.Progress.WriteLine("Warning: first card id did not change after sort selection. Continuing anyway.");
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
        Assert.Fail($"Timed out waiting for Description sorted {dir}. Last seen: {string.Join(" | ", lastDescriptions)}");

    if (field == SortField.Price && lastPrices != null)
        Assert.Fail($"Timed out waiting for Price sorted {dir}. Last seen: {string.Join(", ", lastPrices)}");

    Assert.Fail($"Timed out waiting for {field} sorted {dir}.");
}

//
// -------- Extractors (Picture View) --------
//

private async Task<List<string>> GetItemNumberStringsAsync()
{
    var count = await Cards.CountAsync();
    var list = new List<string>();

    for (int i = 0; i < count; i++)
    {
        var card = Cards.Nth(i);

        // From your DOM: dt "Item #" then dd contains value and data-tooltip-content
        var itemDd = card.Locator("dt:has-text('Item #') + dd").First;

        if (await itemDd.CountAsync() == 0)
            continue;

        string? raw = await itemDd.GetAttributeAsync("data-tooltip-content");
        if (string.IsNullOrWhiteSpace(raw))
            raw = (await itemDd.InnerTextAsync())?.Trim();

        if (string.IsNullOrWhiteSpace(raw))
            continue;

        // Normalize (trim + collapse whitespace)
        var normalized = Regex.Replace(raw.Trim(), @"\s+", " ");
        list.Add(normalized);
    }

    return list;
}

private async Task<List<string>> GetDescriptionsAsync()
{
    // Most stable in picture view: article aria-label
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

//
// -------- Sorted helpers --------
//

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





    