Feature: Punchout
@ExternalPunchoutItems
Scenario Outline: Verify the punchout functionality
    Given Open the Web url
    Then Login to site with Demo Admin username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Select Grainger Test punchout catalog
    Then Click on Open External Catalog button
    Then Select the punchout item form external site
    Then Click All Suppliers and Select Hosted Catalog
    Then Select Grainger Test punchout catalog
    Then Click on Filter By and Search for captured Item number
    
    
