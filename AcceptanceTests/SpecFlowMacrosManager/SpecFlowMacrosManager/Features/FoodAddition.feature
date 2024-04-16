Feature: FoodAddition

A feature for adding food to the database which later on go through verifications.

Background: 
	Given the user is logged in or registered
	And the user pressed the "Food" button on the tab menu

Scenario: Adding food to the database as an admin
	Given the user has pressed the "Add new food" button
	And the user has input the "Food name" and the "Description"
	And the user has checked the "Liquid" status
	When the user pressed the "Add food" button
	Then the food item has been added to the database
	And the action buttons of an admin have been shown

Scenario: Adding food to the database as a normal user
	Given the user has pressed the "Add new food" button
	And the user has input the "Food name" and the "Description"
	And the user has checked the "Liquid" status
	When the user pressed the "Add food" button
	Then the food item has been added to the database

Scenario: Changing verification statuses as an admin
	Given the user has selected a food item
	When the user pressed the "Change verification status" button
	Then the food's "IsVerified" variable changes it's state to either "True" or "False"

Scenario: Deleting seleceted food item as an admin
	Given the user has selected a food item
	When the user pressed the "Delete Selected Food" button
	Then the food item has been removed from the database
