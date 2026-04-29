using Microsoft.Playwright;
using System.Collections;
using SpecFlowProject.BusinessObjects;
using DocumentFormat.OpenXml.InkML;
using NUnit.Framework;

namespace SpecFlowProject.Pom
{
    public class Common : Base
    {
        public Common(IPage page) : base(page) { }
        private ILocator username => Page.Locator("input[id='UserName']");
        private ILocator password => Page.Locator("input[id='Password']");   
        private ILocator loginSubmit => Page.Locator("button[id='logonButton1']");    
        //private ILocator notNowButton => Page.GetByRole(AriaRole.Button, new() { Name = "Not Now" });
        private ILocator notNowButton => Page.Locator("button:has-text('Not Now')");
        private ILocator welcomeDialog => Page.Locator("div[role='dialog']:has(span.ui-dialog-title:has-text('Welcome to iBuyEfficient!'))").First;
        private ILocator welcomeDialogCloseIcon => welcomeDialog.Locator("a.ui-dialog-titlebar-close").First;
        private ILocator logOffButton => Page.Locator("#footerContainer > div > button");
        private ILocator proxyLogOffButton => Page.Locator("a[href='/Account/RemoveProxyUser']");
        private ILocator workArea => Page.Locator("a[href='/Buyer/Home/WorkArea']");
        private ILocator _searchUser => Page.FrameLocator("#classicAspContainer>iframe").Locator("td:nth-child(2) > input[type=text]");
        private ILocator _searchUserClick => Page.FrameLocator("#classicAspContainer>iframe").Locator("td:nth-child(4) > a > img");
        private ILocator _exportExcel => Page.FrameLocator("#v4Container").GetByText("Export to Excel...");
        private ILocator _tableHeader => Page.FrameLocator("#v4Container").Locator("#viewPeriodCheckbookTable .k-grid-header .k-grid-header-wrap thead tr:last-child");
        private ILocator _tableBody => Page.FrameLocator("#v4Container").Locator("#viewPeriodCheckbookTable table tbody");
        private ILocator _clearFilter => Page.FrameLocator("#v4Container").GetByRole(AriaRole.Button, new() { Name = "Clear Filters" });
        private ILocator _excelDepSelect => Page.FrameLocator("#v4Container").Locator(".k-popup > .k-treeview > .k-treeview-lines > .k-treeview-item:nth-child(1)");
        private ILocator _excelDepSelectCurr => _excelDepSelect.Locator(".k-treeview-group > .k-treeview-item:nth-child(1)");
       
        private ILocator hasLevels => Page.FrameLocator("#classicAspContainer>iframe").Locator("input[type='radio']:checked ~ a");
        private ILocator changeUserFirstUser(string user) => Page.FrameLocator("#classicAspContainer>iframe").Locator("form table:nth-child(3) font:has-text('"+user+"') input").Nth(0);

        private ILocator changeUserParentUser => Page.FrameLocator("#classicAspContainer>iframe").Locator("input[type='radio']").Nth(0);

        private ILocator changeUserBtn => Page.FrameLocator("#classicAspContainer>iframe").Locator("#btnUser");
        private ILocator recalledAction => Page.Locator("#actionButtonContainer div");
        private ILocator declinedAction => Page.Locator("#actionButtonContainer div:nth-child(2)");
        private ILocator reOpenAction => Page.Locator("#actionButtonContainer div").Nth(0);
        private ILocator buttonConfirm => Page.Locator("#btnConfirm");
        private ILocator totalPOs => Page.Locator("#offlinePONavItems li:nth-child(2)");
        private ILocator searchPO => Page.Locator("#po-search-box");
        private ILocator searchPObtn => Page.Locator("#apply-search-box");
        private ILocator selectPO => Page.Locator(".k-grid-content tr:nth-child(1) td:nth-child(2) a");
        private ILocator continuebtn => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable.ui-dialog-buttons div:nth-child(11) div button:nth-child(1)");
        //Open the Application url

        private ILocator loginError => Page.Locator(".validation-summary-errors");
        public async Task OpenApplicationUrl()
        {
            PageGotoOptions pg =  new PageGotoOptions();
            pg.Timeout = 0;
            await Page.GotoAsync(TestContext.Parameters["EnvUrl"]!,pg);          
            await Assertions.Expect(Page).ToHaveURLAsync(Page.Url);
        }
        public async Task OpenMobileApplicationUrl()
        {
            PageGotoOptions pg =  new PageGotoOptions();
            pg.Timeout = 0;
            await Page.GotoAsync(TestContext.Parameters["MobileEnvUrl"]!,pg);          
            await Assertions.Expect(Page).ToHaveURLAsync(Page.Url);
        }
        private async Task LoginUser(string username1,string password1,bool state = false){
            await username.FillAsync(username1);
            await password.FillAsync(password1);
            await loginSubmit.ClickAsync();
            if(await IsVisibleAsync(loginError,1000,5)){
                Assert.Fail(username1+" login failed");
                await Assertions.Expect(loginError).ToBeHiddenAsync();
            }
        }
        //Enter the credentials and login in to the Application
		public async Task Login()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["UserName"]!,TestContext.Parameters["Password"]!,true);
            }
        }
        public async Task SupplierCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["SupplierUserName"]!,TestContext.Parameters["SupplierPassword"]!,true);
            }
        }
        public async Task VpCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["VPUserName"]!,TestContext.Parameters["VPPassword"]!,true);
            }
        }
        public async Task SuperAdminCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["SuperAdminUserName"]!,TestContext.Parameters["SuperAdminPassword"]!,true);
            }
        }
        public async Task TornRanchSupplierCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["TornRanchSupplierUserName"]!,TestContext.Parameters["TornRanchSupplierPassword"]!,true);
            }
        }

        public async Task SushilIsraniRegionApproverCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["ApproverUserName"]!,TestContext.Parameters["ApproverPassword"]!,true);
            }
        }

        public async Task DemoAdminCredentials()
        {
            if(await IsVisibleAsync(username)){
             await LoginUser(TestContext.Parameters["DemoAdminUserName"]!,TestContext.Parameters["DemoAdminPassword"]!,true);
            }
        }
        public async Task HomePageLoaded()
        {
            if (await IsVisibleAsync(welcomeDialog, 500, 10))
            {
                if (await notNowButton.IsVisibleAsync())
                {
                    await notNowButton.ClickAsync();
                }
                else if (await welcomeDialogCloseIcon.IsVisibleAsync())
                {
                    await welcomeDialogCloseIcon.ClickAsync();
                }

                await welcomeDialog.WaitForAsync(new() { State = WaitForSelectorState.Hidden, Timeout = 10_000 });
            }
        }
        public async Task LogOffClick()
        {
            if(await IsVisibleAsync(logOffButton,100,5)){
                await logOffButton.ClickAsync();
            }
        }
    }
}
