using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class ItemNotRecommendedIconSteps
    {
        readonly Context _context;
        readonly ItemNotRecommendedIconPage _itemNotRecommendedIconPage;
        private ScenarioContext _scenarioContext;
        public ItemNotRecommendedIconSteps(Context context,ScenarioContext scenarioContext)
        {
            _context = context;
            _itemNotRecommendedIconPage = new ItemNotRecommendedIconPage(_context.Page!);
            _scenarioContext = scenarioContext;
        }
        [Then("Click on Work Area")]
        public async Task ThenClickOnWorkArea()
        {
            await _itemNotRecommendedIconPage.ClickOnWorkArea();
        }

        [Then("Search for item which is Item Not Recommended")]
        public async Task ThenSearchForItemWhichIsItemNotRecommended()
        {
            await _itemNotRecommendedIconPage.SearchForItemNotRecommended();
        }

        [Then("Verify searched item is showing in details view")]
        public async Task ThenVerifySearchedItemIsShowingInDetailsView()
        {
            await _itemNotRecommendedIconPage.VerifySearchedItemIsShowingInDetailsView();
        }

        [Then("Verify searched item is showing in summary view")]
        public async Task ThenVerifySearchedItemIsShowingInSummaryView()
        {
            await _itemNotRecommendedIconPage.VerifySearchedItemIsShowingInSummaryView();
        }

        [Then("Verify item not recommended icon tooltip and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipAndClickIcon();
        }

        [Then("Close the Recommended alternatives panel")]
        public async Task ThenCloseTheRecommendedAlternativesPanel()
        {
            await _itemNotRecommendedIconPage.CloseTheRecommendedAlternativesPanel();
        }

        [Then("Verify item not recommended icon tooltip in Summary View and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInSummaryViewAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInSummaryViewAndClickIcon();
        }

        [Then("Open the Product details popup in Summary View")]
        public async Task ThenOpenTheProductDetailsPopupInSummaryView()
        {
            await _itemNotRecommendedIconPage.OpenTheProductDetailsPopupInSummaryView();
        }

        [Then("Open the Product details popup")]
        public async Task ThenOpenTheProductDetailsPopup()
        {
            await _itemNotRecommendedIconPage.OpenTheProductDetailsPopup();
        }

        [Then("Verify item not recommended icon tooltip in product details popup and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInProductDetailsPopupAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInProductDetailsPopupAndClickIcon();
        }

        [Then("Click on Summary View tab")]
        public async Task ThenClickOnSummaryViewTab()
        {
            await _itemNotRecommendedIconPage.ClickOnSummaryViewTab();
        }

        [Then("Click on Details View tab")]
        public async Task ThenClickOnDetailsViewTab()
        {
            await _itemNotRecommendedIconPage.ClickOnDetailsViewTab();
        }

        [Then("Close the popup Shopping Cart Welcome popup")]
        public async Task ThenCloseThePopupShoppingCartWelcomePopup()
        {
            await _itemNotRecommendedIconPage.CloseThePopupShoppingCartWelcomePopup();
        }

        [Then("Verify item not recommended icon tooltip in cart page and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInCartPageAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInCartPageAndClickOnIcon();
        }

        [Then("Verify recommended alternatives footer text is visible")]
        public async Task ThenVerifyRecommendedAlternativesFooterTextIsVisible()
        {
            await _itemNotRecommendedIconPage.VerifyRecommendedAlternativesFooterTextIsVisible();
        }

        [Then("Click any Add to Punchout List button")]
        public async Task ThenClickAnyAddToPunchoutListButton()
        {
            await _itemNotRecommendedIconPage.ClickAnyAddToPunchoutListButton();
        }

        [Then("Click on Save in the panel")]
        public async Task ThenClickOnSaveInThePanel()
        {
            await _itemNotRecommendedIconPage.ClickOnSaveInThePanel();
        }

        [Then("Click on Punchout to Order button")]
        public async Task ThenClickOnPunchoutToOrderButton()
        {
            await _itemNotRecommendedIconPage.ClickOnPunchoutToOrderButton();
        }

        [Then("Close the Punchout tab and return to the main page")]
        public async Task ThenCloseThePunchoutTabAndReturnToTheMainPage()
        {
            await _itemNotRecommendedIconPage.ClosePunchoutTabAndReturnToMainPage();
        }

        [Then("Validate the original line item is deleted from the Shopping Cart page")]
        public async Task ThenValidateTheOriginalLineItemIsDeletedFromTheShoppingCartPage()
        {
            await _itemNotRecommendedIconPage.ValidateOriginalLineItemDeletedFromCart();
        }

        [Then("Click All Suppliers and select Tron Ranch Supplier")]
        public async Task ThenClickAllSuppliersAndSelectTronRanchSupplier()
        {
            await _itemNotRecommendedIconPage.ClickAllSuppliersAndSelectTronRanchSupplier();
        }

        [Then("Click Filter By and search for items with Item Not Recommended")]
        public async Task ThenFilterTheItemsWithItemNotRecommended()
        {
            await _itemNotRecommendedIconPage.FilterTheItemsWithItemNotRecommended();
        }

        [Then("Verify item not recommended icon tooltip in List View and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInListViewAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInListViewAndClickIcon();
        }

        [Then("Click on List View tab")]
        public async Task ThenClickOnListViewTab()
        {
            await _itemNotRecommendedIconPage.ClickOnListViewTab();
        }

        [Then("Verify item not recommended icon tooltip in Picture View and click on icon")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInPictureViewAndClickOnIcon()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInPictureViewAndClickIcon();
        }

        [Then("Verify item not recommended icon tooltip in Item Information panel")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipInItemInformationPanel()
        {
            await _itemNotRecommendedIconPage.VerifyItemNotRecommendedTooltipInItemInformationPanel();
        }

        [Then("Click on Close button the Recommended alternatives panel")]
        public async Task ThenClickOnCloseButtonTheRecommendedAlternativesPanel()
        {
            await _itemNotRecommendedIconPage.PanelCloseButton();
        }
    }


}
