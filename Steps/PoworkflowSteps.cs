using Microsoft.Playwright;
using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;
using SpecFlowProject.BusinessObjects;
using TechTalk.SpecFlow.Infrastructure;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class PoworkflowSteps
    {
        private readonly Context _context;
        private readonly PoworkflowsPage _poworkflowpage;
        private readonly ScenarioContext _scenarioContext;

        public PoworkflowSteps(Context context, ScenarioContext scenarioContext)
        {
            _context = context;
            _poworkflowpage = new PoworkflowsPage(_context.Page!);
            _scenarioContext = scenarioContext;
        }

        [Then(@"Click Create PO For Selected button")]
        public async Task CreatePOButton()
        {
            await _poworkflowpage.Createpobutton();
        }

        [Then(@"Validate the tooltip")]
        public async Task Tooltipvalidate()
        {
            await _poworkflowpage.Tooltipvalidation();
        }

        [Then(@"Copy PO Number and Click Submit button")]
        public async Task Submitbtn()
        {
            await _poworkflowpage.submitbtn();
            _scenarioContext["PONumber"] = _poworkflowpage.SavedPONumber
            ?? throw new Exception("PO Number was not captured during submitbtn");
        }

        [Then(@"Select Online PO and Filter the PO Number")]
        public async Task Filterpo()
        {
            await _poworkflowpage.FilterPONum();
        }

        [Then(@"Accept the PO")]
        public async Task Acceptpo()
        {
            await _poworkflowpage.AcceptPO();
        }

        [Then(@"Expand Invoice Manager And Enter View Invoice")]
        public async Task ExpandInvoiceManagerAndEnter()
        {
            await _poworkflowpage.ExpandInvoicePage();
            await _poworkflowpage.EnterViewInvoices();
        }

        [Then(@"Enter Mandatory Fields, Complete Invoice and Close PO")]
        public async Task ClosePO()
        {
            await _poworkflowpage.ClosePOFunc((CommonContext)_scenarioContext["commonContext"]);
        }

        [Then(@"Accept the PO for Offline")]
        public async Task AcceptOfflinePO()
        {
            await _poworkflowpage.Acceptofflinepo();
        }

        [Then(@"Expand Pending Approval and Filter the PO")]
        public async Task PendingApproval()
        {
            if (!_scenarioContext.TryGetValue("PONumber", out string savedPONumber) ||
                string.IsNullOrWhiteSpace(savedPONumber))
            {
                throw new Exception("PONumber is missing from ScenarioContext.");
            }
            await _poworkflowpage.Pendingapproval(savedPONumber);
        }

       [Then(@"Expand Invoice Manager And Enter View Invoice in Offline")]
        public async Task OfflineInvoice()
        {
            await _poworkflowpage.ExpandInvoicePage();
            await _poworkflowpage.Offlineinvoice();
        }

        [Then(@"Decline the PO")]
        public async Task Decline()
        {
            await _poworkflowpage.Declinefun();
        }

        [Then(@"Send PO to the Approver")]
        public async Task Sendpotoapprover()
        {
            var savedPONumber = await _poworkflowpage.Approver();
            if (string.IsNullOrWhiteSpace(savedPONumber))
                throw new Exception("PO number was not captured in Approver method.");
            _scenarioContext["PONumber"] = savedPONumber;
            Console.WriteLine($"Saved PO Number: {savedPONumber}");
        }

        [Then(@"Expand Online PO's and Filter the PO in Declined")]
        public async Task DeclinedFolderinOnline()
        {
            var poNumber = _scenarioContext["PONumber"]?.ToString();
            await _poworkflowpage.DeclinedFolder(poNumber);
        }

        [Then(@"Expand Online PO's and Filter the PO in Rejected")]
        public async Task RejectedFolderinOnline()
        {
            var poNumber = _scenarioContext["PONumber"]?.ToString();
            await _poworkflowpage.RejectedFolder(poNumber);
        }
        [Then(@"Send PO to the Approver from Offline")]
        public async Task Approveroffline()
        {
            await _poworkflowpage.ApproverOffline();
        }

        [Then(@"Expand Offline PO's and Filter the PO in Declined")]
        public async Task DeclinedFolderinOffline()
        {
            await _poworkflowpage.DeclinedFolderinoffline();
        }

        [Then(@"Validate the tooltip for closed state")]
        public async Task Closedtootip()
        {
            await _poworkflowpage.Closedstatetooltip();
        }

        [Then(@"Navigate to Offline PO's and Filter the PO in Declined")]
        public async Task Declinedstatusinoffline()
        {
            await _poworkflowpage.DeclinedStatusinOffline();
        }

        [Then(@"Reject the PO")]
        public async Task Rejectpo()
        {
            await _poworkflowpage.RejectedPO();
        }

        [Then(@"Navigate to the Rejcted and Filter the PO Number")]
        public async Task Rejectpofilter()
        {
            await _poworkflowpage.RejectedPOFilter();
        }

        [Then(@"Click on Online Suppliers button and Click the PO Number")]
        public async Task FilterMobileinOnline()
        {
            await _poworkflowpage.FilterMobile();
        }

        [Then(@"Validate the PO Number and Validate the Contracted Icon in Mobile")]
        public async Task ValidateContractedIconinmobile()
        {
            await _poworkflowpage.ContractedIconinMobile();
        }

        [Then(@"Click on Offline Suppliers button and Click the PO Number")]
        public async Task FilterMobileinOffline()
        {
            await _poworkflowpage.FilterMobileOffline();
        }

        [Then(@"Capture the Catalog Name")]
        public async Task Catalognamecaptured()
        {
            string selectedCatalogName = await _poworkflowpage.GetSelectedCatalogName();
            _scenarioContext["SelectedCatalogName"] = selectedCatalogName;
        }

        [Then(@"In the ShoppingCart Page if any catalog is selected then select only the catalog which was selected items")]
        public async Task ValidateinShoppingCart()
        {
            string selectedCatalogName = _scenarioContext["SelectedCatalogName"].ToString()!;
            await _poworkflowpage.Oneormoresuppliers(selectedCatalogName);
        }

        [Then(@"Capture the Supplier Name")]
        public async Task Supplier()
        {
            string selectedSupplierName = await _poworkflowpage.SupplierName();
            _scenarioContext["SelectedSupplierName"] = selectedSupplierName;
        }

        [Then(@"In the ShoppingCart Page if any supplier is selected then select only the supplier which was selected items")]
        public async Task OfflineSupplierName()
        {
            string selectedSupplierName = _scenarioContext["SelectedSupplierName"].ToString()!;
            await _poworkflowpage.Oneormoresuppliersforoffline(selectedSupplierName);
        }
    }
}