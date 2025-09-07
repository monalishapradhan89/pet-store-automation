# Pet Store API Test Automation

This project is a test automation framework for the Pet Store API (https://petstore.swagger.io/), built using C# with SpecFlow and RestSharp.

## Testing Approaches

This framework demonstrates two different testing approaches for API testing:

### 1. Direct API Tests (NUnit)

Traditional unit test style using NUnit for direct API verification. These tests:
- Are located in `DirectApiTests.cs`
- Use straightforward test methods with clear assertions
- Focus on individual API operations
- Can be run with the filter `Category=DirectTest`

### 2. BDD Tests (SpecFlow)

Behavior-Driven Development approach using SpecFlow. These tests:
- Are defined in Gherkin in the `Features/PetStoreApi.feature` file
- Implement user-friendly, natural language scenarios
- Are implemented in `StepDefinitions/PetStoreApiStepDefinitions.cs`
- Can be run with the filter `Category=BDD`

**Note**: Some tests may occasionally fail due to limitations of the public Pet Store API, which is used by many people simultaneously.

## What We're Testing

### API Tests (6 Test Methods)

Our direct API tests verify that we can:

✅ **Create pets** - Successfully POST new pet data  
✅ **Get pets** - Retrieve pet details by ID  
✅ **Update pets** - Modify existing pet information  
✅ **Delete pets** - Remove pets from the database  
✅ **Handle errors** - Properly handle non-existent pets (404)  
✅ **Verify data consistency** - Ensure POST and GET operations return matching data

Each test method in `DirectApiTests.cs` focuses on a specific API operation or validation requirement.

### Key Validations

We explicitly validate three key requirements:

1. **Multiple status codes** - Our tests verify:
   - 200 OK (successful operations including creation)
   - 404 Not Found (when pets don't exist)
   - 400 Bad Request (when invalid data is provided)

2. **POST-GET consistency** - We explicitly verify that:
   - Data created with POST operations can be retrieved with GET
   - The retrieved data matches exactly what was created
   - All fields (ID, name, status, etc.) are consistent between operations

These validations are implemented in both direct API tests (`PostGetConsistency_ShouldHaveMatchingData`) and BDD scenarios.

### BDD Scenarios (7 Scenarios)

Our SpecFlow feature file includes human-readable scenarios that test:

1. **Creating pets** via POST request
2. **Retrieving pets** via GET request  
3. **Updating pets** via PUT request
4. **Deleting pets** via DELETE request
5. **Error handling** for non-existent pets 
6. **Data consistency** between POST and GET operations (verify POST data matches GET response)
7. **Status code verification** (2xx and 4xx)

## Running the Tests

Run all tests:
```bash
dotnet test
```

Run only direct NUnit tests:
```bash
dotnet test --filter "Category=DirectTest"
```

Run only BDD tests:
```bash
dotnet test --filter "Category=BDD"
```

Run a specific test by name:
```bash
dotnet test --filter "Name=CreatePet_ShouldReturnSuccessStatusCode"
```

See detailed test output:
```bash
dotnet test --logger "console;verbosity=detailed"
```

## Project Structure

- **Models/** - Data models for the API (Pet, Category, Tag)
- **Services/** - API client for making HTTP requests
- **Helpers/** - Test data generation and assertion utilities
- **Features/** - BDD scenarios in Gherkin syntax
- **StepDefinitions/** - SpecFlow step implementations
- **DirectApiTests.cs** - NUnit direct API tests

## Tech Stack

- **C#** - Primary programming language
- **SpecFlow** - BDD test framework
- **NUnit** - Test runner and assertion framework
- **RestSharp** - REST API client
- **FluentAssertions** - Readable assertions

## Comparing Approaches

### Direct NUnit Tests

**Advantages:**
- Simpler to implement for developers familiar with unit testing
- More straightforward debugging
- Cleaner code organization with each test focusing on a single operation
- Better suited for edge cases and technical validations

**Example:**
```csharp
[Test]
[Category("DirectTest")]
public async Task CreatePet_ShouldReturnSuccessStatusCode()
{
    // Arrange
    var pet = TestDataHelper.CreateTestPet();
    
    // Act
    var response = await _apiService.CreatePetAsync(pet);
    
    // Assert
    AssertionHelper.AssertSuccessStatusCode(response);
    Assert.That(response.Data, Is.Not.Null);
}
```

### BDD Tests

**Advantages:**
- Readable by non-technical stakeholders
- Serves as living documentation of system behavior
- Scenarios map directly to business requirements
- Better for communicating test coverage with the team

**Example:**
```gherkin
@BDD
Scenario: Create a new pet using POST request
    Given I have valid pet data
    When I send a POST request to create a pet
    Then the response should have a 2xx status code
    And the pet should be created successfully
    And the response should contain the pet details
```

Both approaches have value, and this project demonstrates how they can be used together effectively.

**Note on API Limitations:** The public Pet Store API is shared across many users, so occasional rate limiting or inconsistent responses may occur, leading to sporadic test failures. This is expected behavior when working with public APIs.
