using Microsoft.Playwright;
using SpecFlowProject.BusinessObjects;
using System.Globalization;
using TechTalk.SpecFlow;
using NUnit.Framework;
using System.Collections;
using System.Text.Json;
using ClosedXML.Excel;
using Newtonsoft.Json.Linq;
using TechTalk.SpecFlow.Infrastructure;
using System.Text.Json.Nodes;
using System.Reflection.Metadata.Ecma335;
using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace SpecFlowProject.Pom
{
    public class Base
    {
        protected readonly IPage Page;

        public Base(IPage page)
        {
            Page = page;
        }
        public IPage GetPage() => Page;
        protected ILocator _marketPlaceLink => Page.Locator("h2:has-text('Marketplace')").Nth(0);
        protected ILocator _AllSuppliers => Page.Locator("#category-list > li:nth-child(1)");
        protected ILocator _Onlinesupplierbtn => Page.Locator("button:has-text('Online Suppliers')");
        protected ILocator PONumber => Page.Locator("#poNumberContainer input");
        protected ILocator Submitbtn => Page.Locator("#poHeaderIcons div:nth-child(4) div");
        protected ILocator Checkboxforapproval => Page.Locator("#chkRequireApproval");
        protected ILocator Continuebtn => Page.Locator(".ui-dialog.ui-widget.ui-widget-content.ui-corner-all.ui-draggable.ui-resizable.ui-dialog-buttons div:nth-child(11) div button:nth-child(1)");
        protected ILocator Submitbtninapprover => Page.Locator("body > div:nth-child(40) > div > div > button:nth-child(1)");
        private ILocator _loadingMask => Page.FrameLocator("#v4Container").Locator(".k-loading-mask");
        protected ILocator ContractedIconinMobileforOnline => Page.Locator(".attributes span:nth-child(1)");
        protected ILocator openDropdownLocator =>Page.FrameLocator("#v4Container").Locator(".relative.catalog-tree-view-dropdown span:nth-child(2)").First;


        protected async Task<bool> WaitUntilNotVisibleInTable(ILocator elem, float time=200,int times =10){
            if(times == 0){
                return false;
            }
            times--;
            await Page.WaitForTimeoutAsync(time);
            var text =await elem.InnerTextAsync()??"";
            if(text=="No records available"){
                return true;
            }else{  
                var ret = await IsVisibleAsync(elem, time, times);
                if(ret){
                    return true;
                }
            }
            return false;
        }

        protected async Task<bool> IsVisibleAsync(ILocator elem, float time=200,int times =10){
            if(times == 0){
                return false;
            }
            times--;
            await Page.WaitForTimeoutAsync(time);
            if(await elem.IsVisibleAsync()){
                return true;
            }else{  
                var ret = await IsVisibleAsync(elem, time, times);
                if(ret){
                    return true;
                }
            }
            return false;
        }
        public async Task WaitUntilLoaderHidden()
        {
            var deadline = DateTime.UtcNow.AddMilliseconds(30000); // 30 second timeout
            while (DateTime.UtcNow < deadline)
            {
                if (await _loadingMask.CountAsync() == 0)
                    return;
                await Task.Delay(100);
            }
            throw new TimeoutException("Loader did not hide within 30 seconds.");
        }
        private static async Task<bool> WaitVisibleAsync(ILocator locator, int timeoutMs = 8000)
        {
            try
            {
                await locator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = timeoutMs });
                return true;
            }
            catch (TimeoutException)
            {
                return false;
            }
        }
    }
}