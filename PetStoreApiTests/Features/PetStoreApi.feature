Feature: Pet Store API Testing
    As a QA Engineer
    I want to test the Pet Store API endpoints
    So that I can ensure the API functions correctly with different HTTP methods and status codes

Background:
    Given the Pet Store API is available

@BDD
Scenario: Create a new pet using POST request
    Given I have valid pet data
    When I send a POST request to create a pet
    Then the response should have a 2xx status code
    And the pet should be created successfully
    And the response should contain the pet details

@BDD
Scenario: Retrieve a pet using GET request
    Given I have created a pet with a valid ID
    When I send a GET request to retrieve the pet by ID
    Then the response should have a 2xx status code
    And the pet details should match the created pet data

@BDD
Scenario: Update an existing pet using PUT request
    Given I have created a pet with a valid ID
    When I update the pet with new details
    Then the response should have a 2xx status code
    And the updated pet details should match the changes made

@BDD
Scenario: Delete a pet using DELETE request
    Given I have created a pet with a valid ID
    When I send a DELETE request to delete the pet
    Then the response should have a 2xx status code
    And the pet should be deleted successfully

@BDD
Scenario: Attempt to retrieve a non-existent pet
    Given I have a non-existent pet ID
    When I send a GET request to retrieve the pet by ID
    Then the response should have a 4xx status code
    And the response should indicate the pet was not found

@BDD
Scenario: Verify POST-GET data consistency
    Given I have valid pet data
    When I send a POST request to create a pet
    And I send a GET request to retrieve the same pet
    Then the pet data from POST should match the GET response
    And both responses should have 2xx status codes

@BDD
Scenario: Test different status codes
    Given I have valid pet data
    When I send a POST request to create a pet
    Then the response should have a 2xx status code
    When I send a GET request with an invalid pet ID
    Then the response should have a 4xx status code
    When I send a DELETE request for the created pet
    Then the response should have a 2xx status code
