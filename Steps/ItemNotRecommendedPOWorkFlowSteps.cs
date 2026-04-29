using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class ItemNotRecommendedPOWorkFlowSteps
    {
        readonly Context _context;
        readonly ItemNotRecommendedPOWorkFlowsPage _itemNotRecommendedPOWorkFlowsPage;
        private ScenarioContext _scenarioContext;

        public ItemNotRecommendedPOWorkFlowSteps(Context context, ScenarioContext scenarioContext)
        {
            _context = context;
            _itemNotRecommendedPOWorkFlowsPage = new ItemNotRecommendedPOWorkFlowsPage(_context.Page!);
            _scenarioContext = scenarioContext;
        }

        [Then("Verify item not recommended icon tooltip PO Page")]
        public async Task ThenVerifyItemNotRecommendedIconTooltipPOPage()
        {
            await _itemNotRecommendedPOWorkFlowsPage.VerifyItemNotRecommendedIconTooltipPO();
        }

        [Then("Validate the Item Not Recommended Tooltip")]
        public async Task ThenValidateTooltipInSubmittedPO()
        {
            await _itemNotRecommendedPOWorkFlowsPage.ValidateTooltipInSubmittedPO();
        }
        [Then("Send PO to the Approver Sushil")]
        public async Task ThenSendPOToTheApproverSushil()
        {
            await _itemNotRecommendedPOWorkFlowsPage.SendPOForApproval();
            _scenarioContext["PONumber"] = _itemNotRecommendedPOWorkFlowsPage.SavePONumber
            ?? throw new Exception("PO Number was not captured during SendPOForApproval");
        }
       [Then(@"Validate the PO Number and Validate the Item Not Recommended Icon in Mobile")]
        public async Task ValidateItemNotRecommendedIconinmobile()
        {
            await _itemNotRecommendedPOWorkFlowsPage.ItemNotRecommendedIconinMobile();
        }

    }
}