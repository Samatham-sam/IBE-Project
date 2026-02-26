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

    public async Task<string> CopyContractedItemIdAndSearch()
    {
        await FirstRowItemId.WaitForAsync(new()
        {
            State = WaitForSelectorState.Visible,
            Timeout = 15000
        });

        string itemId = (await FirstRowItemId.InnerTextAsync())?.Trim();

        if (string.IsNullOrWhiteSpace(itemId))
            throw new Exception("Contracted Item ID is empty or not found.");

        Console.WriteLine($"Captured Contracted Item ID: {itemId}");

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

    await Page.WaitForTimeoutAsync(800);

    var tooltipId = await ContactedIconFavFolder
        .GetAttributeAsync("aria-describedby");

    if (string.IsNullOrEmpty(tooltipId))
        throw new Exception("Tooltip not triggered. aria-describedby is null.");

    var tooltip = Page.Locator($"#{tooltipId} .qtip-content");

    await tooltip.WaitForAsync(new()
    {
        State = WaitForSelectorState.Visible,
        Timeout = 5000
    });

    var tooltipText = await tooltip.InnerTextAsync();

    Assert.That(
        tooltipText?.Trim(),
        Is.EqualTo("Contracted Item"));
}
}