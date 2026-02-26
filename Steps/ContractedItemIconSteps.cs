using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;
using System.Threading.Tasks;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class ContractedItemIconSteps
    {
        private readonly Context _context;
        private readonly ContractedItemIconPage _contracteditemiconPage;
        private readonly ScenarioContext _scenarioContext;

        private string _selectedFolderName = string.Empty;

        public ContractedItemIconSteps(Context context, ScenarioContext scenarioContext)
        {
            _context = context;
            _scenarioContext = scenarioContext;
            _contracteditemiconPage = new ContractedItemIconPage(_context.Page!);
        }

        [Then(@"Copy the contracted item id and search it")]
        public async Task CopyTheContractedItemIdAndSearchIt()
        {
            var itemId = await _contracteditemiconPage.CopyContractedItemIdAndSearch();
            _scenarioContext["ContractedItemId"] = itemId;
        }

        [Then(@"Hover on contracted icon and validate tooltip")]
        public async Task HoverOnContractedIconAndValidateTooltip()
        {
            await _contracteditemiconPage.HoverAndValidateContractedIconTooltip();
        }

        [Then(@"Click on Summary view button")]
        public async Task ClickOnSummaryView()
        {
            await _contracteditemiconPage.ClickSummaryViewAsync();
        }

        [Then(@"Validate the Summary view page contracted icon")]
        public async Task ValidateTheSummaryViewPageContractedIcon()
        {
            await _contracteditemiconPage.ValidateSummaryViewContractedIconAsync();
        }

        [Then(@"Select the item checkbox")]
        public async Task SelectTheItemCheckbox()
        {
            await _contracteditemiconPage.SelectItemCheckboxAsync();
        }

        [Then(@"Click on Add to Favorite Folder button")]
        public async Task ClickOnAddToFavFolderButton()
        {
            await _contracteditemiconPage.ClickAddToFavFolderButtonAsync();
        }

        [Then(@"Select Favorite Folder")]
        public async Task SelectFavoriteFolder()
        {
            _selectedFolderName =
                await _contracteditemiconPage.SelectFavoriteFolderAsync();
        }

        [Then(@"Select the Favorite Folder From the Left side Panel")]
        public async Task SelectFavoriteFolderFromLeftPanel()
        {
            await _contracteditemiconPage.ClickFavoriteFolderFromLeftPanelAsync(_selectedFolderName);
        }

        [Then(@"Filter the items with contracted item validate the contracted icon")]
        public async Task FilterItemsWithContractedItemIdInFavoriteFolder()
        {
            var itemId = _scenarioContext["ContractedItemId"] as string;

            if (string.IsNullOrWhiteSpace(itemId))
            throw new Exception("ContractedItemId not found in ScenarioContext.");

            await _contracteditemiconPage.FilterItemsWithContractedItemIdInFavoriteFolderAsync(itemId, _selectedFolderName);
        }
    }
}