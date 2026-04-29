@ItemNotRecommendedIcon
Feature: Verify the Item Not Recommended Icon in Summary and Detail View Pages

@ItemNotRecommendedIconInDetailView
Scenario: Verify the Item Not Recommended icon in Details View Page 
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Verify searched item is showing in details view
    Then Verify item not recommended icon tooltip and click on icon
    Then Close the Recommended alternatives panel

@ItemNotRecommendedIconInSummaryView
Scenario: Verify the Item Not Recommended icon in Summary View Page 
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Click on Summary View tab
    Then Verify searched item is showing in summary view
    Then Verify item not recommended icon tooltip in Summary View and click on icon
    Then Close the Recommended alternatives panel


@ProductDetailsPopupInDetailView
Scenario: Verify the Product details popup in Details View Page 
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Open the Product details popup
    Then Verify item not recommended icon tooltip in product details popup and click on icon
    Then Close the Recommended alternatives panel


@ProductDetailsPopupInSummaryView
Scenario: Verify the Product details popup in Summary View Page 
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Click on Summary View tab
    Then Open the Product details popup in Summary View
    Then Verify item not recommended icon tooltip in product details popup and click on icon
    Then Close the Recommended alternatives panel


@ItemNotRecommendedIconInFavoriteFolder
Scenario: Verify the Item Not Recommended icon in Favorite Folder 
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Search for item which is Item Not Recommended 
    Then Click on Details View tab
    Then Select the item checkbox
    Then Click on Add to Favorite Folder button
    Then Select Favorite Folder
    Then Select the Favorite Folder From the Left side Panel
    Then Verify item not recommended icon tooltip and click on icon
    Then Close the Recommended alternatives panel
    Then Click on Summary View tab
    Then Verify item not recommended icon tooltip in Summary View and click on icon
    Then Close the Recommended alternatives panel

@AddtoCartItemNotRecommendedIcon
Scenario: Verify the Item Not Recommended icon in Add to Cart 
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

@ItemNotRecommendedIconInListView
Scenario: Verify the Item Not Recommended icon in List View Page
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
    Then Click Filter By and search for items with Item Not Recommended 
    Then Verify item not recommended icon tooltip in List View and click on icon
    Then Close the Recommended alternatives panel
	Then Select Description Hyperlink button
    Then Verify item not recommended icon tooltip in Item Information panel
    Then Close the Recommended alternatives panel

@ItemNotRecommendedIconInPictureView
Scenario: Verify the Item Not Recommended icon in Picture View Page
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
	Then Click Picture View Tab
    Then Click Filter By and search for items with Item Not Recommended 
    Then Verify item not recommended icon tooltip in Picture View and click on icon
    Then Close the Recommended alternatives panel
    Then Select View Info button
    Then Verify item not recommended icon tooltip in Item Information panel
    Then Close the Recommended alternatives panel
