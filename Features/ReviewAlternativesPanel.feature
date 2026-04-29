@ReviewAlternativesPanel
Feature: Review Contracted Alternatives Panel

@DownloadIconFunctionalityInPanel
Scenario: Verify the Download functionality in Panel level before saving the changes
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
    Then Click Filter By and search for items with Item Not Recommended 
    Then Select One or more Checkbox
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
    Then Click on Review all contracted Alternatives button
    Then Click on Download button in the panel
    Then Validate the downloaded file with the data in the panel

@AddtoPunchoutListFunctionality
Scenario: Verify the Add to Punchout List functionality from Recommended alternatives panel
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Select the item checkbox
    Then Click on Add to Cart button
    Then Close the popup Shopping Cart Welcome popup
    Then Verify item not recommended icon tooltip in cart page and click on icon
    Then Click any Add to Punchout List button
    Then Verify recommended alternatives footer text is visible
    Then Click on Save in the panel
    Then Click on Punchout to Order button
    Then Close the Punchout tab and return to the main page
    Then Click on Close button the Recommended alternatives panel
    Then Validate the original line item is deleted from the Shopping Cart page

@DownloadFunctionalityAfterSavingChanges
Scenario: Verify the Download functionality after saving the changes
   Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
    Then Click Filter By and search for items with Item Not Recommended 
    Then Select One or more Checkbox
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
    Then Click on Review all contracted Alternatives button
    Then Click any Add to Punchout List button
    Then Click on Save in the panel
    Then Click on Download button in the panel
    Then Validate the downloaded file with the data in the panel after saving the changes

@ReviewAllContractedAlternativePanel
Scenario: Verify the Review All Contracted Alternatives panel
   Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
    Then Click Filter By and search for items with Item Not Recommended 
    Then Select One or more Checkbox
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
    Then Add another line item to PO page
    Then Click on Review all contracted Alternatives button
    Then Click any Add to Punchout List button
    Then Click on Save in the panel
    Then Click on Supplier level Download button in the panel
    Then Validate the downloaded file with the data in the panel for Supplier level


