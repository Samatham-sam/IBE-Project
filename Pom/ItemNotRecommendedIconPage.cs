using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace SpecFlowProject.Pom;

public class ItemNotRecommendedIconPage : Base
{
    private const string ItemNumber = "24-edge-t";
    private const string ItemNotRecommendedTooltipText = "Check Contracted Alternatives";
    private const string RecommendedAlternativesFooterText = "You can review your Punchout orders after save.";
    private const string UserName = "Westin Lake Las Vegas";
    private const string AssumedUserOption = "Westin Lake Las Vegas (Westin Lake Las Vegas)";
    private IPage? _punchoutPage;

    public ItemNotRecommendedIconPage(IPage page) : base(page) { }

    private ILocator _WorkAreaBtn => Page.GetByText("Work Area", new() { Exact = true }).First;
    private IFrameLocator ClassicAspFrame => Page.FrameLocator("#classicAspContainer > iframe");
    private ILocator _SearchUsersInputField => ClassicAspFrame.Locator("input[name='searchtext']");
    private ILocator _FilterIcon => ClassicAspFrame.Locator("form[name='workarea'] a:has(img)").First;
    private ILocator _WorkAreaSecondPageLink => ClassicAspFrame.Locator("xpath=//a[normalize-space()='2']").First;  // ← add this line
    private ILocator _WestinUserRadioBtn => ClassicAspFrame.Locator("table:nth-child(3) tbody tr:nth-child(4) input");
    private ILocator _SelectUserBtn => ClassicAspFrame.Locator("input[value='Select User']");
    private ILocator _SearchProductsInput => Page.Locator("#SearchTerm");
    private ILocator _DetailViewItemLink => Page.Locator("tbody tr:nth-child(2) td div:nth-child(2) div:nth-child(1) h3 a");
    private ILocator _DetailViewItemLinkByNumber => Page.Locator("h3 a", new() { HasText = ItemNumber }).First;
    private ILocator _DetailViewDescriptionHyperlink => Page.Locator("td:nth-child(1) > div > div.data > div.productTitle > h3 > a").First;
    private ILocator _DetailViewItemContainer => Page.Locator($"td:nth-child(1) > div > div.data:has-text('{ItemNumber}')").First;
    private ILocator _AnyVisibleItemText => Page.GetByText(ItemNumber, new() { Exact = false }).First;
    private ILocator _ItemRowInDetailsView => Page.Locator("tr", new() { HasText = ItemNumber }).First;
    private ILocator _DetailViewItemNotRecommendedIcon => _ItemRowInDetailsView.Locator("span.iconifiedAvendraNotRecommended").First;
    private ILocator _SummaryViewItemRow => Page.Locator("tr.jqgrow", new() { HasText = ItemNumber }).First;
    private ILocator _SummaryViewItemNumberCell => _SummaryViewItemRow.Locator("td[aria-describedby='productSummaryGrid_ItemNum']").First;
    private ILocator _SummaryViewItemNotRecommendedIcon => _SummaryViewItemRow.Locator("span.iconifiedAvendraNotRecommended.exchange-icon-grid").First;
    private ILocator _TooltipContent => Page.Locator(".qtip-content:visible, .qtip:visible .qtip-content, [role='tooltip']:visible").First;
    private ILocator _TooltipContentInV4Frame => Page.FrameLocator("#v4Container").Locator(".qtip-content:visible, .qtip:visible .qtip-content, .k-tooltip:visible, .k-tooltip-content:visible").First;
    private ILocator _SummaryViewTab => Page.Locator("#summaryButton");
    private ILocator _RecommendedAlternativesCancelButton => Page.FrameLocator("#v4Container").Locator("button:has-text('Cancel')");
    private ILocator _RecommendedAlternativesFooterText => Page.FrameLocator("#v4Container").Locator($"text=\"{RecommendedAlternativesFooterText}\"").First;
    private ILocator _ProductDetailsPopup => Page.Locator("#productDetailContainer[style*='display: block'], .productDetailsWrapper:visible").First;
    private ILocator _ProductDetailsPopupCloseButton => Page.Locator("#btnProductDetailClose").First;
    private ILocator _ProductDetailsPopupItemNumber => Page.Locator("#productDetailContainer[style*='display: block']").GetByText($"Item #: {ItemNumber.ToUpperInvariant()}", new() { Exact = false }).First;
    private ILocator _ProductDetailsPopupNotRecommendedIcon => Page.Locator("#searchResultActions span.iconifiedAvendraNotRecommended.showCaption, #searchResultActions span.iconifiedAvendraNotRecommended").First;
    private ILocator _ItemNumberInSummaryView => Page.Locator("tbody tr:nth-child(2) td:nth-child(6)");
    private ILocator _DetailsViewTab => Page.Locator("#detailButton");
    private ILocator _CartFilter => Page.Locator("#tbFilter");
    private ILocator _CartRow => Page.Locator("table#tableCart tbody tr", new() { HasText = ItemNumber }).First;
    private ILocator _CartItemNotRecommendedIcon => _CartRow.Locator("span.iconifiedAvendraNotRecommended").First;
    private ILocator _AddToPunchoutListButtons => Page.FrameLocator("#v4Container").GetByRole(AriaRole.Button, new() { Name = "Add to Punchout List" });
    private ILocator _PanelSaveButtons => Page.FrameLocator("#v4Container").Locator("button").Filter(new() { HasText = "Save" });
    private ILocator _PunchoutToOrderButtons => Page.FrameLocator("#v4Container").Locator("button").Filter(new() { HasText = "Punchout to Order" });
    private ILocator _TornRanchSupplier => Page.Locator("a[href='/Buyer/Catalog/ProductList?catalogId=4525143603']");
    private ILocator _FilterByInputField => Page.FrameLocator("#v4Container").Locator("#search-input");
    private ILocator _PictureView => Page.FrameLocator("#v4Container").Locator("button:has-text('Picture View')");
    private ILocator _ClosePanelBtn => Page.FrameLocator("#v4Container").Locator("#root > div:nth-child(2) > div > div > div > div > div > div > button:nth-child(2)");

