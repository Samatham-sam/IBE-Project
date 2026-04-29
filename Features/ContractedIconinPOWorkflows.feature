@ContractedIconinpoworkflow
Feature: PO Workflows for both Online and Offline
@OnlinePOisinSubmittedandAccepted
Scenario Outline: Verify the Contracted Icon is showing or not in PO Workflows for both Submitted and Accepted
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Catalog Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any catalog is selected then select only the catalog which was selected items
    Then Click Create PO For Selected button
    Then Validate the tooltip
    Then Copy PO Number and Click Submit button
    Then Validate the tooltip
    Then logoff
    Then Login to site with supplier credentials
    Then Select Online PO and Filter the PO Number
    Then Accept the PO
    Then Validate the tooltip
    Then logoff
    Then Login to site with username and password
    Then Expand Invoice Manager And Enter View Invoice
    Then Enter Mandatory Fields, Complete Invoice and Close PO
    Then Validate the tooltip for closed state

@OfflinePOisinSubmittedandAccepted
Scenario Outline: Verify the Contracted Icon is showing or not in Offline PO Workflows for both Submitted and Accepted
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Select Offline Suppliers
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Supplier Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any supplier is selected then select only the supplier which was selected items
    Then Click Create PO For Selected button
    Then Accept the PO for Offline 
    Then Validate the tooltip
    Then Expand Invoice Manager And Enter View Invoice in Offline
    Then Validate the tooltip for closed state

@OnlinePOisinPendingApprovalandDecline
Scenario Outline: Verify the Contracted Icon when po is in Pending Approval and Decline state
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Catalog Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any catalog is selected then select only the catalog which was selected items
    Then Click Create PO For Selected button
    Then Send PO to the Approver
    Then Validate the tooltip
    Then logoff
    Then Login to site with Vice President credentials
    Then Expand Pending Approval and Filter the PO
    Then Validate the tooltip
    Then Decline the PO
    Then logoff
    Then Login to site with username and password
    Then Expand Online PO's and Filter the PO in Declined
    Then Validate the tooltip
    Then logoff

@OfflinePOisinPendingApprovalandDecline
Scenario Outline: Verify Contracted Icon when po is in Pending Approval and Decline
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Select Offline Suppliers
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Supplier Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any supplier is selected then select only the supplier which was selected items
    Then Click Create PO For Selected button
    Then Send PO to the Approver from Offline
    Then logoff
    Then Login to site with Vice President credentials
    Then Expand Offline PO's and Filter the PO in Declined
    Then Validate the tooltip
    Then Decline the PO
    Then logoff
    Then Login to site with username and password
    Then Navigate to Offline PO's and Filter the PO in Declined
    Then Validate the tooltip
    Then logoff

@RejectPO
Scenario Outline: Verify the PO which is in Rejected
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Catalog Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any catalog is selected then select only the catalog which was selected items
    Then Click Create PO For Selected button
    Then Validate the tooltip
    Then Copy PO Number and Click Submit button
    Then Validate the tooltip
    Then logoff
    Then Login to site with supplier credentials
    Then Select Online PO and Filter the PO Number
    Then Reject the PO
    Then Navigate to the Rejcted and Filter the PO Number
    Then Validate the tooltip
    Then logoff
    Then Login to site with username and password
    Then Expand Online PO's and Filter the PO in Rejected
    Then Validate the tooltip
    Then logoff


@MobileContractedIconinOnline
Scenario Outline: Verify the PO which in Mobile Application in Online
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Click All Suppliers and Select Hosted Catalog
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Catalog Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any catalog is selected then select only the catalog which was selected items
    Then Click Create PO For Selected button
    Then Send PO to the Approver
    Then Validate the tooltip
    Then logoff
    Then Open the Mobile Web url
    Then Login to site with Vice President credentials
    Then Click on Online Suppliers button and Click the PO Number
    Then Validate the PO Number and Validate the Contracted Icon in Mobile 

@MobileContractedIconinOffline
Scenario Outline: Verify the PO which in Mobile Application in Offline
    Given Open the Web url 
	Then Login to site with username and password
	Then HomePage Loaded
    Then Select Offline Suppliers
    Then Validate the Contracted Items
    Then Select One or more Checkbox
    Then Capture the Supplier Name
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then In the ShoppingCart Page if any supplier is selected then select only the supplier which was selected items
    Then Click Create PO For Selected button
    Then Send PO to the Approver from Offline
    Then Validate the tooltip
    Then logoff
    Then Open the Mobile Web url
    Then Login to site with Vice President credentials
    Then Click on Offline Suppliers button and Click the PO Number
    Then Validate the PO Number and Validate the Contracted Icon in Mobile