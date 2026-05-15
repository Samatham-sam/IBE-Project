@ContractedIcon
Feature: Verify the Contracted Item Icon in Summary and Detail View Pages

@ContractedIconInDetailView
Scenario: Verify the contracted icon in Details View Page 
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Verify contracted icon and validate tooltip

@ContractedIconInSummaryView
Scenario: Verify the contracted icon in summary view page
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Summary view button
    Then Verify contracted icon and validate tooltip on Summary View Page

@AddToFavoriteFolderSummaryView
Scenario: Verify the contracted icon in the favorite folder
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Summary view button
    Then Select the item checkbox
    Then Click on Add to Favorite Folder button
    Then Select Favorite Folder
    Then Select the Favorite Folder From the Left side Panel
    Then Filter the item and Verify contracted item icon tooltip
    
@AddToCartForSummaryView
Scenario: Verify the Contracted Icon When an Item Is Added to the Cart from the Summary View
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
Scenario: Verify the contracted icon in product details popup
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Click on Description Hyperlink in details view
    Then Verify contracted icon and validate tooltip in product details page

@AddToFavoriteFolderDetailsView
Scenario: Verify the contracted icon in the favorite folder from details view
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it in the Search Products searchbox
    Then Select the item checkbox
    Then Click on Add to Favorite Folder button
    Then Select Favorite Folder
    Then Select the Favorite Folder From the Left side Panel
    Then Filter the item and Verify contracted item icon tooltip in Details View Page

@CartProductDetailsContractedIcon
Scenario: Verify the contracted icon in product details popup from cart page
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
    Then Click on Description Hyperlink in details view from cart page
    Then Verify contracted icon and validate tooltip in product details page
