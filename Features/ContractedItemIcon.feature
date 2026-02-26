@ContractedIcon
Feature: Contracted Item Icon 

@DetailView
Scenario: Verify the contracted icon  
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it
    Then Hover on contracted icon and validate tooltip

@SummaryView
Scenario: Verify the contracted icon in summary view
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it
    Then Click on Summary view button
    Then Validate the Summary view page contracted icon

@ContractedIconFavoriteFolder
Scenario: Verify the contracted icon in favorite folder
    Given Open the Web url 
    Then Login to site with username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Copy the contracted item id and search it
    Then Click on Summary view button
    Then Select the item checkbox
    Then Click on Add to Favorite Folder button
    Then Select Favorite Folder
    Then Select the Favorite Folder From the Left side Panel
    Then Filter the items with contracted item validate the contracted icon
    

