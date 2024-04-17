Feature: UserAccountPermissions

@tag1
Scenario: User attempts to use admin functions with a regular account
	Given the user logs in with a regular account
	When the user navigates to "Food" page
	Then admin-related functionalities are not displayed

Scenario: User with administrator privileges verifies food
    Given the user logs in with an administrator account
    And navigates to "Food" page
    When the user selects a food item from the food list
    And clicks the 'Change verification status' button
    And the verification status of the selected food item is changed

Scenario: User with administrator privileges deletes food
    Given the user logs in with administrator account
    When the user navigates to "Food" page
    And selects a food item from the food list
    And clicks the 'Delete selected Food' button
    And the deleted food is no longer displayed in the food list
