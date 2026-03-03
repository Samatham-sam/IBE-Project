using SpecFlowProject.Hooks;
using SpecFlowProject.Pom;
using TechTalk.SpecFlow;
using SpecFlowProject.BusinessObjects;
using System.Collections;
using NUnit.Framework;


namespace SpecFlowProject.Steps
{
    [Binding]
    public class CommomSteps
    {
        private ScenarioContext _scenarioContext;
        readonly Context _context;
        readonly Common common;

        public CommomSteps(Context context,ScenarioContext scenarioContext)
        {
            _context = context;
             common = new Common(_context.Page!);
            _scenarioContext = scenarioContext;
        }

        [Given(@"Open the Web url")]
        public async Task OpenApplication()
        {
            await common.OpenApplicationUrl();
            _scenarioContext["commonContext"] = new CommonContext();
        }
        [Then(@"Open the Mobile Web url")]
        public async Task MobileApplication()
        {
            await common.OpenMobileApplicationUrl();
            _scenarioContext["commonContext"] = new CommonContext();
        }
        [Then(@"Login to site with username and password")]
        public async Task LoginIntoApplication()
        {
            await common.Login();
        }
        [Then(@"Login to site with supplier credentials")]
        public async Task SupplierLogin()
        {
            await common.SupplierCredentials();
        }
        [Then(@"Login to site with Vice President credentials")]
        public async Task VPCredentials()
        {
            await common.VpCredentials();
        }
        [Then(@"HomePage Loaded")]
        public async Task NotNowpopup()
        {
           await common.HomePageLoaded();
        }
        [Then(@"logoff")]
        public async Task logout()
        {
            await common.LogOffClick();
        }
    }
}
