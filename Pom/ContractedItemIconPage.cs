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

public class ContractedItemIconPage : Base
{
    public ContractedItemIconPage(IPage page) : base(page) { }

    private IFrameLocator V4 => Page.FrameLocator("#v4Container");

    private ILocator FirstRowItemId => V4.Locator(".k-grid-container table tbody tr:nth-child(1) td:nth-child(4)");

    private ILocator SearchBox => Page.Locator(".search-box-wrapper input:nth-child(1)");

    private ILocator ContractedIcon => Page.Locator("td:nth-child(1) > div > div.data > div.productFeatures > span > span");

    private ILocator SummaryViewButton => Page.Locator("#summaryButton");

    private ILocator SummaryViewContractedIcon => Page.Locator("td:nth-child(4) > span.iconifiedSpecialPrice");

    private ILocator ItemCheckbox => Page.Locator("td:first-child input[type=\"checkbox\"]");

    private ILocator AddFavFolBtn => Page.Locator("#addToFavoritesButton");

    private ILocator FavoriteFoldersList => Page.Locator("#favoriteFoldersListBox");

    private ILocator FavProductsBtn => Page.Locator("#ui-accordion-accordion-header-2");

    private ILocator Filterplaceholder => Page.Locator("#favoriteFilter input");

    private ILocator ContactedIconFavFolder => Page.Locator("#favoriteSummaryGrid span.iconifiedSpecialPrice");

    private ILocator ClosePopup => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.helpDialog.ui-draggable.ui-resizable.ui-dialog-buttons a");

    private ILocator addToCartBtn => Page.Locator("#addToCartButton");

    private ILocator addtoCartIcon => Page.Locator("#cartSummary > div.cartItems > i");

    private ILocator CartFilter => Page.Locator("#tbFilter");

public async Task<string> CopyContractedItemIdAndSearch()
{
    var rows = V4.Locator(".k-grid-content tbody tr");

    await rows.First.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 15000
    });

    int rowCount = await rows.CountAsync();

    if (rowCount == 0)
        throw new Exception("No contracted items found in grid.");

    var random = new Random();
    int randomIndex = random.Next(rowCount);

    Console.WriteLine($"Selected Random Row Index: {randomIndex}");

    var randomRow = rows.Nth(randomIndex);

    // Item ID is 5th column → index 4 (zero-based)
    var itemIdCell = randomRow.Locator("td").Nth(4);

    string itemId = (await itemIdCell.InnerTextAsync())?.Trim();

    if (string.IsNullOrWhiteSpace(itemId))
        throw new Exception("Contracted Item ID is empty or not found.");

    Console.WriteLine($"Captured Random Contracted Item ID: {itemId}");

    await SearchBox.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible
    });

    await SearchBox.FillAsync(string.Empty);
    await SearchBox.FillAsync(itemId);
    await SearchBox.PressAsync("Enter");

    return itemId;
}

    public async Task HoverAndValidateContractedIconTooltip()
    {
        await ContractedIcon.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        await ContractedIcon.HoverAsync();

        await Page.WaitForTimeoutAsync(1000);

        var tooltip = Page.Locator(".qtip:visible .qtip-content");

        await tooltip.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 5000
        });

        string caption = await tooltip.InnerTextAsync();

        Console.WriteLine($"Tooltip text: {caption}");

        NUnit.Framework.Assert.That(
        caption?.Trim(),
        NUnit.Framework.Is.EqualTo("Contracted Item"));
    }

    public async Task ClickSummaryViewAsync()
    {
        await SummaryViewButton.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        await SummaryViewButton.ClickAsync();
    }

    public async Task ValidateSummaryViewContractedIconAsync()
    {
        await SummaryViewContractedIcon.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        await SummaryViewContractedIcon.HoverAsync();

        await Page.WaitForTimeoutAsync(800);

        var tooltipId = await SummaryViewContractedIcon.GetAttributeAsync("aria-describedby");

        if (string.IsNullOrEmpty(tooltipId))
            throw new Exception("Tooltip ID not found (aria-describedby is null).");

        var tooltip = Page.Locator($"#{tooltipId} .qtip-content");

        await tooltip.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 5000
        });

        var caption = await tooltip.InnerTextAsync();

        Console.WriteLine($"Summary Tooltip text: {caption}");

        Assert.That(
        caption?.Trim(),
        Is.EqualTo("Contracted Item"));
    }

    public async Task SelectItemCheckboxAsync()
    {
        await ItemCheckbox.ClickAsync();
    }

    public async Task ClickAddToFavFolderButtonAsync()
    {
        await AddFavFolBtn.ClickAsync();
    }

    public async Task<string> SelectFavoriteFolderAsync()
    {
        var dialog = Page.Locator("#dialog-add-to-favorites");

        await dialog.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        var folderList = Page.Locator("#favoriteFoldersListBox");
        await folderList.WaitForAsync();

        var folderNames = await folderList
        .Locator("option")
        .AllInnerTextsAsync();

        if (folderNames.Count == 0)
        throw new Exception("No folders available.");

        var random = new Random();
        int index = random.Next(folderNames.Count);

        string folderName = folderNames[index].Trim();

        await folderList.EvaluateAsync(
        @"(select, idx) => {
            select.selectedIndex = idx;
            select.dispatchEvent(new Event('change', { bubbles: true }));
        }",
        index);

        await Page.GetByRole(AriaRole.Button, new() { Name = "OK" })
              .Last
              .ClickAsync();

        await dialog.WaitForAsync(new()
        {
        State = WaitForSelectorState.Hidden,
        Timeout = 5000
        });

        Console.WriteLine($"Selected Favorite Folder: {folderName}");

        return folderName;
    }
