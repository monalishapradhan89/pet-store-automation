using FluentAssertions;
using NUnit.Framework;
using PetStoreApiTests.Helpers;
using PetStoreApiTests.Models;
using PetStoreApiTests.Services;
using RestSharp;
using TechTalk.SpecFlow;
using TestAssertions = PetStoreApiTests.Helpers.AssertionHelper;

namespace PetStoreApiTests.StepDefinitions
{
    [Binding]
    public class PetStoreApiStepDefinitions
    {
        private readonly PetStoreApiService _apiService;
        private Pet _testPet = null!;
        private Pet _updatedPet = null!;
        private Pet _createdPet = null!;
        private RestResponse<Pet> _getResponse = null!;
        private RestResponse<Pet> _postResponse = null!;
        private RestResponse<Pet> _putResponse = null!;
        private RestResponse _deleteResponse = null!;
        private long _nonExistentPetId;

        public PetStoreApiStepDefinitions()
        {
            _apiService = new PetStoreApiService();
        }

        [Given(@"the Pet Store API is available")]
        public void GivenThePetStoreApiIsAvailable()
        {
            // This step ensures the API service is initialized
            _apiService.Should().NotBeNull("API service should be initialized");
        }

        [Given(@"I have valid pet data")]
        public void GivenIHaveValidPetData()
        {
            _testPet = TestDataHelper.CreateTestPet();
            _testPet.Should().NotBeNull("Test pet data should be created");
            _testPet.Name.Should().NotBeNullOrEmpty("Pet name should not be empty");
        }

        [Given(@"I have created a pet with a valid ID")]
        public async Task GivenIHaveCreatedAPetWithAValidId()
        {
            _testPet = TestDataHelper.CreateTestPet();
            _postResponse = await _apiService.CreatePetAsync(_testPet);
            
            TestAssertions.AssertSuccessStatusCode(_postResponse);
            _createdPet = _postResponse.Data!;
            _createdPet.Should().NotBeNull("Created pet should not be null");
            
            // Make sure the ID is properly set in the original test pet
            _testPet.Id = _createdPet.Id;
        }

        [Given(@"I have updated pet data")]
        public void GivenIHaveUpdatedPetData()
        {
            _updatedPet = TestDataHelper.CreateUpdatedPet(_createdPet);
            _updatedPet.Should().NotBeNull("Updated pet data should be created");
        }

        [Given(@"I have a non-existent pet ID")]
        public void GivenIHaveANonExistentPetId()
        {
            _nonExistentPetId = 999999999; // Using a very large ID that likely doesn't exist
        }

        [When(@"I send a POST request to create a pet")]
        public async Task WhenISendAPostRequestToCreateAPet()
        {
            _postResponse = await _apiService.CreatePetAsync(_testPet);
            _postResponse.Should().NotBeNull("POST response should not be null");
        }

        [When(@"I send a GET request to retrieve the pet by ID")]
        public async Task WhenISendAGetRequestToRetrieveThePetById()
        {
            long petId;
            if (_createdPet != null)
            {
                petId = _createdPet.Id;
                TestContext.WriteLine($"[Console] Retrieving Pet ID: {petId}");
            }
            else
            {
                petId = _nonExistentPetId;
                TestContext.WriteLine($"[Console] Retrieving non-existent Pet ID: {petId}");
            }
            
            _getResponse = await _apiService.GetPetByIdAsync(petId);
            _getResponse.Should().NotBeNull("GET response should not be null");
        }

        [When(@"I send a PUT request to update the pet")]
        public async Task WhenISendAPutRequestToUpdateThePet()
        {
            _putResponse = await _apiService.UpdatePetAsync(_updatedPet);
            _putResponse.Should().NotBeNull("PUT response should not be null");
        }

        [When(@"I update the pet with new details")]
        public async Task WhenIUpdateThePetWithNewDetails()
        {
            // Create updated pet with same ID but different data
            _updatedPet = TestDataHelper.CreateUpdatedPet(_createdPet);
            _updatedPet.Should().NotBeNull("Updated pet data should be created");
            
            // Send PUT request
            _putResponse = await _apiService.UpdatePetAsync(_updatedPet);
            _putResponse.Should().NotBeNull("PUT response should not be null");
        }

        [Then(@"the updated pet details should match the changes made")]
        public void ThenTheUpdatedPetDetailsShouldMatchTheChangesMade()
        {
            _putResponse.Data.Should().NotBeNull("Updated pet data should not be null");
            _putResponse.Data!.Id.Should().Be(_updatedPet.Id, "Pet ID should remain the same");
            _putResponse.Data.Name.Should().Be(_updatedPet.Name, "Pet name should be updated");
            _putResponse.Data.Status.Should().Be(_updatedPet.Status, "Pet status should be updated");
        }

        [When(@"I send a DELETE request to delete the pet")]
        public async Task WhenISendADeleteRequestToDeleteThePet()
        {
            _deleteResponse = await _apiService.DeletePetAsync(_createdPet.Id);
            _deleteResponse.Should().NotBeNull("DELETE response should not be null");
        }