    public async Task ClickOnWorkArea()
    {
        await _WorkAreaBtn.ClickAsync();
        await _SearchUsersInputField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _SearchUsersInputField.FillAsync(UserName);
        await _FilterIcon.ClickAsync();
        await Task.Delay(2000);
        await _WorkAreaSecondPageLink.ClickAsync();
        await Task.Delay(2000);
        await _WestinUserRadioBtn.ClickAsync();
        await _SelectUserBtn.ClickAsync();
    }

    public async Task SearchForItemNotRecommended()
    {
        await _SearchProductsInput.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _SearchProductsInput.ClickAsync();
        await _SearchProductsInput.FillAsync(ItemNumber);
        await _SearchProductsInput.PressAsync("Enter");
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task VerifySearchedItemIsShowingInDetailsView()
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        if (await IsVisibleAsync(_DetailViewItemLink, 500, 20))
            return;

        if (await IsVisibleAsync(_DetailViewItemContainer, 500, 20))
            return;

        if (await IsVisibleAsync(_AnyVisibleItemText, 500, 20))
            return;

        throw new PlaywrightException($"Searched item '{ItemNumber}' was not visible in details view.");
    }

    public async Task VerifySearchedItemIsShowingInSummaryView()
    {
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        await _SummaryViewItemRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _SummaryViewItemNumberCell.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        var itemNumberInRow = ((await _SummaryViewItemNumberCell.InnerTextAsync()) ?? string.Empty).Trim();
        Assert.That(itemNumberInRow, Is.EqualTo(ItemNumber.ToUpperInvariant()).Or.EqualTo(ItemNumber),
            $"Expected searched item '{ItemNumber}' to be visible in summary view.");
    }

    public async Task VerifyItemNotRecommendedTooltipAndClickIcon()
    {
        await _ItemRowInDetailsView.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _DetailViewItemNotRecommendedIcon.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        await _DetailViewItemNotRecommendedIcon.HoverAsync();
        var actualTooltipText = await GetItemNotRecommendedTooltipTextAsync(_DetailViewItemNotRecommendedIcon);
        if (!actualTooltipText.Contains(ItemNotRecommendedTooltipText))
        {
            throw new PlaywrightException(
                $"Expected item not recommended tooltip '{ItemNotRecommendedTooltipText}' but found '{actualTooltipText}'.");
        }

        await _DetailViewItemNotRecommendedIcon.ClickAsync();
    }

