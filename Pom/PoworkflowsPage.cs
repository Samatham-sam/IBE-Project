using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SpecFlowProject.BusinessObjects;

namespace SpecFlowProject.Pom;
public class PoworkflowsPage : Base
{
    private const int ShortTimeoutMs = 8_000;
    public string? SavedPONumber { get; private set; }
    public string? SavedPONumber1 { get; private set; }
    private IPage _activePage;
    public PoworkflowsPage(IPage page) : base(page)
    {
        _activePage = page;
    }
    private ILocator Createpoforselected => Page.Locator("button:has-text('Create PO for Selected')");
    private ILocator OkbtninConfirmationpopup => Page.Locator("#btnConfirm");
    private ILocator ContractedIcon => Page.Locator(".attributes div span:nth-child(1)");
    private ILocator Onlineposbtn => Page.Locator("#new-onlinePo-activity");
    private ILocator Filterpo => _activePage.Locator("#gridSearchSpan input");
    private ILocator POnumberhyperlink => _activePage.Locator(".k-grid-content.k-auto-scrollable table tbody tr td:nth-child(2)");
    private ILocator Acceptbtn => Page.Locator("#poHeaderIcons div:nth-child(4) div:nth-child(1)");
    private ILocator Acceptedbtn => Page.Locator("#onlinePONavItems > li.iconifiedPOStatusAccepted");
    private ILocator _notNowButton => Page.Locator("button:has-text('Not Now')");
    protected ILocator _invoiceManagerLink => Page.Locator("h2:has-text('Invoice Manager')");
    protected ILocator _viewInvoicesLink => Page.Locator("a[href='/Buyer/Invoices/ViewInvoices']");
    protected ILocator _OnlinePOLink => Page.Locator("#ui-accordion-accordion-header-3");
    protected ILocator _ClosedLink => Page.Locator("a[href='/Buyer/Invoices/Completed/Closed']");
    private ILocator _Submitandlogonlybtn => Page.Locator("#actionButtonContainer > div:nth-child(2)");
    private ILocator _ContinueSubmitPO => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable.ui-dialog-buttons div:nth-child(11) div button:nth-child(1)");
    private ILocator _continuePoBtn => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "Continue" });
    private ILocator _ActionRequiredbtn => Page.Locator("#onlinePONavItems > li.iconfifiedFlag > a");
    private ILocator Filterpotext => Page.Locator("#FilterText");
    private ILocator Pohyperlinkbtn => Page.Locator("#poList tbody tr:nth-child(2) td:nth-child(11)");
    private ILocator Declinebtn => Page.Locator("#actionButtonContainer div:nth-child(2)");
    private ILocator Declinedfolder => Page.Locator("#onlinePONavItems > li.iconifiedPOStatusDeclined");
    private ILocator DeclinedFolderinOffline => Page.Locator("#offlinePONavItems > li.iconifiedPOStatusDeclined");
    private ILocator Rejected => Page.Locator("#onlinePONavItems > li.iconifiedPOStatusRejected");    
    private ILocator AvendraDemoEastRegion => Page.Locator("#dialog-validation-results #gview_treegridCompanies tr.ui-widget-content:nth-child(3)");
    private ILocator VP => Page.Locator("#dialog-validation-results #gview_treegridUsers tr.ui-widget-content:nth-child(2) td:nth-child(2)");
    private ILocator Continuebuttoninoffline => Page.Locator("body > div:nth-child(41) > div.ui-dialog-buttonpane.ui-widget-content.ui-helper-clearfix > div > button:nth-child(1)");
    private ILocator _sendForSubmitApproval => Page.GetByRole(AriaRole.Button, new() { Name = "Submit" });
    private ILocator _OfflineFolder => Page.Locator("#ui-accordion-accordion-header-4");
    private ILocator Actionrequiredbtninoffline => Page.Locator("#offlinePONavItems > li.iconfifiedFlag > a");
    private IFrameLocator MainV4Frame => Page.FrameLocator("#v4Container");
    private ILocator FilterbuttoninViewinvoices => MainV4Frame.Locator("#viewInvoiceTable table tr th:nth-child(4) div span");
    private ILocator filterpopuptext => MainV4Frame.Locator(".k-filter-menu-container input");
    private ILocator filterbtn => MainV4Frame.Locator(".k-filter-menu-container div button:nth-child(2)");
    private ILocator Creatnewbtn => MainV4Frame.Locator(".k-grid-container table tbody tr:nth-child(1) td:nth-child(5) button");
    private ILocator _OnlinePOLink1 => _activePage.Locator("#ui-accordion-accordion-header-3");
    private ILocator _ClosedLink1 => _activePage.Locator("#onlinePONavItems > li.iconifiedPOStatusClosed > a");
    private ILocator TooltipValidationinclosed => _activePage.Locator(".attributes div span:nth-child(1)");
    private ILocator _OfflinePOLink => _activePage.Locator("#ui-accordion-accordion-header-4");
    private ILocator _ClosedLink12 => _activePage.Locator("#offlinePONavItems > li.iconifiedPOStatusClosed > a");
    private IFrameLocator ActiveV4Frame => _activePage.FrameLocator("#v4Container");
    private ILocator xBtnInInvoice => ActiveV4Frame.Locator("div.k-window-actions.k-dialog-actions > button");
    private ILocator invoiceInputField => ActiveV4Frame.Locator("div > div:nth-child(1) > div:nth-child(1) > span > span > input:nth-child(1)");
    private ILocator dateCalendar => ActiveV4Frame.Locator("div > div:nth-child(7) > div > span > span > button > span");
    private ILocator dateSelect => ActiveV4Frame.Locator(".k-calendar-view.k-vstack.k-calendar-monthview tbody:nth-child(2) tr:nth-child(2) td:nth-child(6)");
    private ILocator notesText => ActiveV4Frame.Locator("#invoiceGLSummaryGrid > div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(3) > span > span > input");
    private ILocator saveBtn => ActiveV4Frame.Locator("button:has-text('Save')");
    private ILocator completeBtn => ActiveV4Frame.Locator("#root > main > div > div.flex.flex-wrap > div:nth-child(3) > button > span");
    private ILocator confirmBtnInCompletePopup => ActiveV4Frame.Locator("div.k-dialog-buttongroup.k-actions.k-actions-stretched > div > button:nth-child(1) > span");
    private ILocator closePoBtn => ActiveV4Frame.Locator("button:has-text('Close PO')");
    private ILocator confirmAndCloseBtn => ActiveV4Frame.Locator("button:has-text('Confirm and Close')");
    private ILocator OKBtn => ActiveV4Frame.Locator("div.k-dialog-buttongroup.k-actions.k-actions-stretched > div > button");
    private ILocator Rejectedpobtn => Page.Locator("#onlinePONavItems > li.iconifiedPOStatusRejected");
    private ILocator OnlinePurchaseOrderbtn => Page.Locator(".infobox.infobox-green.infobox-dark");
    private ILocator OfflinePurchaseOrderbtn => Page.Locator(".infobox.infobox-blue.infobox-dark");
    private ILocator ContractedIconinMobileforOnline => Page.Locator(".attributes span:nth-child(1)");
    private ILocator Selectcatalogtext => Page.FrameLocator("#v4Container").Locator("div:nth-child(2) > div > div > button > span.k-input-inner > span");
    private ILocator AllChecboxinShoppingCartpage => Page.Locator("#supplierSelectAll");
    private ILocator SupplierRows => Page.Locator("#supplierTableWrapper table tbody tr");
    private ILocator ContinueSubmitbtn => Page.Locator("body > div.ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable.ui-dialog-buttons > div.ui-dialog-buttonpane.ui-widget-content.ui-helper-clearfix > div > button:nth-child(1)");
    private ILocator ViewCatalogRows => MainV4Frame.Locator("div.k-grid-container > div > div:nth-child(1) > table > tbody > tr:nth-child(1) > td:nth-child(8)");
    private ILocator ContinueandSubmitpobtn => Page.GetByRole(AriaRole.Button, new() { Name = "Continue & Submit PO" });
    private ILocator ContinuebtninApproval => Page.GetByRole(AriaRole.Button, new() { Name = "Continue" });
    private async Task<IPage> BringSecondPageToFront()
    {
        var target = Page.Context.Pages.Last();
        await target.BringToFrontAsync();
        await target.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _activePage = target;
        return target;
    }
    private async Task<IPage> ClickAndSwitchToNewTabAsync(Func<Task> clickAction)
    {
        var newTab = await Page.Context.RunAndWaitForPageAsync(async () =>
        {
            await clickAction();
        });
        await newTab.BringToFrontAsync();
        await newTab.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        _activePage = newTab;
        return newTab;
    }
    public async Task Createpobutton()
    {
        await Createpoforselected.ClickAsync();
        await OkbtninConfirmationpopup.ClickAsync();
    }
    public async Task Tooltipvalidation()
    {
        await ContractedIcon.HoverAsync();
        var caption = await ContractedIcon.GetAttributeAsync("caption")
                  ?? await ContractedIcon.GetAttributeAsync("title")
                  ?? await ContractedIcon.GetAttributeAsync("aria-label");
        Assert.That(caption, Is.EqualTo("Contracted Item"));
    }
    public async Task submitbtn()
    {
    // Capture PO number
    SavedPONumber = await PONumber.InputValueAsync();

    // Click Submit
    await Submitbtn.ClickAsync();

    // Handle optional warning popup (if it appears)
    try
    {
        if (await ContinueandSubmitpobtn.IsVisibleAsync(new() { Timeout = 3000 }))
        {
            await ContinueandSubmitpobtn.ClickAsync();
        }
    }
    catch (TimeoutException)
    {
        // Popup did not appear → continue normally
    }

    // Continue next step
    await Continuebtn.ClickAsync();
}
    public async Task FilterPONum()
    {
        if (await IsVisibleAsync(_notNowButton, 1000, 5)) await _notNowButton.ClickAsync();

        await Onlineposbtn.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber);
        await Filterpo.PressAsync("Enter");
    }
    public async Task AcceptPO()
    {
        await POnumberhyperlink.ClickAsync();
        await Acceptbtn.ClickAsync();
        await OkbtninConfirmationpopup.ClickAsync();
        await Acceptedbtn.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task ExpandInvoicePage()
    {
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();
        if (!await IsVisibleAsync(_invoiceManagerLink, 1000, 2))
            Assert.Fail("Invoice Module is not visible for the user");
        await _invoiceManagerLink.EvaluateAsync("node=>node.click()");
    }
    public async Task EnterViewInvoices()
    {
        await _viewInvoicesLink.ClickAsync();
        await FilterbuttoninViewinvoices.ClickAsync();
        await filterpopuptext.FillAsync(SavedPONumber);
        await filterbtn.ClickAsync();
        await ClickAndSwitchToNewTabAsync(() => Creatnewbtn.ClickAsync());
    }
    public async Task ClosePOFunc(CommonContext commonContext)
    {
        if (_activePage == Page)
            await BringSecondPageToFront();
        if (string.IsNullOrWhiteSpace(SavedPONumber))
            throw new Exception("SavedPONumber is empty. Call submitbtn() first.");
        await xBtnInInvoice.ClickAsync();
        await invoiceInputField.FillAsync(SavedPONumber);
        await dateCalendar.ClickAsync();
        await dateSelect.ClickAsync();
        await notesText.FillAsync(SavedPONumber);
        await notesText.FillAsync(SavedPONumber);
        await saveBtn.ClickAsync();
        await completeBtn.ClickAsync();
        await confirmBtnInCompletePopup.ClickAsync();
        await closePoBtn.ClickAsync();
        await confirmAndCloseBtn.ClickAsync();
        await OKBtn.ClickAsync();
        await _OnlinePOLink1.ClickAsync();
        await _ClosedLink1.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task Acceptofflinepo()
    {
        SavedPONumber1 = await PONumber.InputValueAsync();
        await _Submitandlogonlybtn.ClickAsync();
        await _ContinueSubmitPO.ClickAsync();
        await _continuePoBtn.ClickAsync();
    }
    public async Task Offlineinvoice()
    {
        if (string.IsNullOrWhiteSpace(SavedPONumber1))
            throw new Exception("SavedPONumber1 is empty. Call Acceptofflinepo() first.");
        await _viewInvoicesLink.ClickAsync();
        await FilterbuttoninViewinvoices.ClickAsync();
        await filterpopuptext.FillAsync(SavedPONumber1);
        await filterbtn.ClickAsync();
        await ClickAndSwitchToNewTabAsync(async () => await Creatnewbtn.ClickAsync());
        await xBtnInInvoice.ClickAsync();
        await invoiceInputField.FillAsync(SavedPONumber1);
        await dateCalendar.ClickAsync();
        await dateSelect.ClickAsync();
        await notesText.FillAsync(SavedPONumber1);
        await notesText.FillAsync(SavedPONumber1);
        await saveBtn.ClickAsync();
        await completeBtn.ClickAsync();
        await confirmBtnInCompletePopup.ClickAsync();
        await closePoBtn.ClickAsync();
        await confirmAndCloseBtn.ClickAsync();
        await OKBtn.ClickAsync();
        await _OfflinePOLink.ClickAsync();
        await _ClosedLink12.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber1);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task Pendingapproval(string poNumber)
    {
        if (string.IsNullOrWhiteSpace(poNumber))
            throw new ArgumentException("PO number cannot be null or empty.", nameof(poNumber));
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();
        await _OnlinePOLink.ClickAsync();
        await _ActionRequiredbtn.ClickAsync();
        await Filterpotext.ClickAsync();
        await Filterpotext.FillAsync(poNumber);
        await Filterpotext.PressAsync("Enter");
        await Pohyperlinkbtn.ClickAsync();
    }

    public async Task Declinefun()
    {
        await Declinebtn.ClickAsync();
        await OkbtninConfirmationpopup.ClickAsync();
    }
    public async Task<string> Approver()
    {
        SavedPONumber = await PONumber.InputValueAsync();
        await Submitbtn.ClickAsync();
        await ContinueandSubmitpobtn.ClickAsync();
        await Checkboxforapproval.ClickAsync();
        await ContinuebtninApproval.ClickAsync();
        await AvendraDemoEastRegion.ClickAsync();
        await VP.ClickAsync();
        await Submitbtninapprover.ClickAsync();
        return SavedPONumber?.Trim();
    }
    public async Task DeclinedFolder(string? poNumber = null)
    {
        var poToFilter = poNumber ?? SavedPONumber
        ?? throw new Exception("PO Number is not available for DeclinedFolder");
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();
        await _OnlinePOLink1.ClickAsync();
        await Declinedfolder.ClickAsync();
        await Filterpo.FillAsync(poToFilter);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }

    public async Task RejectedFolder(string? poNumber = null)
    {
        var poToFilter = poNumber ?? SavedPONumber
        ?? throw new Exception("PO Number is not available for RejectedFolder");
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();
        await _OnlinePOLink1.ClickAsync();
        await Rejected.ClickAsync();
        await Filterpo.FillAsync(poToFilter);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task ApproverOffline()
    {
        SavedPONumber1 = await PONumber.InputValueAsync();
        await _Submitandlogonlybtn.ClickAsync();
        await _ContinueSubmitPO.ClickAsync();
        await Checkboxforapproval.ClickAsync();
        await _continuePoBtn.ClickAsync();
        await AvendraDemoEastRegion.ClickAsync();
        await VP.ClickAsync();
        await _sendForSubmitApproval.ClickAsync();
    }
    public async Task DeclinedFolderinoffline()
    {
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();
        await _OfflineFolder.ClickAsync();
        await Actionrequiredbtninoffline.ClickAsync();
        await Filterpotext.FillAsync(SavedPONumber1);
        await Filterpotext.PressAsync("Enter");
        await Pohyperlinkbtn.ClickAsync();
    }
    public async Task Closedstatetooltip()
    {
        await TooltipValidationinclosed.HoverAsync();
        var caption = await TooltipValidationinclosed.GetAttributeAsync("caption")
                      ?? await TooltipValidationinclosed.GetAttributeAsync("title")
                      ?? await TooltipValidationinclosed.GetAttributeAsync("aria-label");
        Assert.That(caption, Is.EqualTo("Contracted Item"));
    }
    public async Task DeclinedStatusinOffline()
    {
        if (await IsVisibleAsync(_notNowButton, 1000, 5))
            await _notNowButton.ClickAsync();

        await _OfflineFolder.ClickAsync();
        await DeclinedFolderinOffline.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber1);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task RejectedPO()
    {
        await POnumberhyperlink.ClickAsync();
        await Declinebtn.ClickAsync();
        await OkbtninConfirmationpopup.ClickAsync();
    }
    public async Task RejectedPOFilter()
    {
        await Rejectedpobtn.ClickAsync();
        await Filterpo.FillAsync(SavedPONumber);
        await Filterpo.PressAsync("Enter");
        await POnumberhyperlink.ClickAsync();
    }
    public async Task FilterMobile()
    {
        await OnlinePurchaseOrderbtn.ClickAsync();
        var table = Page.Locator("#tblActionRequiredWeb");
        await table.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var lastRow = table.Locator("tbody tr").Last;
        var poLink = lastRow.GetByRole(AriaRole.Link).First;
        await poLink.ScrollIntoViewIfNeededAsync();
        await poLink.ClickAsync();
    }
    public async Task ContractedIconinMobile()
    {
        await ContractedIconinMobileforOnline.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await ContractedIconinMobileforOnline.ScrollIntoViewIfNeededAsync();
        await ContractedIconinMobileforOnline.ClickAsync();
        var toast = Page.Locator("#toast-container.toast-top-full-width .toast-message");
        await toast.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var toastText = (await toast.InnerTextAsync()).Trim();
        Assert.That(toastText, Does.Contain("Contracted Item"));
    }
    public async Task FilterMobileOffline()
    {
        await OfflinePurchaseOrderbtn.ClickAsync();
        var table = Page.Locator("#tblActionRequiredWeb");
        await table.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var lastRow = table.Locator("tbody tr").Last;
        var poLink = lastRow.GetByRole(AriaRole.Link).First;
        await poLink.ScrollIntoViewIfNeededAsync();
        await poLink.ClickAsync();
    }
    public async Task<string> GetSelectedCatalogName()
    {
        await Selectcatalogtext.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

        string catalogName = await Selectcatalogtext.InnerTextAsync();
        return catalogName.Trim();
    }
    public async Task<string> SupplierName()
    {
        await ViewCatalogRows.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

        string supplierName = await ViewCatalogRows.InnerTextAsync();
        return supplierName.Trim();

    }
    private string NormalizeCatalogName(string catalogName)
    {
        if (string.IsNullOrWhiteSpace(catalogName))
            return string.Empty;

        catalogName = catalogName.Trim().ToUpperInvariant();
        catalogName = catalogName.Replace("AVENDRA ", "").Trim();

        return catalogName;
    }
    public async Task Oneormoresuppliers(string selectedCatalogName)
    {
        await AllChecboxinShoppingCartpage.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

        if (await AllChecboxinShoppingCartpage.IsCheckedAsync())
        {
            await AllChecboxinShoppingCartpage.UncheckAsync();
        }

        int rowCount = await SupplierRows.CountAsync();
        bool matchFound = false;

        string normalizedSelectedCatalogName = NormalizeCatalogName(selectedCatalogName);

        for (int i = 0; i < rowCount; i++)
        {
            var row = SupplierRows.Nth(i);
            var checkbox = row.Locator("td:nth-child(1) input");
            var catalogNameCell = row.Locator("td:nth-child(2)");

            string currentCatalogName = (await catalogNameCell.InnerTextAsync()).Trim();
            string normalizedCurrentCatalogName = NormalizeCatalogName(currentCatalogName);

            if (normalizedCurrentCatalogName.Equals(normalizedSelectedCatalogName, StringComparison.OrdinalIgnoreCase))
            {
                if (!await checkbox.IsCheckedAsync())
                {
                    await checkbox.CheckAsync();
                }
                matchFound = true;
            }
            else
            {
                if (await checkbox.IsCheckedAsync())
                {
                    await checkbox.UncheckAsync();
                }
            }
        }

        Assert.That(matchFound, Is.True,
            $"Catalog '{selectedCatalogName}' was not found in Shopping Cart page.");
    }
    private string NormalizeCatalogName1(string OfflineSupplierName)
    {
        if (string.IsNullOrWhiteSpace(OfflineSupplierName))
            return string.Empty;

        OfflineSupplierName = OfflineSupplierName.Trim().ToUpperInvariant();
        return OfflineSupplierName;
    }
    public async Task Oneormoresuppliersforoffline(string selectedSupplierName)
    {
        await AllChecboxinShoppingCartpage.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

        if (await AllChecboxinShoppingCartpage.IsCheckedAsync())
        {
            await AllChecboxinShoppingCartpage.UncheckAsync();
        }

        int rowCount = await SupplierRows.CountAsync();
        bool matchFound = false;

        for (int i = 0; i < rowCount; i++)
        {
            var row = SupplierRows.Nth(i);
            var checkbox = row.Locator("td:nth-child(1) input");
            var supplierNameCell = row.Locator("td:nth-child(2)");

            string currentSupplierName = (await supplierNameCell.InnerTextAsync()).Trim();

            if (string.Equals(currentSupplierName, selectedSupplierName, StringComparison.OrdinalIgnoreCase))
            {
                if (!await checkbox.IsCheckedAsync())
                {
                    await checkbox.CheckAsync();
                }
                matchFound = true;
            }
            else
            {
                if (await checkbox.IsCheckedAsync())
                {
                    await checkbox.UncheckAsync();
                }
            }
        }

        Assert.That(matchFound, Is.True, $"Supplier '{selectedSupplierName}' was not found in Shopping Cart page.");
    }
}