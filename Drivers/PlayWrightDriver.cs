using Microsoft.Playwright;
using NUnit.Framework;

namespace SpecFlowProject.Drivers
{
    public class PlayWrightDriver : IAsyncDisposable
    {

        private IPlaywright? playwright;
        private IBrowser? browser;
        private IBrowserContext? context;

        public BrowserTypeLaunchOptions BrowserOptions = new()
        {
            Headless = bool.Parse(TestContext.Parameters["Headless"]!),
            SlowMo = 2000,
            Timeout = 100000,
            Channel = TestContext.Parameters["Channel"]!,
        };

        public async ValueTask DisposeAsync()
        {
            if (browser != null)
                await browser.CloseAsync();
        }

        public async Task<IPlaywright> CreatePlaywright()
        {
            playwright = await Playwright.CreateAsync();
            return playwright;
        }

        public async Task<IPage> CreateBrowserAndPage(string browserType)
        {
           
            browser = browserType switch
            {
                "Chromium" => await playwright!.Chromium.LaunchAsync(BrowserOptions),
                "Firefox" => await playwright!.Firefox.LaunchAsync(BrowserOptions),
                "Safari" => await playwright!.Webkit.LaunchAsync(BrowserOptions),
                _ => throw new System.ArgumentException($"The parameter for Browser is not correct, please provide Chromium, Firefox or Safari."),
            };

            context = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                ViewportSize = new ViewportSize { Width = 1350, Height = 800 }
                //StorageStatePath = "./auth/state.json"
            });

            return await context.NewPageAsync();
        }

        public async Task<IAPIRequestContext> CreateAPIContext(APIRequestNewContextOptions APIOptions)
        {
            return await playwright!.APIRequest.NewContextAsync(APIOptions);
        }
    }
}