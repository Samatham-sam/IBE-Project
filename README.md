# Avendra IBUYEFFICIENT CONTRACTED ITEMS FUNCTIONAL TESTS
Playwright automation framework with C# and BDD framework.
 
```
PLAYWRIGHT
├───BusinessObjects - Contains getters and setters classes to store data for scenarios
├───Drivers - Helper Class to set browser and headless mode
├───Features - Test cases written in as Gherkin Keyword or English
├───Hooks - Classes run at start and end of scenarios.
├───Pom - Locators and Methods Created by page
├───Steps - features test case written above are converted to methods for execution
 
.runsettings - contains the usernames/passwords and url of site( Parameters)
 
## Prerequisite:
1. https://dotnet.microsoft.com/en-us/download install .net 8.0
2. [Git](https://git-scm.com/download/). install git
3. Install Visual source code (only if you are developing)
 
## Using Command Prompt install the below:
4. dotnet add package Microsoft.Playwright.NUnit
5. playwright install
 
## Local Setup using Cmd Prompt to the place where we want to save the code:
1. git clone https://AvendraGroup@dev.azure.com/AvendraGroup/iBE.Apps/_git/Avendra.iBuyEfficient.ContractedItemsFunctionalTests
2. cd Avendra.iBuyEfficient.ContractedItemsFunctionalTests
3. git checkout ContractedItems
 
## Run tests
3. dotnet test -- if we want to run all tests
4. dotnet test --filter Category=[TestName] -- If we want to run individual Test
   
    Ex:@AddtoFavoritesFunctionality
   
    --filter Category = AddtoFavoritesFunctionality
   
   [Scenario Outline:Verify Add to Favorite Functionality - found in features file]
 
# Browser Types
1. Chromium
2. Firefox
3. Safari
 
 
# Report Generation - Using living doc
1. cd .\bin\Debug\net8.0\
   livingdoc test-assembly .\SpecFlowProject.dll -t .\TestExecution.json
 
# If a test case fails and you need to trace the problem
1. pwsh bin/Debug/net8.0/playwright.ps1 show-trace "bin/Debug/net8.0/TestResults/{filename}.zip"
 
# added parallel support to 4 browsers
edit runsettings to make it 1 if parallel not needed
 
## References:
- [Playwright Get started](https://playwright.dev/dotnet/docs/intro).