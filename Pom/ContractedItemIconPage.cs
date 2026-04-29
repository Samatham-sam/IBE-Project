using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
using static Microsoft.Playwright.Assertions;

namespace SpecFlowProject.Pom;

public class ContractedItemIconPage : Base
{
    private static readonly Random _random = new();
    private const string ContractedTooltipText = "Contracted Item";

    public ContractedItemIconPage(IPage page) : base(page) { }

    private IFrameLocator V4 => Page.FrameLocator("#v4Container");
    private ILocator GridRows => V4.Locator(".k-grid-content tbody tr");
    private ILocator SearchBox => Page.Locator(".search-box-wrapper input:first-child");
    private ILocator SummaryViewButton => Page.Locator("#summaryButton");
    private ILocator ItemCheckbox => Page.Locator("td:first-child input[type='checkbox']");
    private ILocator AddToFavoriteButton => Page.Locator("#addToFavoritesButton");
    private ILocator AddToCartButton => Page.Locator("#addToCartButton");
    private ILocator CartIcon => Page.Locator("#cartSummary > div.cartItems > i");
    private ILocator CartFilter => Page.Locator("#tbFilter");
    private ILocator ClosePopup => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.helpDialog.ui-draggable.ui-resizable.ui-dialog-buttons a");
    private ILocator FavoriteFilter => Page.Locator("#favoriteFilter input");
    private ILocator ItemName => Page.Locator("td:nth-child(1) > div > div.data > div.productTitle > h3 > a");
    private ILocator ItemDescription => Page.Locator("ui-widget-content jqgrow ui-row-ltr ui-state-highlight");
    private ILocator ClosebtnProductDetailsPopup => Page.Locator("#btnProductDetailClose");
    private ILocator CartItemName => Page.Locator("#tableCart > tbody > tr > td.itemNumber > span");


    private async Task SearchAsync(ILocator locator, string value)
    {
        await locator.FillAsync(value);
        await locator.PressAsync("Enter");
    }

    private async Task ValidateTooltipAsync(ILocator icon)
    {
        await Expect(icon).ToBeVisibleAsync();
        await icon.HoverAsync();

        var tooltip = Page.Locator(".qtip-content:visible");
        await Expect(tooltip).ToBeVisibleAsync();

        var actualText = (await tooltip.InnerTextAsync())?.Trim();
        Assert.That(actualText, Is.EqualTo(ContractedTooltipText),
            $"Expected tooltip text '{ContractedTooltipText}' but found '{actualText}'");
    }

    public async Task<string> CopyContractedItemIdAndSearch()
    {
        await Expect(GridRows.First).ToBeVisibleAsync();

        int rowCount = await GridRows.CountAsync();
        if (rowCount == 0)
            throw new Exception("No contracted items found in grid.");

        var selectedRow = GridRows.Nth(_random.Next(rowCount));
        var itemId = (await selectedRow.Locator("td").Nth(4).InnerTextAsync())?.Trim();

        if (string.IsNullOrWhiteSpace(itemId))
            throw new Exception("Contracted Item ID not found.");

        await SearchAsync(SearchBox, itemId);
        return itemId;
    }

    public async Task ValidateDetailViewContractedIcon()
    {
        var icon = Page.Locator("span.iconifiedSpecialPrice").First;
        await ValidateTooltipAsync(icon);
    }

    public async Task ClickSummaryViewAsync()
    {
        await Expect(SummaryViewButton).ToBeVisibleAsync();
        await SummaryViewButton.ClickAsync();
    }

    public async Task ValidateSummaryViewContractedIconAsync()
    {
        var icon = Page.Locator("span.iconifiedSpecialPrice").First;
        await ValidateTooltipAsync(icon);
    }

    public async Task SelectItemCheckboxAsync()
    {
        await Expect(ItemCheckbox.First).ToBeVisibleAsync();
        await ItemCheckbox.First.ClickAsync();
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }

