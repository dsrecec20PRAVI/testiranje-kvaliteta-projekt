Feature: User stats tracking
As a user
I want to be able to track my inputs related to my goals
I want to be shown a graph of my inputs
I want to be shown an analysis of my goal 

Background: 
	Given the user is logged in
	And the user is currently at the "Add goals" page

Scenario: Stats of a newly made intake goal
	Given the user has no active "Water" intake goal
	When the user sets a new intake goal with the data "Water", "Maintain", "2000", "25/12/2025"
	And the user navigates to the "Goals" page
	And the user presses the "Details" button under the "Water" intake goal
	Then the user should be shown an empty graph
	And the user should be shown an analysis of their goal

Scenario: Stats of a newly made biometric goal
	Given the user has no active "Bench press" intake goal
	When the user sets a new biometric goal with the data "Bench press", "30", "50", "25/12/2025"
	And the user navigates to the "Goals" page
	And the user presses the "Details" button under the "Bench press" biometric goal
	Then the user should be shown an empty graph
	And the user should be shown an analysis of their goal

Scenario: New data on the intake goal stats graph
	Given the user has an active "Water" intake goal
	And the user is currently at the "Today" page
	When the user logs an intake of "600ml" of water
	And the user navigates to the "Goals" page
	And the user presses the "Details" button under the "Water" intake goal
	Then the user should be shown a graph with the newest log of "600ml"

Scenario: New data on the biometric goal stats graph
	Given the user has an active "Bench press" biometric goal
	And the user is currently at the "Today" page
	When the user logs a new bench press record of "45kg" of water
	And the user navigates to the "Goals" page
	And the user presses the "Details" button under the "Bench press" biometric goal
	Then the user should be shown a graph with the newest log of "45kg"
