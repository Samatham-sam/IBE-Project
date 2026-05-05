@ItemNotRecommendedIconInPOWorkflows
Feature: Item Not Recommended PO Workflows for Online
@OnlinePOisinSubmittedandAcceptedforItemNotRecommended
Scenario Outline: Verify the Item Not Recommended Icon is showing or not in PO Workflows for both Submitted and Accepted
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
    Then Verify item not recommended icon tooltip PO Page
    Then Copy PO Number and Click Submit button
    Then Validate the Item Not Recommended Tooltip
    Then logoff
    Then Login to site with Torn Ranch Supplier credentials
    Then Select Online PO and Filter the PO Number
    Then Accept the PO
    Then logoff
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Expand Invoice Manager And Enter View Invoice
    Then Enter Mandatory Fields, Complete Invoice and Close PO
    Then logoff

@OnlinePOisinPendingApprovalandDeclineforItemNotRecommended
Scenario Outline: Verify the Item Not Recommended Icon when po is in Pending Approval and Decline state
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
    Then Verify item not recommended icon tooltip PO Page
    Then Send PO to the Approver Sushil
    Then Validate the Item Not Recommended Tooltip
    Then logoff
    Then Login to site with Sushil Israni Approver credentials
    Then HomePage Loaded
    Then Expand Pending Approval and Filter the PO
    Then Verify item not recommended icon tooltip PO Page
    Then Decline the PO
    Then logoff
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Expand Online PO's and Filter the PO in Declined
    Then Validate the Item Not Recommended Tooltip 
    Then logoff

@RejectPOforItemNotRecommended
Scenario Outline: Verify the Item Not Recommended Icon which is in Rejected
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
    Then Verify item not recommended icon tooltip PO Page
    Then Copy PO Number and Click Submit button
    Then Validate the Item Not Recommended Tooltip
    Then logoff
    Then Login to site with Torn Ranch Supplier credentials
    Then HomePage Loaded    
    Then Select Online PO and Filter the PO Number
    Then Reject the PO
    Then logoff
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Expand Online PO's and Filter the PO in Rejected
    Then Validate the Item Not Recommended Tooltip 
    Then logoff

@MobileOnlinePOforItemNotRecommended
Scenario Outline: Verify the Item Not Recommended Icon which is in Mobile Application in Online
    Given Open the Web url 
    Then Login to site with Super admin username and password
    Then HomePage Loaded
    Then Click on Work Area
    Then HomePage Loaded
    Then Click All Suppliers and select Tron Ranch Supplier
    Then Click Filter By and search for items with Item Not Recommended
    Then Select One or more Checkbox
    Then Capture the Catalog Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
    Then Send PO to the Approver Sushil
    Then Validate the Item Not Recommended Tooltip 
    Then logoff
    Then Open the Mobile Web url
    Then Login to site with Sushil Israni Approver credentials
    Then Click on Online Suppliers button and Click the PO Number
    Then Validate the PO Number and Validate the Item Not Recommended Icon in Mobile