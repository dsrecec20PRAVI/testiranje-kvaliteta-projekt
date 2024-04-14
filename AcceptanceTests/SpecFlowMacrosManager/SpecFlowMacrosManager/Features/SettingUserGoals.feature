Feature: Setting user goals
As a user
I want to be able to set my intake and biometric goals

Background: the user is logged in
	And the user has no set goals
	And the user is currently positioned at the 'Add goal' page

Scenario: Empty intake goal form input
	When the user presses the 'Add intake goal' button
	Then a 'Invalid input. Please check your entries' error message should appear

Scenario: Empty biometric goal form input
	When the user presses the 'Add biometric goal' button
	Then a 'Please provide both current and target amounts' error message should appear

Scenario: Intake goal form reset
	When the user enters the following data: "Fat", "Maintain", "50", "25/12/2025" into the intake goal form
	And the user presses the reset button
	Then the form resets to it's initial state

Scenario: Biometric goal form reset
	When the user enters the following data: "Bench press", "30", "50", "25/12/2025" into the biometric goal form
	And the user presses the reset button
	Then the form resets to it's initial state

Scenario: Invalid date input in the intake goal form
	When the user enters the date "25/12/2022" into the intake goal form
	Then a "You can only choose future dates" error message should appear

Scenario: Invalid date input in the biometric goal form
	When the user enters the date "25/12/2022" into the biometric goal form
	Then a "You can only choose future dates" error message should appear

Scenario: Writing text into the input boxes
	When the user enter "asdfg" into the input boxes
	Then the input boxes shall remain empty

Scenario: Writing large numbers into the input boxes
	When the user enter "12345678" into the input boxes
	Then the input boxes shall contain "1234567"

Scenario: Setting a intake goal
	When the user enters the following data: "Fat", "Maintain", "50", "25/12/2025" into the intake goal form
	Then a "Intake goal added successfully!" message should appear
	And on the "Goals" page a "Fat" goal shall appear on the intake goal list with the description "Intake maintain 50g every day Goal date: 25/12/2025" 

Scenario: Setting a intake goal of the same type again
	Given the user already has an active "Fat" intake goal
	When the user enters the following data: "Fat", "Maintain", "50", "25/12/2025" into the intake goal form
	Then a "A goal of that type is already active" error message should appear

Scenario: Setting a biometric goal
	When the user enters the following data: "Weight", "76", "74", "25/12/2025" into the biometric goal form
	Then a "Biometric goal added successfully!" message should appear
	And on the "Goals" page a "Weight" goal shall appear on the biometric goal list with the description "Goal: 74kg Goal date: 25/12/2025" 

Scenario: Setting a biometric goal of the same type again
	Given the user already has an active "Weight" biometric goal
	When the user enters the following data: "Weight", "76", "74", "25/12/2025" into the biometric goal form
	Then a "A goal of that type is already active" error message should appear
