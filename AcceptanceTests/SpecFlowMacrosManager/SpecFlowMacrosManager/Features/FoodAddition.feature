Feature: Food Addition

  Background:
    Given the user has logged in
    And the user has navigated to the Food section

  Scenario: Adding food with all details
    When the user adds new food with all details
    Then the 'Food' page is opened
    And the newly added food is displayed in the food list.

  Scenario: Adding food without providing any details
    When the user attempts to add new food without providing any details
    Then the 'Food' page is opened
    And the newly added food is not displayed in the food list.

  Scenario: Adding food without selecting any items from the dropdown menu
    When the user attempts to add new food without selecting any items from the dropdown menu
    Then the 'Food' page is opened
    And the newly added food is not displayed in the food list.

  Scenario: Adding food with only name and/or description without selecting any items from the dropdown menu
    When the user attempts to add new food with only name and/or description without selecting any items from the dropdown menu
    Then the 'Food' page is opened
    And the newly added food is not displayed in the food list.

  Scenario: Adding food with non-positive values for dropdown menu items
    When the user attempts to add new food with non-positive values for dropdown menu items
    Then the 'Food' page is opened
    And the newly added food is not displayed in the food list.