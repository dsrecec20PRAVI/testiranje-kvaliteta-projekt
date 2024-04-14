Feature: Document generating
As a user
I want ot be able to export my logs as a .csv document

Background: 
	Given the user is logged in
	And the user has a data set of "Water" intake logs
	And the user has a data set of "Bench press" biometric logs
	And the user is currently at the "Goals" page

Scenario: Generating a document based on a intake goal
	When the user presses the "Details" button under the "Water" intake goal
	And the user then presses the "Export as CSV" button
	Then a success message shall appear with the export path to the .csv document
	And a .csv document should be generated at the given path
	And the .csv document should have the right data of the logs data set

Scenario: Generating a document based on a biometric goal
	When the user presses the "Details" button under the "bench press" intake goal
	And the user then presses the "Export as CSV" button
	Then a success message shall appear with the export path to the .csv document
	And a .csv document should be generated at the given path
	And the .csv document should have the right data of the logs data set
