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
        private ILocator _loadingMask => Page.FrameLocator("#v4Container").Locator(".k-loading-mask");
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