    public async Task VerifyItemNotRecommendedTooltipInSummaryViewAndClickIcon()
    {
        await _SummaryViewItemRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _SummaryViewItemNotRecommendedIcon.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        await _SummaryViewItemNotRecommendedIcon.HoverAsync();
        var actualTooltipText = await GetItemNotRecommendedTooltipTextAsync(_SummaryViewItemNotRecommendedIcon);
        if (!actualTooltipText.Contains(ItemNotRecommendedTooltipText))
        {
            throw new PlaywrightException(
                $"Expected item not recommended tooltip '{ItemNotRecommendedTooltipText}' but found '{actualTooltipText}'.");
        }

        await _SummaryViewItemNotRecommendedIcon.ClickAsync();
    }

    private async Task<string> GetItemNotRecommendedTooltipTextAsync(ILocator itemNotRecommendedIcon)
    {
        var describedBy = await itemNotRecommendedIcon.GetAttributeAsync("aria-describedby");
        if (!string.IsNullOrWhiteSpace(describedBy))
        {
            var describedTooltip = Page.Locator($"#{describedBy}, #{describedBy} .qtip-content").First;
            if (await IsVisibleAsync(describedTooltip, 500, 20))
            {
                var describedText = ((await describedTooltip.InnerTextAsync()) ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(describedText))
                    return describedText;
            }
        }

        var title = await itemNotRecommendedIcon.GetAttributeAsync("title");
        if (!string.IsNullOrWhiteSpace(title))
            return title.Trim();

        var caption = await itemNotRecommendedIcon.GetAttributeAsync("caption");
        if (!string.IsNullOrWhiteSpace(caption))
            return caption.Trim();

        var dataTooltipContent = await itemNotRecommendedIcon.GetAttributeAsync("data-tooltip-content");
        if (!string.IsNullOrWhiteSpace(dataTooltipContent))
            return dataTooltipContent.Trim();

        var dataOriginalTitle = await itemNotRecommendedIcon.GetAttributeAsync("data-original-title");
        if (!string.IsNullOrWhiteSpace(dataOriginalTitle))
            return dataOriginalTitle.Trim();

        var ariaLabel = await itemNotRecommendedIcon.GetAttributeAsync("aria-label");
        if (!string.IsNullOrWhiteSpace(ariaLabel))
            return ariaLabel.Trim();

        if (await IsVisibleAsync(_TooltipContent, 500, 20))
        {
            var visibleTooltip = ((await _TooltipContent.InnerTextAsync()) ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(visibleTooltip))
                return visibleTooltip;
        }

        if (await IsVisibleAsync(_TooltipContentInV4Frame, 500, 20))
        {
            var visibleTooltipInFrame = ((await _TooltipContentInV4Frame.InnerTextAsync()) ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(visibleTooltipInFrame))
                return visibleTooltipInFrame;
        }

        return string.Empty;
    }

