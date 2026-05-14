using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace SpecFlowProject.Pom
{
    public class PunchoutsPage : Base
    {
        private IPage _activePage;
        public string CapturedItemNumber { get; private set; } = string.Empty;
        public string CapturedPrice { get; private set; } = string.Empty;
        public string CapturedUOM { get; private set; } = string.Empty;

        public PunchoutsPage(IPage page) : base(page)
        {
            _activePage = page;
        }

        private IFrameLocator V4 => Page.FrameLocator("#v4Container");

        // iBuyEfficient locators
        private ILocator SelectCatalogDropdown => V4.Locator(".relative.catalog-tree-view-dropdown button").First;
        private ILocator SearchInput => V4.Locator(".k-input.k-input-md.k-input-solid.k-rounded-md input").First;
        private ILocator GraingerTestPunchoutCatalog => V4.Locator(".k-child-animation-container span:nth-child(1) span span");
        private ILocator OpenExternalCatalog => V4.Locator("#productListTable > div > div > div > div > button > span");
        private ILocator PunchoutPopupOkBtn => V4.Locator(".k-dialog-buttongroup button");

        // iBuyEfficient View Catalog locators
        private ILocator FilterByInputField => V4.Locator("#search-input");
        private ILocator CatalogGridRow => V4.Locator("#productListTable tbody tr.k-master-row").First;
        private ILocator CatalogRowItemNumber => V4.Locator("#productListTable tbody tr.k-master-row td:nth-child(4)");
        private ILocator CatalogRowUOM => V4.Locator("#productListTable tbody tr.k-master-row td:nth-child(7)");
        private ILocator CatalogRowPrice => V4.Locator("#productListTable tbody tr.k-master-row td:nth-child(10)");

        // Grainger external site locators
        private ILocator PackagingAndShipping => _activePage.Locator("body > main > div > div > div.gcom__content > div > div.home__content > div.home__categories > ul > li:nth-child(12)");
        private ILocator CartonStaplesAndStaplers => _activePage.Locator("a:has-text('Carton Staples & Staplers')").First;
        private ILocator CartonStaples => _activePage.Locator("a.categories__link:has-text('Carton Staples')").First;
        private ILocator ListViewButton => _activePage.Locator("button[data-view-type='list']");
        private ILocator FirstAddToCartButton => _activePage.Locator("button[data-automated-test='submit']").First;
        private ILocator ViewCartButton => _activePage.Locator("#addToCart button[data-automated-test='add-to-cart-button-view-cart']");

        // Grainger Cart locators
        private ILocator CartItemNumber => _activePage.Locator("#productID_1 > td.itemNumber > div > span");
        private ILocator CartItemPrice => _activePage.Locator("#productID_1 > td.price.numberReadOnly");
        private ILocator CartItemUOM => _activePage.Locator("#productID_1 > td.unit.center");

        // Submit locators
        private ILocator SubmitToCartButton => _activePage.Locator("#cart__form > div.checkout > div.checkout__layout > div.checkout__sidebar > div.checkout__button-wrapper > button");
        private ILocator SubmitCart => _activePage.Locator("#cart__epro-confirmation-dialog").GetByRole(AriaRole.Button, new() { Name = "Submit Cart" });

        private async Task<IPage> BringSecondPageToFront()
        {
            var target = Page.Context.Pages.Last();
            await target.BringToFrontAsync();
            await target.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
            _activePage = target;
            return target;
        }
        private async Task<IPage> BringFirstPageToFront()
{
    var firstPage = Page.Context.Pages.First();

    await firstPage.BringToFrontAsync();
    await firstPage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

    _activePage = firstPage;
    return firstPage;
}

public async Task SelectGraingerTestPunchoutCatalog()
{
    await SelectCatalogDropdown.WaitForAsync(new() { State = WaitForSelectorState.Visible });
    await SelectCatalogDropdown.ClickAsync();

    await SearchInput.FillAsync("Grainger - TEST (Punchout)");

    try
    {
        await GraingerTestPunchoutCatalog.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 5000 });
        await GraingerTestPunchoutCatalog.ClickAsync();
    }
    catch
    {
        Assert.Fail("Grainger - TEST (Punchout) is not showing in the dropdown.");
    }
}

        public async Task OpenExternalCatalogButton()
        {
            await OpenExternalCatalog.WaitForAsync(new() { State = WaitForSelectorState.Visible });
            await OpenExternalCatalog.ClickAsync();

            _activePage = await Page.Context.RunAndWaitForPageAsync(async () =>
            {
                await PunchoutPopupOkBtn.ClickAsync();
            });

            await _activePage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);
        }

        public async Task SelectPunchoutItemFromExternalSite()
        {
            if (_activePage == Page)
                await BringSecondPageToFront();

            await PackagingAndShipping.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await PackagingAndShipping.ClickAsync();
            await _activePage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await CartonStaplesAndStaplers.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await CartonStaplesAndStaplers.ClickAsync();
            await _activePage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await CartonStaples.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await CartonStaples.ClickAsync();
            await _activePage.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

            await ListViewButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await ListViewButton.ClickAsync();

            await FirstAddToCartButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await FirstAddToCartButton.ClickAsync();

            await ViewCartButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await ViewCartButton.ClickAsync();

            await SubmitToCartButton.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await SubmitToCartButton.ClickAsync();
            await SubmitCart.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
            await SubmitCart.ClickAsync();

            // Capture details from Grainger cart BEFORE submitting
            await CartItemNumber.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
            CapturedItemNumber = (await CartItemNumber.InnerTextAsync()).Trim();

            await CartItemPrice.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
            CapturedPrice = (await CartItemPrice.InnerTextAsync()).Trim();

            await CartItemUOM.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });
            CapturedUOM = (await CartItemUOM.InnerTextAsync()).Trim();

            Console.WriteLine($"Captured Item #: {CapturedItemNumber}");
            Console.WriteLine($"Captured Price: {CapturedPrice}");
            Console.WriteLine($"Captured UOM: {CapturedUOM}");

            await Task.Delay(1000); 

            if (_activePage != Page)
                await BringFirstPageToFront();

        }

        public async Task FilterByAndVerifyCapturedItemDetails()
        {
            
            await FilterByInputField.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 30_000 });
            await FilterByInputField.FillAsync(CapturedItemNumber);
            await FilterByInputField.PressAsync("Enter");

            await CatalogGridRow.WaitForAsync(new() { State = WaitForSelectorState.Visible, Timeout = 15_000 });

            string displayedItemNumber = (await CatalogRowItemNumber.InnerTextAsync()).Trim();
            string displayedUOM = (await CatalogRowUOM.InnerTextAsync()).Trim();
            string displayedPrice = (await CatalogRowPrice.InnerTextAsync()).Trim();

            Console.WriteLine($"Displayed Item #: {displayedItemNumber}");
            Console.WriteLine($"Displayed UOM: {displayedUOM}");
            Console.WriteLine($"Displayed Price: {displayedPrice}");

            Assert.That(displayedItemNumber, Is.EqualTo(CapturedItemNumber),
                $"Item # mismatch: expected '{CapturedItemNumber}' but found '{displayedItemNumber}'");
            Assert.That(displayedUOM, Is.EqualTo(CapturedUOM),
                $"UOM mismatch: expected '{CapturedUOM}' but found '{displayedUOM}'");
            Assert.That(displayedPrice, Does.Contain(CapturedPrice),
                $"Price mismatch: expected '{CapturedPrice}' but found '{displayedPrice}'");
        }
    }
}