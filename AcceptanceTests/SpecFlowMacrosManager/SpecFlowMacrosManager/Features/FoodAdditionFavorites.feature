Feature: FoodAdditionFavorites

A feature for adding food to favorites and configuring them. It is possible to filter favorites

Background: 
	Given the user is logged in or registered
	And the user pressed the "Food" button on the tab menu

Scenario: Adding food to favorites
	When the user has selected a food item from the table
	And the user has pressed the "Add selected to Favorites" button
	Then the food item is added to the favorites in the database
	And the button "Add selected to Favorites" turns into "Remove selected from Favorites"

Scenario: Filtering favorites
	When the user has added food items to their favorites
	And the user has pressed the "Favorites" button
	Then the app filters the table by the favorites added
	And the user has the option to press "Clear filter" button

Scenario: Removing food from favorites
	When the user has selected a food item from the table
	And the user has added food items to their favorites
	And the user has pressed the "Remove selected from favorites" button
	Then the food item is removed from the favorites in the database
	And the button "Remove selected from favorites" turns into "Add selected to Favorites"
	