    public async Task ClickOnSummaryViewTab()
    {
        await _SummaryViewTab.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task CloseTheRecommendedAlternativesPanel()
    {
        await _RecommendedAlternativesCancelButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _RecommendedAlternativesCancelButton.ClickAsync();
        await _RecommendedAlternativesCancelButton.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 30_000 });
    }

    public async Task VerifyRecommendedAlternativesFooterTextIsVisible()
    {
        await _RecommendedAlternativesFooterText.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        var actualText = ((await _RecommendedAlternativesFooterText.InnerTextAsync()) ?? string.Empty).Trim();
        if (!string.Equals(actualText, RecommendedAlternativesFooterText, StringComparison.OrdinalIgnoreCase))
        {
            throw new PlaywrightException($"Expected recommended alternatives footer text '{RecommendedAlternativesFooterText}' but found '{actualText}'.");
        }
    }

    public async Task OpenTheProductDetailsPopupInSummaryView()
    {
        await _ItemNumberInSummaryView.DblClickAsync();
    }

    public async Task OpenTheProductDetailsPopup()
    {
        ILocator target;

        if (await IsVisibleAsync(_DetailViewDescriptionHyperlink, 500, 20))
            target = _DetailViewDescriptionHyperlink;
        else if (await IsVisibleAsync(_DetailViewItemLink, 500, 20))
            target = _DetailViewItemLink;
        else if (await IsVisibleAsync(_DetailViewItemLinkByNumber, 500, 20))
            target = _DetailViewItemLinkByNumber;
        else if (await IsVisibleAsync(_DetailViewItemContainer, 500, 20))
            target = _DetailViewItemContainer;
        else
        {
            await _AnyVisibleItemText.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            target = _AnyVisibleItemText;
        }

        await target.ScrollIntoViewIfNeededAsync();
        await target.ClickAsync();

        if (!await IsVisibleAsync(_ProductDetailsPopup, 300, 10)
            && !await IsVisibleAsync(_ProductDetailsPopupCloseButton, 300, 10)
            && !await IsVisibleAsync(_ProductDetailsPopupItemNumber, 300, 10))
        {
            await target.DblClickAsync();
        }

        if (await IsVisibleAsync(_ProductDetailsPopup, 300, 20)
            || await IsVisibleAsync(_ProductDetailsPopupCloseButton, 300, 20)
            || await IsVisibleAsync(_ProductDetailsPopupItemNumber, 300, 20))
        {
            return;
        }

        throw new PlaywrightException("Product details popup did not open after clicking the item in details view.");
    }

    public async Task VerifyItemNotRecommendedTooltipInProductDetailsPopupAndClickIcon()
    {
      //  await _ProductDetailsPopupCloseButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
      //  await _ProductDetailsPopupItemNumber.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _ProductDetailsPopupNotRecommendedIcon.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        await _ProductDetailsPopupNotRecommendedIcon.HoverAsync();
        var actualTooltipText = await GetItemNotRecommendedTooltipTextAsync(_ProductDetailsPopupNotRecommendedIcon);
        if (!actualTooltipText.Contains(ItemNotRecommendedTooltipText))
        {
            throw new PlaywrightException(
                $"Expected product details popup tooltip '{ItemNotRecommendedTooltipText}' but found '{actualTooltipText}'.");
        }

        await _ProductDetailsPopupNotRecommendedIcon.ClickAsync();
    }

    public async Task ClickOnDetailsViewTab()
    {
        await _DetailsViewTab.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task CloseThePopupShoppingCartWelcomePopup()
    {
        await Page.Locator("#btnClose").First.ClickAsync();
    }

    public async Task VerifyItemNotRecommendedTooltipInCartPageAndClickOnIcon()
    {
        await _CartFilter.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _CartFilter.FillAsync(ItemNumber);
        await _CartFilter.PressAsync("Enter");

        await _CartRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _CartItemNotRecommendedIcon.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });

        await _CartItemNotRecommendedIcon.HoverAsync();
        var actualTooltipText = await GetItemNotRecommendedTooltipTextAsync(_CartItemNotRecommendedIcon);
        if (!actualTooltipText.Contains(ItemNotRecommendedTooltipText))
        {
            throw new PlaywrightException(
                $"Expected cart page tooltip '{ItemNotRecommendedTooltipText}' but found '{actualTooltipText}'.");
        }

        await _CartItemNotRecommendedIcon.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickAnyAddToPunchoutListButton()
    {
        try
        {
            await _AddToPunchoutListButtons.First.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15_000
            });
        }
        catch (TimeoutException)
        {
            await _RecommendedAlternativesFooterText.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15_000
            });
            await _AddToPunchoutListButtons.First.WaitForAsync(new()
            {
                State = WaitForSelectorState.Visible,
                Timeout = 15_000
            });
        }

        var buttonCount = await _AddToPunchoutListButtons.CountAsync();
        if (buttonCount == 0)
            throw new PlaywrightException("No 'Add to Punchout List' buttons were found in the recommended alternatives panel.");

        for (var index = 0; index < buttonCount; index++)
        {
            var button = _AddToPunchoutListButtons.Nth(index);
            if (!await button.IsVisibleAsync())
                continue;

            await button.ScrollIntoViewIfNeededAsync();
            await button.ClickAsync();
            return;
        }

        throw new PlaywrightException("Found 'Add to Punchout List' buttons, but none were visible to click.");
    }

    public async Task ClickOnSaveInThePanel()
    {
        await _PanelSaveButtons.First.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30_000
        });
        await _PanelSaveButtons.First.ClickAsync();
    }

    public async Task ClickOnPunchoutToOrderButton()
    {
        await _PunchoutToOrderButtons.First.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 30_000
        });
        _punchoutPage = await Page.Context.RunAndWaitForPageAsync(async () =>
        {
            await _PunchoutToOrderButtons.First.ClickAsync();
        });

        await _punchoutPage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        await _punchoutPage.BringToFrontAsync();
    }

    public async Task ClosePunchoutTabAndReturnToMainPage()
    {
        if (_punchoutPage is null)
            throw new PlaywrightException("Punchout tab was not opened. Click 'Punchout to Order' before closing the new tab.");

        if (!_punchoutPage.IsClosed)
            await _punchoutPage.CloseAsync();

        await Page.BringToFrontAsync();
        await Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
    }

    public async Task ValidateOriginalLineItemDeletedFromCart()
    {
        var closeButton = Page.Locator("#btnClose");
    
        if (await closeButton.IsVisibleAsync())
        {
            await closeButton.ClickAsync();
        }
        if (await _CartFilter.IsVisibleAsync())
        {
            await _CartFilter.FillAsync(ItemNumber);
            await _CartFilter.PressAsync("Enter");
            await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }

        for (var attempt = 0; attempt < 20; attempt++)
        {
            if (await _CartRow.CountAsync() == 0)
                return;

            var rowVisible = await _CartRow.IsVisibleAsync();
            if (!rowVisible)
                return;

            await Page.WaitForTimeoutAsync(500);
        }

        throw new PlaywrightException($"Original line item '{ItemNumber}' was still present in the shopping cart after closing the punchout panel.");
    }

