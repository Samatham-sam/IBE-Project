using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;
using System.Collections;
using SpecFlowProject.BusinessObjects;
using TechTalk.SpecFlow.Infrastructure;
using System.Runtime.CompilerServices;

namespace SpecFlowProject.Steps
{
    [Binding]
    public class ViewCatalogItemsSteps
    {
        readonly Context _context;
        readonly ViewCatalogItemsPage _viewhostedcatalogPage;
        private ScenarioContext _scenarioContext;
        public ViewCatalogItemsSteps(Context context,ScenarioContext scenarioContext)
        {
            _context = context;
            _viewhostedcatalogPage = new ViewCatalogItemsPage(_context.Page!);
            _scenarioContext = scenarioContext;
        }

        [Then(@"Click All Suppliers and Select Hosted Catalog")]
        public async Task  SelectHostedcatalog()
        {
            await _viewhostedcatalogPage.Selectedhostedcatalog();
        }
        private async Task VerifyGrids(Table table){
            foreach(TableRow row in table.Rows){
               string column = row["columns"];
               await _viewhostedcatalogPage.VerifyDataGrid(column);
            }
        }
        [Then(@"Verify the Column Headers for Hosted Catalog")]
        public async Task Verifycolumnheader(Table table)
        {
            await VerifyGrids(table);
        }
        [Then(@"Select One or more Checkbox")]
        public async Task Allcheckbox()
        {
            await _viewhostedcatalogPage.Checkboxbtn();
        }
        [Then(@"Click Add to Favorites button")]
        public async Task AddtoFavorites()
        {
            await _viewhostedcatalogPage.Addtofavorites();
        }
        [Then(@"Validate the items in the in the Favorite Products")]
        public async Task FavoriteIcon()
        {
            await _viewhostedcatalogPage.ValidateFavoriteIcon();
        }
        [Then(@"Click Add to Cart button")]
        public async Task AddtoCart()
        {
            await _viewhostedcatalogPage.AddtoCartfun();
        }
        [Then(@"Select Description Hyperlink button")]
        public async Task Descriptionlinkbtn()
        {
            await _viewhostedcatalogPage.DescriptionLinkBtn();
        }
        [Then(@"Select Catalog Functionality")]
        public async Task SelectCatalog()
        {
            await _viewhostedcatalogPage.SelectedCatalog();
        }
        [Then(@"Filter By Functionality")]
        public async Task Filterby()
        {
            await _viewhostedcatalogPage.Filterbytext();
        }
        [Then(@"Validate the items in the Shopping Cart page")]
        public async Task Validateitemsincart()
        {
            await _viewhostedcatalogPage.Validateitemsinaddtocart();
        }
        [Then(@"Click Add to Favorites button in the description panel")]
        public async Task AddtoFavoritesbtn()
        {
            await _viewhostedcatalogPage.Addtofavoritesbtnindesc();
        }
        [Then(@"Validate the items which are added to Add to Favorites in the panel")]
        public async Task ValidateAddtoFavoritesindesc()
        {
            await _viewhostedcatalogPage.ValidateAddtoFavindesc();
        }
        [Then(@"Click Add to Cart button in the description panel")]
        public async Task AddtoCartbtnindesc()
        {
            await _viewhostedcatalogPage.Addtocartbtnindescription();
        }
        [Then(@"Validate the Items in the Add to Cart page")]
        public async Task Cartitemsvalidation()
        {
            await _viewhostedcatalogPage.CartItemsValidation();
        }
        [Then(@"Click Picture View Tab")]
        public async Task Pictureview()
        {
            await _viewhostedcatalogPage.Pictureviewtab();
        }
        [Then(@"Select Checkbox")]
        public async Task Selectcheckbox()
        {
            await _viewhostedcatalogPage.Selectcheckboxinpictureview();
        }
        [Then(@"Select View Info button")]
        public async Task Viewinfo()
        {
            await _viewhostedcatalogPage.ViewInfobtn();
        }
        [Then(@"Select Offline Suppliers")]
        public async Task OfflineSupplier()
        {
            await _viewhostedcatalogPage.OfflineSuppliers();
        }
        [Then(@"Click Edit button")]
        public async Task Editbtn()
        {
            await _viewhostedcatalogPage.Editbutton();
        }
        [Then(@"Enter the Values in all fields")]
        public async Task Entervalues()
        {
            var enteredValues = await _viewhostedcatalogPage.Valuesenter();
            _scenarioContext["EnteredItemValues"] = enteredValues;
        }
        [Then(@"Click Save button")]
        public async Task Savebutton()
        {
            await _viewhostedcatalogPage.Savebtnfun();
        }
        [Then(@"Validate the values in the Item Information panel")]
        public async Task Validatevaluesiniteminformation()
        {
            var expected = (CommonContext)_scenarioContext["EnteredItemValues"];
            await _viewhostedcatalogPage.ValidateValuesinItemInformation(expected);
        }
        [Then(@"Validate the values in the List View Grid")]
        public async Task Validatevaluesinlistview()
        {
            var expected = (CommonContext)_scenarioContext["EnteredItemValues"];
            await _viewhostedcatalogPage.Validatevaluesinlistview(expected);
        }
        [Then(@"Validate the Contracted Items")]
        public async Task ValidateContractedItems()
        {
            await _viewhostedcatalogPage.ValidateOnlyContractedItems();
        }
        [Then(@"Validate the Filters value")]
        public async Task ValidateFilters()
        {
            await _viewhostedcatalogPage.Filtersvalidation();
        }
        [Then(@"Create Buyers Owned Folder")]
        public async Task AddNewOwnedFolder()
        {
            await _viewhostedcatalogPage.AddNewOwnedFolder((CommonContext)_scenarioContext["commonContext"]);
        }
        [Then(@"Validate the Item Image Information panel")]
        public async Task ItemImage()
        {
            await _viewhostedcatalogPage.ItemImagepanel();
        }
        [Then(@"Select the Attribute and Validate the Attributes in the Attribute Column")]
        public async Task SelectAttribute()
        {
            await _viewhostedcatalogPage.ValidateAllAttributeFiltersAsync();
        }
        [Then(@"Click on Sortby Functionality and Validation")]
        public async Task Sortbyfun()
        {
            await _viewhostedcatalogPage.Sortbyfunctionalityandvalidation();
        }
    }
}    