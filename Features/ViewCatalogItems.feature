@HostedandOffline
Feature: Hosted and Offline Catalogs 
@ListView
Scenario Outline: Verify the select catalog, filter by and column headers  
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Select Catalog Functionality
	Then Filter By Functionality
    Then Verify the Column Headers for Hosted Catalog
        | columns | 	
		| Qty |
		| Attributes |
		| Item # | 
		| Brand Name | 
		| Description  | 
		| UOM  | 
		| Case Pack |
		| Mfg # |
		| Price |
	 	| Wt. |
	 	| Favorite Last Purchased |	
	Then Validate the Filters value	
	Then Validate the Contracted Items	

@AddtoFavoritesFunctionality
Scenario Outline: Verify Add to Favorite Functionality
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
	Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
	Then Select One or more Checkbox
	Then Click Add to Favorites button
	Then Validate the items in the in the Favorite Products

@AddtoCartFunctionality
Scenario Outline: Verify Add to Cart Functionality
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Select One or more Checkbox
	Then Click Add to Cart button
	Then Validate the items in the Shopping Cart page

@ItemInformationpanelforAddtoFavorites
Scenario Outline: Verify user is able to Add Favorite Items in the Item Information panel
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
	Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
	Then Select Description Hyperlink button
	Then Validate the Item Image Information panel
	Then Click Add to Favorites button in the description panel
	Then Validate the items which are added to Add to Favorites in the panel

@ItemInformationpaneladdtocart
Scenario Outline: Verify Add to Cart Functionality in Item Information panel
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Select Description Hyperlink button
	Then Validate the Item Image Information panel
	Then Click Add to Cart button in the description panel
	Then Validate the Items in the Add to Cart page

@PictureViewAddtoFavorites
Scenario Outline: Verify Add to Favorite Functionality in the Picture View
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
	Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
	Then Click Picture View Tab
	Then Select Checkbox 
	Then Click Add to Favorites button
	Then Validate the items in the in the Favorite Products

@PictureViewAddtoCart
Scenario Outline: Verify Add to Cart Functionality in the Picture View
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Click Picture View Tab
	Then Select Checkbox
	Then Click Add to Cart button
	Then Validate the items in the Shopping Cart page

@PictureViewAddtoFavoritesItemDescription
Scenario Outline: Verify Add to Favorites functionality from picture view in the item information panel
 	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
	Then Create Buyers Owned Folder
    Then Click All Suppliers and Select Hosted Catalog
	Then Click Picture View Tab
	Then Select View Info button
	Then Validate the Item Image Information panel
	Then Click Add to Favorites button in the description panel
	Then Validate the items which are added to Add to Favorites in the panel

@PictureViewAddtoCartinItemDescription
Scenario Outline: Verify Add to Cart Functionality from picture view in the Item Information panel
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Click Picture View Tab
	Then Select View Info button
	Then Validate the Item Image Information panel
	Then Click Add to Cart button in the description panel
	Then Validate the Items in the Add to Cart page

@OfflineColumnTitlesValidation
Scenario Outline: Verify Offline Suppliers Column Titles Validation	
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Select Offline Suppliers
    Then Verify the Column Headers for Hosted Catalog
        | columns | 	
		| Qty |
		| Attributes |
		| Item # | 
		| Brand Name | 
		| Description  |
		| Supplier | 
		| UOM  | 
		| Case Pack |
		| Mfg # |
		| Price |
	 	| Wt. |
	 	| Favorite Last Purchased |

@EditFunctionality
Scenario Outline: Verify Edit Functionality in Offline Supplier
    Given Open the Web url
    Then Login to site with username and password
    Then HomePage Loaded
    Then Select Offline Suppliers
    Then Select Description Hyperlink button
    Then Click Edit button
    Then Enter the Values in all fields
	Then Click Save button
	Then Validate the values in the Item Information panel
	Then Validate the values in the List View Grid    

@AttributeFilters
Scenario Outline: Verify Attribute Column Filters
	Given Open the Web url
    Then Login to site with username and password
    Then HomePage Loaded
	Then Click All Suppliers and Select Hosted Catalog
	Then Select the Attribute and Validate the Attributes in the Attribute Column

@SortbyFunctionality
Scenario Outline: Verify Sort By Functionality
	Given Open the Web url
    Then Login to site with username and password
    Then HomePage Loaded
	Then Click All Suppliers and Select Hosted Catalog
	Then Click Picture View Tab
	Then Click on Sortby Functionality and Validation