public async Task ClickAllSuppliersAndSelectTronRanchSupplier()
{
    await _marketPlaceLink.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
    await _marketPlaceLink.ClickAsync();
    await _AllSuppliers.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
    await _AllSuppliers.ClickAsync();
    await _Onlinesupplierbtn.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
    await _Onlinesupplierbtn.ClickAsync();
    await _TornRanchSupplier.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
    await _TornRanchSupplier.ClickAsync();
    await _FilterByInputField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
}

    public async Task FilterTheItemsWithItemNotRecommended()
    {
        await _FilterByInputField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _FilterByInputField.FillAsync(ItemNumber);
        await _FilterByInputField.PressAsync("Enter");
    }

    public async Task VerifyItemNotRecommendedTooltipInListViewAndClickIcon()
    {
        var icon = Page.FrameLocator("#v4Container").Locator("#productListTable > div > div > div:nth-child(1) > table > tbody > tr > td:nth-child(2) > div > svg");
        await icon.WaitForAsync();
        await icon.HoverAsync();
        await icon.ClickAsync();
        await Task.Delay(2000);
    }

    public async Task ClickOnListViewTab()
    {
        await _PictureView.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
    
    public async Task VerifyItemNotRecommendedTooltipInPictureViewAndClickIcon()
    {
        var icon = Page.FrameLocator("#v4Container").Locator("#product-card-24-EDGE-T > div > div > div > div > svg > path:nth-child(3)");
        await icon.WaitForAsync();
        await icon.HoverAsync();
        await icon.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle); 
    }

    public async Task VerifyItemNotRecommendedTooltipInItemInformationPanel()
    {
        var frame = Page.FrameLocator("#v4Container");
        var icon = frame.Locator("div:nth-child(2) > div > div > div > svg"); // Replace with better attribute if available
        await icon.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await icon.ScrollIntoViewIfNeededAsync();
        await Page.WaitForTimeoutAsync(500);
        await icon.HoverAsync(new() { Force = true });
        await icon.ClickAsync(new() { Force = true });
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task PanelCloseButton()
    {
        await _ClosePanelBtn.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
        await _ClosePanelBtn.ClickAsync();
        await _ClosePanelBtn.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 30_000 });
    }
    
}
