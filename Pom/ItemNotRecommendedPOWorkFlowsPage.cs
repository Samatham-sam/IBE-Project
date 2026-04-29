using System;
using System.Threading.Tasks;
using Microsoft.Playwright;
using NUnit.Framework;

namespace SpecFlowProject.Pom;

public class ItemNotRecommendedPOWorkFlowsPage : Base
{
    private const int ShortTimeoutMs = 8_000;
    public string? SavePONumber { get; private set; }
    public string? SavePONumber1 { get; private set; }
    private IPage _activePage;
    
    private const string ItemNotRecommendedTooltipText = "Check Contracted Alternatives";

    public ItemNotRecommendedPOWorkFlowsPage(IPage page) : base(page) { }
    private ILocator _ItemNotRecommendedIconInPO => Page.Locator("tbody tr td:nth-child(3) div div:nth-child(3)");
    private ILocator _IconInSumittedPO => Page.Locator("tbody tr td:nth-child(4) div span:nth-child(1)");
    private ILocator IconTooltipValidationinclosed => Page.Locator(".attributes div span:nth-child(1)");
    private ILocator TooltipinclosedState => Page.Locator(".attributes div span:nth-child(1)");
    private ILocator SushilIsraniRegionApprover => Page.Locator("#dialog-validation-results #gview_treegridCompanies tr.ui-widget-content:nth-child(55)");
    private ILocator VPContact => Page.Locator("#dialog-validation-results #gview_treegridUsers tr.ui-widget-content:nth-child(2) td:nth-child(2)");
    private ILocator ApprovalSubmitBtn => Page.Locator("body > div:nth-child(46) > div.ui-dialog-buttonpane.ui-widget-content.ui-helper-clearfix > div > button:nth-child(1)");
    private ILocator OnlinePOsLink => Page.Locator("#ui-accordion-accordion-header-2");
    private ILocator ItemNotRecommendedIconInMobile => Page.Locator("#rowId_1 > td.attributes > div > span.iconifiedRebateItem.showCaption");


    public async Task VerifyItemNotRecommendedIconTooltipPO()
    {
        await _ItemNotRecommendedIconInPO.HoverAsync();
        var caption = await _ItemNotRecommendedIconInPO.GetAttributeAsync("caption")
                  ?? await _ItemNotRecommendedIconInPO.GetAttributeAsync("title")
                  ?? await _ItemNotRecommendedIconInPO.GetAttributeAsync("aria-label");
        Assert.That(caption, Is.EqualTo("Check Contracted Alternatives"));
    }

    public async Task ValidateTooltipInSubmittedPO()
    {
        await IconTooltipValidationinclosed.HoverAsync();
        var caption = await IconTooltipValidationinclosed.GetAttributeAsync("caption")
                  ?? await IconTooltipValidationinclosed.GetAttributeAsync("title")
                  ?? await IconTooltipValidationinclosed.GetAttributeAsync("aria-label");
        Assert.That(caption, Is.EqualTo("Item Not Recommended"));
    }
    
    public async Task SendPOForApproval()
    {
        SavePONumber = await PONumber.InputValueAsync();
        await Submitbtn.ClickAsync();
        await Checkboxforapproval.ClickAsync();
        await Continuebtn.ClickAsync();
        await SushilIsraniRegionApprover.ClickAsync();
        await VPContact.ClickAsync();
        await ApprovalSubmitBtn.ClickAsync();
    }

    public async Task ItemNotRecommendedIconinMobile()
    {
        await ItemNotRecommendedIconInMobile.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        await ItemNotRecommendedIconInMobile.ScrollIntoViewIfNeededAsync();
        await ItemNotRecommendedIconInMobile.ClickAsync();
        var toast = Page.Locator("#toast-container.toast-top-full-width .toast-message");
        await toast.WaitForAsync(new() { State = WaitForSelectorState.Visible });
        var toastText = (await toast.InnerTextAsync()).Trim();
        Assert.That(toastText, Does.Contain("Item Not Recommended"));
    }

}