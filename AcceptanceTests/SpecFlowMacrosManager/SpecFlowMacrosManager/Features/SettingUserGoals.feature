Feature: Setting user goals
As a user
I want to be able to set my intake and biometric goals

Background: the user is logged in
	And the user is logged in with a new account
	And the user is navigated to the Add goal page

Scenario: Empty intake goal form input
	When the user presses the Add intake goal button
	Then a Invalid input. Please check your entries error message should appear

Scenario: Empty biometric goal form input
	When the user presses the Add biometric goal button
	Then a Please provide both current and target amounts error message should appear

Scenario: Intake goal form reset
	When the user enters data into the intake goal form
	And the user presses the reset button on the intake goal form
	Then the intake goal form resets to it's initial state

Scenario: Biometric goal form reset
	When the user enters data into the biometric goal form
	And the user presses the reset button on the biometric goal form
	Then the biometric goal form resets to it's initial state

Scenario: Invalid date input in the intake goal form
	When the user enters a past date into the intake goal form
	And the user presses the Add intake goal button
	Then a You can only choose future dates error message should appear on the intake goal form

Scenario: Invalid date input in the biometric goal form
	When the user enters a past date into the biometric goal form
	And the user presses the Add biometric goal button
	Then a You can only choose future dates error message should appear on the biometric goal form

Scenario: Writing text into the input boxes
	When the user enter letters into the input boxes
	Then the input boxes shall remain empty

Scenario: Writing large numbers into the input boxes
	When the user enter eight digits into the input boxes
	Then the input boxes shall contain only seven digits

Scenario: Setting a intake goal
	When the user enters data into the intake goal form
	And the user presses the Add intake goal button
	Then a Intake goal added successfully message should appear

Scenario: Setting a biometric goal
	When the user enters data into the biometric goal form
	And the user presses the Add biometric goal button
	Then a Biometric goal added successfully message should appear 
