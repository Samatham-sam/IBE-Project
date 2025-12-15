Feature: Hosted Catalog and Offline suppliers in the All Suppliers from Marketplace 
@HostedCatalog
Scenario Outline: Verify the Hosted Catalog Section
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

@AddtoFavoritesFunctionality
Scenario Outline: Verify Add to Favorite Functionality
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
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
	Then Select Primary Checkbox
	Then Click Add to Cart button

@ItemInformationpanel
Scenario Outline: Verify user is navigate to the Item Information panel
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
	Then Select Description Hyperlink button

@SelectCatalogandFilterby
Scenario Outline: Verify user is able to select catalog and Filter by
	Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog