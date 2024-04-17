Feature: IntegrationWithFoodDatabase

@tag1
Scenario: Adding food with correct data to intake log
    Given the user is logged in with an account
    And the user navigates to the "Food" page
    When the user selects a food item from the food list
    And enters a positive value for the quantity
    And clicks the "Add to Intake Log" button
    And the selected food with the entered quantity is displayed in the intake log

Scenario: Adding food with incorrect data to intake log
    Given the user is logged in with an account
    And the user navigates to the "Food" page
    When the user selects a food item from the food list
    And enters zero or negative value for the quantity
    And clicks the "Add to Intake Log" button
    And the selected food with the entered quantity is not displayed in the intake log

Scenario: Adding quantity data without selecting food for intake log
    Given the user is logged in with an account
    And the user navigates to the "Food" page
    When the user enters zero or negative value for the quantity
    And clicks the "Add to Intake Log" button
    And the selected food with the entered quantity is not displayed in the intake log

