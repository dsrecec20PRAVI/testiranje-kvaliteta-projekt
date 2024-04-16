Feature: CustomerSupport

A feature for testing out the emailing, dialing and potential opening of the PDF files (F1 help)

Background: 
	Given the user has launched the app
    And the user is logged in
    And the user pressed the "Profile" button on the tab menu
    And the user pressed the second icon at the top bar of the "Profile" tab

Scenario: Sending mail to developers
	When the user presses an email of "example@student.foi.hr" type
	And the user selects a mail provider
	Then opens up selected mail provider for sending an email

Scenario: Dial one of said numbers
	When the user presses a dial number
	And the user selects a dialing provider
	Then opens up selected dialing provider for calling

Scenario: F1 help
	When the user presses the "F1" key on their keyboard
	Then the application should open a PDF file with instructions