Feature: Punchout
@ExternalPunchoutItems
Scenario Outline: Verify the punchout functionality
    Given Open the Web url
    Then Login to site with Demo Admin username and password
    Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Select Grainger Test punchout catalog
    Then Click on Open External Catalog button
