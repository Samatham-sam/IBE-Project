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
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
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
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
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
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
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
    Then Click Add to Cart button
    Then Validate the items in the Shopping Cart page
    Then Click Create PO For Selected button
    Then Send PO to the Approver from Offline
    Then logoff
    Then Login to site with Vice President credentials
    Then Expand Offline PO's and Filter the PO in Declined
    Then Validate the tooltip
    Then Decline the PO
    Then logoff
