using System;
using System.Threading.Tasks;
using TechTalk.SpecFlow;
using SpecFlowProject.Pom;
using SpecFlowProject.Hooks;

namespace SpecFlowProject.Steps;

[Binding]
public class PunchoutStep
{
    private readonly Context _context;
    readonly PunchoutsPage _PunchoutsPage;
    private ScenarioContext _scenarioContext;
    public PunchoutStep(Context context, ScenarioContext scenarioContext)
    {
        _context = context;
        _PunchoutsPage = new PunchoutsPage(_context.Page!);
        _scenarioContext = scenarioContext;
    }

    [Then(@"Select Grainger Test punchout catalog")]
    public async Task SelectTheGraingerTestPunchoutCatalog()
    {
        await _PunchoutsPage.SelectGraingerTestPunchoutCatalog();
    }

    [Then(@"Click on Open External Catalog button")]
    public async Task ClickOnOpenExternalCatalogButton()
    {
        await _PunchoutsPage.OpenExternalCatalogButton();
    }

    [Then(@"Select the punchout item form external site")]
    public async Task SelectThePunchoutItemFromExternalSite()
    {
        await _PunchoutsPage.SelectPunchoutItemFromExternalSite();
    }

    [Then(@"Click on Filter By and Search for captured Item number")]
    public async Task ClickOnFilterByAndSearchForCapturedItemNumber()
    {
        await _PunchoutsPage.FilterByAndVerifyCapturedItemDetails();
    }   

}
