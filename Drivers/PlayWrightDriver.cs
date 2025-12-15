using Microsoft.Playwright;
using NUnit.Framework;
 
namespace SpecFlowProject.Drivers
{
    public class PlayWrightDriver
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IPage? _page;
 
        public async Task CreatePlaywright()
        {
            _playwright = await Playwright.CreateAsync();
        }
 
        public void Dispose()
        {
            _browser?.CloseAsync();
        }
 
        public async Task<IPage> CreateBrowserAndPage(string browserType)
        {
            if (string.IsNullOrEmpty(browserType))
            {
                throw new ArgumentNullException(nameof(browserType), "Browser type cannot be null or empty.");
            }
 
            if (_playwright == null)
            {
                throw new InvalidOperationException("Playwright has not been initialized. Call CreatePlaywright() first.");
            }
 
            _browser = browserType.ToLower() switch
            {
                "chromium" => await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
                "firefox" => await _playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
                "webkit" => await _playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false }),
                _ => throw new ArgumentException($"Unsupported browser type: {browserType}")
            };
 
            _page = await _browser.NewPageAsync();
            return _page;
        }
    }
}