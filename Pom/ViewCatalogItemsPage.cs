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

    public ViewCatalogItemsPage(IPage page) : base(page)
    {
        
    }
    private string? _selectedFolderName;
    private string? _selectedItemNumberFromDesc;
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
        await filterInput.PressAsync("Enter");
        await Page.WaitForTimeoutAsync(1500);
        await firstRowItemCell.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        string filteredItem = (await firstRowItemCell.InnerTextAsync()).Trim();
        if (!filteredItem.Contains(itemNo, StringComparison.OrdinalIgnoreCase))
            throw new Exception($"Filter validation failed. Expected Item # '{itemNo}', but first row shows '{filteredItem}'.");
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
        await filterInput.PressAsync("Enter");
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

            // If you want CasePack validation too:
            Assert.That(actualCasePack, Is.EqualTo(expected.CasePackUnits), "Grid CasePack mismatch");

            // Price/Weight can have formatting, so we normalize
            Assert.That(actualPrice, Is.EqualTo(NormalizeNumber(expected.Price)), "Grid Price mismatch");
            Assert.That(actualWeight, Is.EqualTo(NormalizeNumber(expected.Weight)), "Grid Weight mismatch");
        });
    }
    private static string NormalizeNumber(string raw)
    {
        var text = raw.Trim();
        text = Regex.Replace(text, @"[^\d\.\-]", ""); // keep digits & dot & minus
        if (decimal.TryParse(text, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
        {
            if (d == decimal.Truncate(d))
                return decimal.Truncate(d).ToString(CultureInfo.InvariantCulture);
            return d.ToString(CultureInfo.InvariantCulture);
        }
        return raw.Trim();
    }
}

    