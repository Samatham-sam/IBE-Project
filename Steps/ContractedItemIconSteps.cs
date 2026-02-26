using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class ContractedItemIconSteps
    {
        private readonly Context _context;
        private readonly ContractedItemIconPage _page;
        private readonly ScenarioContext _scenarioContext;

        private string _selectedFolderName = string.Empty;

        public ContractedItemIconSteps(
            Context context,
            ScenarioContext scenarioContext)
        {
            _context = context;
            _scenarioContext = scenarioContext;
            _page = new ContractedItemIconPage(_context.Page!);
        }

        [Then(@"Copy the contracted item id and search it in the Search Products searchbox")]
        public async Task CopyTheContractedItemIdAndSearchIt()
        {
            string itemId =
                await _page.CopyContractedItemIdAndSearch();

            _scenarioContext["ContractedItemId"] = itemId;
        }

        [Then(@"Verify contracted icon and validate tooltip")]
        public async Task HoverOnContractedIconAndValidateTooltip()
        {
            await _page.HoverAndValidateContractedIconTooltip();
        }

        [Then(@"Click on Summary view button")]
        public async Task ClickOnSummaryView()
        {
            await _page.ClickSummaryViewAsync();
        }

        [Then(@"Verify contracted icon and validate tooltip on Summary View Page")]
        public async Task ValidateTheSummaryViewPageContractedIcon()
        {
            await _page.ValidateSummaryViewContractedIconAsync();
        }

        [Then(@"Select the item checkbox")]
        public async Task SelectTheItemCheckbox()
        {
            await _page.SelectItemCheckboxAsync();
        }

        [Then(@"Click on Add to Favorite Folder button")]
        public async Task ClickOnAddToFavFolderButton()
        {
            await _page.ClickAddToFavFolderButtonAsync();
        }

        [Then(@"Select Favorite Folder")]
        public async Task SelectFavoriteFolder()
        {
            _selectedFolderName =
                await _page.SelectFavoriteFolderAsync();
        }

        [Then(@"Select the Favorite Folder From the Left side Panel")]
        public async Task SelectFavoriteFolderFromLeftPanel()
        {
            await _page.ClickFavoriteFolderFromLeftPanelAsync(
                _selectedFolderName);
        }

[Then(@"Filter the item and Verify contracted item icon tooltip")]
public async Task FilterItemsWithContractedItemIdInFavoriteFolder()
{
    string? itemId =
        _scenarioContext["ContractedItemId"] as string;

    if (string.IsNullOrWhiteSpace(itemId))
        throw new Exception("ContractedItemId not found.");

    await _page
        .FilterItemsWithContractedItemIdInFavoriteFolderAsync(itemId, _selectedFolderName);
}

        [Then(@"Click on Add to Cart button")]
        public async Task ClickOnAddToCartButton()
        {
            await _page.ClickAddToCartButtonAsync();
        }

        [Then(@"Close popup and Filter the item Validate the contracted icon in cart page")]
        public async Task FilterAndValidateContractedIconInCart()
        {
            string? itemId =
                _scenarioContext["ContractedItemId"] as string;

            if (string.IsNullOrWhiteSpace(itemId))
                throw new Exception("ContractedItemId not found.");

            await _page.FilterAndValidateContractedIconInCartAsync(itemId);
        }
    }
}