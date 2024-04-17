Feature: ManagingIntake

A short summary of the feature

@tag1
Scenario: Adding macronutrients to intake log
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Add Log' button
    And selects macronutrients and enters a positive quantity for each
    And the selected macronutrients with the entered quantity are displayed in the intake log

Scenario: Adding macronutrients to intake log without selecting items
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Add Log' button
    And does not select any macronutrients
    And clicks the 'Add to Log' button
    And navigates to the "Log" page and selects "Intake Log"
    Then the "Log" page is opened
    And no entries are visible in the intake log
