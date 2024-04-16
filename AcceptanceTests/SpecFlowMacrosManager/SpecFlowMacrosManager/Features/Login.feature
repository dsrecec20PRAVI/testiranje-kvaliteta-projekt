Feature: Login

A feature for logging in

Scenario: Login
	When I launch the app
	And I login
	Then I should see the MainForm