public async Task ClickFavoriteFolderFromLeftPanelAsync(string folderName)
{
    await ExpandFavoriteProductsAsync();

    var folderLocator = Page.Locator(
        $"#favoriteNavItems abbr[title='{folderName}']"
    );

    await folderLocator.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 15000
    });

    await folderLocator.ClickAsync();

    Console.WriteLine($"Clicked Favorite Folder from left panel: {folderName}");
}
 public async Task ExpandFavoriteProductsAsync()
{
    var favHeader = Page.Locator("#ui-accordion-accordion-header-2");

    await favHeader.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 10000
    });

    string? expanded = await favHeader.GetAttributeAsync("aria-expanded");

    if (expanded != "true")
    {
        await favHeader.ClickAsync();
    }

    await Page.Locator("#favoriteNavItems")
              .WaitForAsync(new() { State = WaitForSelectorState.Visible });
}
public async Task FilterItemsWithContractedItemIdInFavoriteFolderAsync(
    string itemId,
    string folderName)
{
    await Filterplaceholder.FillAsync(string.Empty);
    await Filterplaceholder.FillAsync(itemId);
    await Filterplaceholder.PressAsync("Enter");

    await ContactedIconFavFolder.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 10000
    });

    await ContactedIconFavFolder.HoverAsync();

await Page.WaitForTimeoutAsync(300);

var tooltip = Page.Locator(".qtip-content:has-text('Contracted Item')");

// Wait until tooltip is attached to DOM
await tooltip.WaitForAsync(new()
{
    State = WaitForSelectorState.Attached,
    Timeout = 10000
});

// Validate tooltip text
string tooltipText = await tooltip.InnerTextAsync();

Assert.That(tooltipText.Trim(), Is.EqualTo("Contracted Item"));
}
    public async Task ClickAddToCartButtonAsync()
    {
        await addToCartBtn.ClickAsync();
        await addtoCartIcon.ClickAsync();
    }

public async Task FilterAndValidateContractedIconInCartAsync(string itemId)
{
    // 🔹 Close popup safely if present
    if (await ClosePopup.IsVisibleAsync())
    {
        await ClosePopup.ClickAsync();
        await ClosePopup.WaitForAsync(new() { State = WaitForSelectorState.Hidden });
    }

    // 🔹 Wait for cart filter
    await CartFilter.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 10000
    });

    // 🔹 Filter by item id
    await CartFilter.FillAsync(string.Empty);
    await CartFilter.FillAsync(itemId);
    await CartFilter.PressAsync("Enter");

    // 🔹 Locate filtered row (strict targeting)
    var filteredRow = Page.Locator("table#tableCart tbody tr")
        .Filter(new()
        {
            Has = Page.Locator("td.itemNumber", new() { HasText = itemId })
        })
        .First;

    await filteredRow.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 10000
    });

    // 🔹 Validate contracted icon inside that row only
    var contractedIcon = filteredRow.Locator("span.iconifiedSpecialPrice");

    await Assertions.Expect(contractedIcon).ToBeVisibleAsync();

await contractedIcon.HoverAsync();

// Small delay for tooltip animation
await Page.WaitForTimeoutAsync(300);

// Use dynamic locator (no :visible, no hardcoded id)
var tooltip = Page.Locator(".qtip-content:has-text('Contracted Item')");

// Wait until attached to DOM
await tooltip.WaitForAsync(new()
{
    State = WaitForSelectorState.Attached,
    Timeout = 10000
});

// Validate tooltip text
string tooltipText = await tooltip.InnerTextAsync();

Console.WriteLine($"Tooltip text: {tooltipText}");

Assert.That(tooltipText.Trim(), Is.EqualTo("Contracted Item"));
}

}