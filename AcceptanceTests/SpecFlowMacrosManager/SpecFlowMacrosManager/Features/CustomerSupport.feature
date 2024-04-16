Feature: CustomerSupport

A feature for testing out the emailing, dialing and potential opening of the PDF files (F1 help)

Background:
    Given the user is logged in
    And the user has navigated to the Profile section
    And the user has clicked the second icon in the Profile section

Scenario: Sending mail to developers
    When the user presses an email of "example@student.foi.hr" type
    Then opens up selected mail provider for sending an email

Scenario: Dial one of said numbers
    When the user presses a dial number
    Then opens up selected dialing provider for calling

Scenario: F1 help
    When the user presses the "F1" key on their keyboard
    Then the application should open a PDF file with instructions