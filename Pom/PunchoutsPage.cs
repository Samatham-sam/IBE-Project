using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;
namespace SpecFlowProject.Pom;
public class PunchoutsPage : Base
{
    public PunchoutsPage(IPage page) : base(page) { }
    private IFrameLocator V4 => Page.FrameLocator("#v4Container");
    private ILocator GraingerTestPunchoutCatalog => V4.Locator("#catalog-tree-view-dropdown-selected-item");
    private ILocator ExternalCatalogBtn => V4.Locator("#root > div:nth-child(2) > div > div > div > div > div:nth-child(1) > div > div > div > div > button");

    public async Task SelectGraingerTestPunchoutCatalog()
    {
        await openDropdownLocator.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
        await openDropdownLocator.ClickAsync();
        await GraingerTestPunchoutCatalog.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 10_000 });   
        await GraingerTestPunchoutCatalog.ClickAsync();
    }
    public async Task OpenExternalCatalogButton()
    {
        await ExternalCatalogBtn.ClickAsync();
    }
}
