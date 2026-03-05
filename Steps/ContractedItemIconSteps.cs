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
        private readonly ContractedItemIconPage _page;
        private readonly ScenarioContext _scenarioContext;

        private const string ItemKey = "ContractedItemId";
        private string _selectedFolderName = string.Empty;

        public ContractedItemIconSteps(Context context, ScenarioContext scenarioContext)
        {
            _page = new ContractedItemIconPage(context.Page!);
            _scenarioContext = scenarioContext;
        }

        [Then(@"Copy the contracted item id and search it in the Search Products searchbox")]
        public async Task CopyContractedItemIdAndSearch()
        {
            _scenarioContext[ItemKey] = await _page.CopyContractedItemIdAndSearch();
        }

        [Then(@"Verify contracted icon and validate tooltip")]
        public async Task ValidateDetailViewIcon()
        {
            await _page.ValidateDetailViewContractedIcon();
        }

        [Then(@"Click on Summary view button")]
        public async Task ClickSummaryView()
        {
            await _page.ClickSummaryViewAsync();
        }

        [Then(@"Verify contracted icon and validate tooltip on Summary View Page")]
        public async Task ValidateSummaryViewIcon()
        {
            await _page.ValidateSummaryViewContractedIconAsync();
        }

        [Then(@"Select the item checkbox")]
        public async Task SelectItemCheckbox()
        {
            await _page.SelectItemCheckboxAsync();
        }

        [Then(@"Click on Add to Favorite Folder button")]
        public async Task ClickAddToFavorite()
        {
            await _page.ClickAddToFavoriteAsync();
        }

        [Then(@"Select Favorite Folder")]
        public async Task SelectFavoriteFolder()
        {
            _selectedFolderName = await _page.SelectFavoriteFolderAsync();
        }

        [Then(@"Select the Favorite Folder From the Left side Panel")]
        public async Task OpenFavoriteFolder()
        {
            await _page.OpenFavoriteFolderFromLeftPanelAsync(_selectedFolderName);
        }

        [Then(@"Filter the item and Verify contracted item icon tooltip")]
        public async Task ValidateFavoriteFolderIcon()
        {
            if (!_scenarioContext.TryGetValue(ItemKey, out string itemId))
                throw new Exception("ContractedItemId not found in ScenarioContext.");

            await _page.FilterAndValidateInFavoriteFolderAsync(itemId);
        }
        [Then(@"Filter the item and Verify contracted item icon tooltip in Details View Page")]
        public async Task ValidateDetailsViewIconInFavoriteFolder()
        {
            if (!_scenarioContext.TryGetValue(ItemKey, out string itemId))
                throw new Exception("ContractedItemId not found in ScenarioContext.");

            await _page.FilterAndValidateInDetailsViewOfFavoriteFolderAsync(itemId);
        }

        [Then(@"Click on Add to Cart button")]
        public async Task ClickAddToCart()
        {
            await _page.ClickAddToCartAsync();
        }

        [Then(@"Close popup and Filter the item Validate the contracted icon in cart page")]
        public async Task ValidateCartIcon()
        {
            if (!_scenarioContext.TryGetValue(ItemKey, out string itemId))
                throw new Exception("ContractedItemId not found in ScenarioContext.");

            await _page.FilterAndValidateContractedIconInCartAsync(itemId);
        }

        [Then(@"Click on Description Hyperlink in details view")]
        public async Task ClickDescriptionHyperlink()
        {
            await _page.ClickDescriptionHyperlinkAsync();
        }
        [Then(@"Verify contracted icon and validate tooltip in product details page")]
        public async Task ValidateProductDetailsContractedIcon()
        {
            await _page.ValidateProductDetailsContractedIconAsync();
        }
        [Then(@"Click on Description Hyperlink in details view from cart page")]
        public async Task ClickDescriptionHyperlinkFromCart()
        {
            await _page.ClickDescriptionHyperlinkFromCartAsync();
        }

    }
}