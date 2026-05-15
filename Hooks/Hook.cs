using TechTalk.SpecFlow;
using SpecFlowProject.Drivers;
using TechTalk.SpecFlow.Infrastructure;
using Microsoft.Playwright;
using NUnit.Framework;

[assembly: Parallelizable(ParallelScope.Fixtures)]
namespace SpecFlowProject.Hooks
{
    [Binding]
    public class Hook
    {
        public Hook(Context context, ISpecFlowOutputHelper specFlowOutputHelper){
            _context = context;
            _specFlowOutputHelper = specFlowOutputHelper;

        }
        readonly Context _context;
        readonly PlayWrightDriver playwright=new();

        private readonly ISpecFlowOutputHelper _specFlowOutputHelper;


        [BeforeScenario]
        public async Task BeforeScenario()
        {
            await playwright.CreatePlaywright();
            _context.Page = await playwright.CreateBrowserAndPage(TestContext.Parameters["Browser"]!);
            _context.Page.SetDefaultTimeout(100000);
            if(bool.Parse(TestContext.Parameters["StartTracing"]!)){
                await _context.Page.Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
            }
        }

        private static async Task WaitForOverlayAsync(IPage page)
        {
            try
            {
                await page.Locator("div.ui-widget-overlay").WaitForAsync(new()
                {
                    State = WaitForSelectorState.Hidden,
                    Timeout = 10000
                });
            }
            catch
            {
                // overlay did not clear in time; proceed anyway
            }
        }

        [AfterScenario]
        public async Task AfterScenario(ScenarioContext scenarioContext)
        {
            try{
                if (_context != null && _context.Page != null && await _context.Page.Locator("a[href='/Account/RemoveProxyUser']").CountAsync()>0){
                    await WaitForOverlayAsync(_context.Page);
                    await _context.Page.Locator("a[href='/Account/RemoveProxyUser']").ClickAsync();
                    await _context.Page.Locator("button:has-text('Not Now')").ClickAsync();
                }
                var tracing = bool.Parse(TestContext.Parameters["StartTracing"]!);
                var screenshts = bool.Parse(TestContext.Parameters["StoreScreenshots"]!);
                if (scenarioContext.TestError != null)
                {
                    string testTitle = scenarioContext.ScenarioInfo.Title.Replace(">", "");
                    if(screenshts){
                        Directory.CreateDirectory("Screenshots");
                        string title1 = testTitle.Replace(" ","_");
                        if (_context != null && _context.Page != null)
                        {
                            var screenshot = await _context.Page.ScreenshotAsync(new()
                            {
                                Path = "Screenshots/"+title1+".png"
                            });
                            _specFlowOutputHelper.AddAttachment("Screenshots/"+title1+".png");
                        }
                    }
                    _specFlowOutputHelper.WriteLine(scenarioContext.TestError.StackTrace);
                    if(tracing && _context != null && _context.Page != null){
                        await _context.Page!.Context.Tracing.StopAsync(new() { Path = $"TestResults/{testTitle}.zip" });
                        TestContext.AddTestAttachment(@"TestResults\" + scenarioContext.ScenarioInfo.Title.Replace(">", "") + ".zip");
                    }
                
                }
                else
                {
                    if(tracing && _context != null && _context.Page != null){
                        await _context.Page!.Context.Tracing.StopAsync();
                    }
                }
                if(_context != null && _context.Page != null && await _context.Page.Locator("a[href='/Account/LogOff']").CountAsync()>0){
                    await WaitForOverlayAsync(_context.Page);
                    await _context.Page.Locator("a[href='/Account/LogOff']").ClickAsync();
                }

                if(_context != null && _context.Page != null){
                    await _context.Page.CloseAsync();
                }
                await playwright.DisposeAsync();
            }
            catch (Exception ex)
            {
                _specFlowOutputHelper.WriteLine($"AfterScenario cleanup error: {ex.Message}{Environment.NewLine}{ex.StackTrace}");
                if (_context != null && _context.Page != null)
                {
                    await _context.Page.CloseAsync();
                }
                await playwright.DisposeAsync();
            }
        }
        [AfterTestRun]
         public static async Task AfterTest(){
                        try
            {
                var basePath = AppContext.BaseDirectory;
                var authFolder = Path.Combine(basePath, "auth");
                var filePath = Path.Combine(authFolder, "glcodes.txt");

                if (Directory.Exists(authFolder))
                {
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                        Console.WriteLine("glcodes.txt deleted successfully.");
                    }
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine("AfterTestRun cleanup error: " + ex.Message);
            }
         }
    }
}