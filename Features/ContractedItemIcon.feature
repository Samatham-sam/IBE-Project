@ContractedIcon
Feature: Contracted Item Icon 

@DetailView
Scenario: Verify the contracted icon  
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Verify contracted icon and validate tooltip

@SummaryView
Scenario: Verify the contracted icon in summary view
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Summary view button
    Then Verify contracted icon and validate tooltip on Summary View Page

@AddToFavoriteFolderSummaryView
Scenario: Verify the contracted icon in favorite folder
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Summary view button
    Then Select the item checkbox
    Then Click on Add to Favorite Folder button
    Then Select Favorite Folder
    Then Select the Favorite Folder From the Left side Panel
    Then Filter the item and Verify contracted item icon tooltip
    
@AddToCartFromSummaryView
Scenario: Verify the contracted icon when added to cart from summary view
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Summary view button
    Then Select the item checkbox
    Then Click on Add to Cart button
    Then Close popup and Filter the item Validate the contracted icon in cart page

@ProductDetailsContractedIcon
Scenario: Verify the contracted icon in product details page
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Description Hyperlink in details view
    Then Verify contracted icon and validate tooltip in product details page