    public async Task ClickAddToFavoriteAsync()
    {
        await Expect(AddToFavoriteButton).ToBeVisibleAsync();
        await AddToFavoriteButton.ClickAsync();
    }

    public async Task<string> SelectFavoriteFolderAsync()
    {
        var dialog = Page.Locator("#dialog-add-to-favorites");

        await Expect(dialog).ToBeVisibleAsync();

        var options = Page.Locator("#favoriteFoldersListBox option");

        int count = await options.CountAsync();
        if (count == 0)
            throw new Exception("No favorite folders available.");

        int index = _random.Next(count);

        var selectedOption = options.Nth(index);
        string folderName = (await selectedOption.InnerTextAsync()).Trim();

        await selectedOption.ClickAsync();

        await Page.GetByRole(AriaRole.Button, new() { Name = "OK" }).ClickAsync();

        await Expect(dialog).ToBeHiddenAsync();

        return folderName;
    }

    public async Task OpenFavoriteFolderFromLeftPanelAsync(string folderName)
    {
        var header = Page.Locator("#ui-accordion-accordion-header-2");

        if (await header.GetAttributeAsync("aria-expanded") != "true")
            await header.ClickAsync();

        var folder = Page.Locator("#favoriteNavItems").GetByTitle(folderName, new() { Exact = true });

        await Expect(folder).ToBeVisibleAsync();
        await folder.ClickAsync();
    }

    public async Task FilterAndValidateInFavoriteFolderAsync(string itemId)
    {
        await SearchAsync(FavoriteFilter, itemId);

        var icon = Page.Locator("#favoriteSummaryGrid span.iconifiedSpecialPrice").First;
        await ValidateTooltipAsync(icon);
    }

    public async Task FilterAndValidateInDetailsViewOfFavoriteFolderAsync(string itemId)
    {
        await SearchAsync(FavoriteFilter, itemId);

        var icon = Page.Locator("#favoriteDetailGrid span.iconifiedSpecialPrice").First;
        await ValidateTooltipAsync(icon);
    }

    public async Task ClickAddToCartAsync()
    {
        await Expect(AddToCartButton).ToBeVisibleAsync();
        await AddToCartButton.ClickAsync();

        await Expect(CartIcon).ToBeVisibleAsync();
        await CartIcon.ClickAsync();
    }

    public async Task FilterAndValidateContractedIconInCartAsync(string itemId)
    {
        if (await ClosePopup.IsVisibleAsync())
        {
            await ClosePopup.ClickAsync();
        }

        await Expect(CartFilter).ToBeVisibleAsync();

        await SearchAsync(CartFilter, itemId);

        var row = Page.Locator("table#tableCart tbody tr",
            new() { HasText = itemId }).First;

        await Expect(row).ToBeVisibleAsync();

        var icon = row.Locator("span.iconifiedSpecialPrice");

        await ValidateTooltipAsync(icon);
    }

    public async Task ClickDescriptionHyperlinkAsync()
    {
        await Expect(ItemName).ToBeVisibleAsync();
        await ItemName.ClickAsync();
    }

    public async Task ValidateProductDetailsContractedIconAsync()
    {
        var contractedIcon = Page.Locator("span.iconifiedSpecialPrice[caption='Contracted Item']");
        await Expect(contractedIcon).ToBeVisibleAsync();

        await contractedIcon.HoverAsync();
        string? tooltipText = await contractedIcon.GetAttributeAsync("caption");

        Assert.That(tooltipText, Is.EqualTo("Contracted Item"),
            $"Expected tooltip 'Contracted Item' but found '{tooltipText}'");

        await ClosebtnProductDetailsPopup.ClickAsync();
    }

    public async Task ClickDescriptionHyperlinkFromCartAsync()
    {
        await Expect(CartItemName).ToBeVisibleAsync();
        await CartItemName.DblClickAsync();
    }
}