        [When(@"I send a GET request to retrieve the same pet")]
        public async Task WhenISendAGetRequestToRetrieveTheSamePet()
        {
            // Make sure we have the ID from the POST response
            _postResponse.Data.Should().NotBeNull("POST response data should not be null");
            long petId = _postResponse.Data!.Id;
            petId.Should().BeGreaterThan(0, "Pet ID should be valid");
            
            // Store the created pet ID in the test pet for later comparison
            _testPet.Id = petId;
            
            // Get the pet using the ID from the POST response
            _getResponse = await _apiService.GetPetByIdAsync(petId);
            _getResponse.Should().NotBeNull("GET response should not be null");
        }

        [When(@"I send a GET request with an invalid pet ID")]
        public async Task WhenISendAGetRequestWithAnInvalidPetId()
        {
            _getResponse = await _apiService.GetPetByIdAsync(999999999);
            _getResponse.Should().NotBeNull("GET response should not be null");
        }

        [When(@"I send a DELETE request for the created pet")]
        public async Task WhenISendADeleteRequestForTheCreatedPet()
        {
            _deleteResponse = await _apiService.DeletePetAsync(_postResponse.Data!.Id);
            _deleteResponse.Should().NotBeNull("DELETE response should not be null");
        }

        [Then(@"the response should have a 2xx status code")]
        public void ThenTheResponseShouldHaveA2xxStatusCode()
        {
            // Check the most recent response
            if (_postResponse != null && _postResponse.ResponseStatus == ResponseStatus.Completed)
            {
                TestAssertions.AssertSuccessStatusCode(_postResponse);
            }
            else if (_getResponse != null && _getResponse.ResponseStatus == ResponseStatus.Completed)
            {
                TestAssertions.AssertSuccessStatusCode(_getResponse);
            }
            else if (_putResponse != null && _putResponse.ResponseStatus == ResponseStatus.Completed)
            {
                TestAssertions.AssertSuccessStatusCode(_putResponse);
            }
            else if (_deleteResponse != null && _deleteResponse.ResponseStatus == ResponseStatus.Completed)
            {
                TestAssertions.AssertSuccessStatusCode(_deleteResponse);
            }
        }

        [Then(@"the response should have a 4xx status code")]
        public void ThenTheResponseShouldHaveA4xxStatusCode()
        {
            if (_getResponse != null)
            {
                TestAssertions.AssertClientErrorStatusCode(_getResponse);
            }
        }

        [Then(@"the pet should be created successfully")]
        public void ThenThePetShouldBeCreatedSuccessfully()
        {
            _postResponse.Data.Should().NotBeNull("Created pet data should not be null");
            _postResponse.Data!.Id.Should().BeGreaterThan(0, "Pet ID should be greater than 0");
            _postResponse.Data.Name.Should().Be(_testPet.Name, "Pet name should match");
        }

        [Then(@"the response should contain the pet details")]
        public void ThenTheResponseShouldContainThePetDetails()
        {
            _postResponse.Data.Should().NotBeNull("Response should contain pet data");
            TestAssertions.AssertPetEquals(_testPet, _postResponse.Data!);
        }

        [Then(@"the pet details should match the created pet data")]
        public void ThenThePetDetailsShouldMatchTheCreatedPetData()
        {
            _getResponse.Data.Should().NotBeNull("Retrieved pet data should not be null");
            TestAssertions.AssertPetEquals(_createdPet, _getResponse.Data!);
        }

        [Then(@"the pet should be updated successfully")]
        public void ThenThePetShouldBeUpdatedSuccessfully()
        {
            _putResponse.Data.Should().NotBeNull("Updated pet data should not be null");
            _putResponse.Data!.Name.Should().Be(_updatedPet.Name, "Pet name should be updated");
            _putResponse.Data.Status.Should().Be(_updatedPet.Status, "Pet status should be updated");
        }

        [Then(@"the pet should be deleted successfully")]
        public async Task ThenThePetShouldBeDeletedSuccessfully()
        {
            // First, verify the DELETE request was successful
            TestAssertions.AssertSuccessStatusCode(_deleteResponse);
            
            // Next, try to retrieve the deleted pet and expect a 404
            var verifyResponse = await _apiService.GetPetByIdAsync(_createdPet.Id);
            verifyResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound, "Pet should be deleted and not found");
        }

        [Then(@"the response should indicate the pet was not found")]
        public void ThenTheResponseShouldIndicateThePetWasNotFound()
        {
            TestAssertions.AssertNotFoundStatusCode(_getResponse);
        }

        [Then(@"the pet data from POST should match the GET response")]
        public void ThenThePetDataFromPostShouldMatchTheGetResponse()
        {
            _postResponse.Data.Should().NotBeNull("POST response data should not be null");
            _getResponse.Data.Should().NotBeNull("GET response data should not be null");
            
            TestAssertions.AssertPetEquals(_postResponse.Data!, _getResponse.Data!);
        }

        [Then(@"both responses should have 2xx status codes")]
        public void ThenBothResponsesShouldHave2xxStatusCodes()
        {
            TestAssertions.AssertSuccessStatusCode(_postResponse);
            TestAssertions.AssertSuccessStatusCode(_getResponse);
        }
    }
}
