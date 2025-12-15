using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;
using System.Collections;
using SpecFlowProject.BusinessObjects;
using TechTalk.SpecFlow.Infrastructure;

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
            await _viewhostedcatalogPage.AddtoCart();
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
    }
}    