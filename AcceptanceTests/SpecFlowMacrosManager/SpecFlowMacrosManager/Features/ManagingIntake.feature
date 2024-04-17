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
    And no entries are visible in the intake logFeature: Managing Intake

Scenario: Adding macronutrients to intake log with negative or zero quantity
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Add Log' button
    And selects macronutrients and enters a negative or zero quantity for each
    And clicks the 'Add to Log' button
    And navigates to the "Log" page and selects "Intake Log"
    Then the "Log" page is opened
    And no entries are visible in the intake log

Scenario: Updating a record in intake log
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Update' button on a record in the "Intake Logs" section
    And enters a new quantity and clicks the 'Update Log' button
    And navigates to the "Log" page and selects "Biometrics Logs"
    Then the "Log" page is opened
    And the updated record is visible in the intake log

Scenario: Deleting a record from intake log
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Delete' button on a record in the "Intake Logs" section
    And navigates to the "Log" page and selects "Intake Log"
    Then the "Log" page is opened
    And the deleted record is not visible in the intake log

Scenario: Searching records in intake log by macronutrient name
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters letters in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Searching records in intake log by food name
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters letters in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Searching records in intake log by date and time of entry
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters a date and time in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Searching records in intake log by quantity of entry
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters a decimal number in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Adding biometric records to intake log
    Given the user is logged in with an account
    And the user has defined goals on the "Goals" page
    And the user is on the "Today" page
    When the user enters a decimal number in the field next to the tracked goal
    Then the "Log" page is opened
    And the entered record is visible in the "Biometrics Logs" section

Scenario: Updating a biometric record in intake log
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Update' button on a record in the "Biometrics Logs" section
    And enters a new value and clicks the 'Update Log' button
    And navigates to the "Log" page and selects "Biometrics Logs"
    Then the "Log" page is opened
    And the updated record is visible in the intake log

Scenario: Deleting a biometric record from intake log
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user clicks the 'Delete' button on a record in the "Biometrics Logs" section
    And navigates to the "Log" page and selects "Biometrics Logs"
    Then the "Log" page is opened
    And the deleted record is not visible in the intake log

Scenario: Searching biometric records in intake log by goal name
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters letters in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Searching biometric records in intake log by date of entry
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters a date in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed

Scenario: Searching biometric records in intake log by quantity of entry
    Given the user is logged in with an account
    And the user is on the "Log" page
    When the user enters a decimal number in the search field
    Then the intake log is filtered as per the input
    And only the matching records are displayed
