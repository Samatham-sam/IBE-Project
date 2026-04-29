using System.Threading.Tasks;
using SpecFlowProject.Hooks;
using SpecFlowProject.Pom;
using TechTalk.SpecFlow;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class AlternativePanelSteps
    {
        private readonly AlternativePanelPage _alternativePanelPage;

        public AlternativePanelSteps(Context context, ScenarioContext scenarioContext)
        {
            _alternativePanelPage = new AlternativePanelPage(context.Page!, scenarioContext);
        }

        [Then("Click on Review all contracted Alternatives button")]
        public async Task ThenClickOnReviewAllContractedAlternativesButton()
        {
            await _alternativePanelPage.ClickReviewAllContractedAlternativesButton();
        }

        [Then("Click on Download button in the panel")]
        public async Task ThenClickOnDownloadButtonInThePanel()
        {
            await _alternativePanelPage.ClickDownloadButton();
        }

        [Then("Validate the downloaded file with the data in the panel")]
        public async Task ThenValidateTheDownloadedFileWithTheDataInThePanel()
        {
            await _alternativePanelPage.ValidateDownloadedFileWithPanelData();
        }

        [Then("Validate the downloaded file with the data in the panel after saving the changes")]
        public async Task ThenValidateTheDownloadedFileWithTheDataInThePanelAfterSavingTheChanges()
        {
            await _alternativePanelPage.ValidateDownloadedFileWithPanelDataAfterSavingChanges();
        }

        [Then("Add another line item to PO page")]
        public async Task ThenAddAnotherLineItem()
        {
            await _alternativePanelPage.AddAnotherLineItem();
        }

        [Then("Click on Supplier level Download button in the panel")]
        public async Task ClickOnSupplierLevelDownloadButtonInThePanel()
        {
            await _alternativePanelPage.SupplierLevelDownloadButton();
        }

        [Then("Validate the downloaded file with the data in the panel for Supplier level Download")]
        [Then("Validate the downloaded file with the data in the panel for Supplier level")]
        public async Task ThenValidateTheDownloadedFileWithTheDataInThePanelForSupplierLevelDownload()
        {
            await _alternativePanelPage.DownloadedFileWithPanelDataForSupplierLevelDownload();
        }

    }
}
