using NUnit.Framework;
using PetStoreApiTests.Services;
using PetStoreApiTests.Helpers;
using PetStoreApiTests.Models;
using FluentAssertions;
using TestAssertions = PetStoreApiTests.Helpers.AssertionHelper;

namespace PetStoreApiTests
{
    [TestFixture]
    [Category("DirectTest")]
    public class PetStoreApiDirectTests
    {
        private PetStoreApiService _apiService = null!;

        [SetUp]
        public void Setup()
        {
            _apiService = new PetStoreApiService();
        }

        [Test]
        public async Task CreatePet_ShouldReturnSuccessStatusCode()
        {
            // Arrange
            var testPet = TestDataHelper.CreateTestPet();

            // Act
            var response = await _apiService.CreatePetAsync(testPet);

            // Assert
            TestAssertions.AssertSuccessStatusCode(response);
            response.Data.Should().NotBeNull();

            TestContext.WriteLine($"[Console] Test Pet Name: {testPet.Name}");

            response.Data!.Name.Should().Be(testPet.Name, $"Pet name should match '{testPet.Name}'");
        }

        [Test]
        public async Task GetPet_WithValidId_ShouldReturnPet()
        {
            // Arrange
            var testPet = TestDataHelper.CreateTestPet();
            var createResponse = await _apiService.CreatePetAsync(testPet);
            TestAssertions.AssertSuccessStatusCode(createResponse);

            // Act
            var getResponse = await _apiService.GetPetByIdAsync(createResponse.Data!.Id);

            // Assert
            TestAssertions.AssertSuccessStatusCode(getResponse);
            TestAssertions.AssertPetEquals(createResponse.Data!, getResponse.Data!);
        }

        [Test]
        public async Task GetPet_WithInvalidId_ShouldReturn404()
        {
            // Arrange
            var invalidId = 999635L;

            // Act
            var response = await _apiService.GetPetByIdAsync(invalidId);

            // Assert
            TestAssertions.AssertNotFoundStatusCode(response);
        }

        [Test]
        public async Task UpdatePet_ShouldReturnSuccessStatusCode()
        {
            // Arrange
            var testPet = TestDataHelper.CreateTestPet();
            var createResponse = await _apiService.CreatePetAsync(testPet);
            TestAssertions.AssertSuccessStatusCode(createResponse);

            var updatedPet = TestDataHelper.CreateUpdatedPet(createResponse.Data!);

            // Act
            var updateResponse = await _apiService.UpdatePetAsync(updatedPet);

            // Assert
            TestAssertions.AssertSuccessStatusCode(updateResponse);
            updateResponse.Data.Should().NotBeNull();
            updateResponse.Data!.Name.Should().Be(updatedPet.Name);
            updateResponse.Data.Status.Should().Be(updatedPet.Status);
        }

        [Test]
        public async Task DeletePet_ShouldReturnSuccessStatusCode()
        {
            // Arrange
            var testPet = TestDataHelper.CreateTestPet();
            var createResponse = await _apiService.CreatePetAsync(testPet);
            //TestAssertions.AssertSuccessStatusCode(createResponse);
            TestContext.WriteLine($"[Console] Created Pet ID: {createResponse.Data?.Id}");

            // Ensure createResponse.Data is not null before accessing its Id
            createResponse.Data.Should().NotBeNull("Create response data should not be null");

            // Act
            var deleteResponse = await _apiService.DeletePetAsync(createResponse.Data!.Id);
            TestContext.WriteLine($"[Console] DeletePetAsync response: {deleteResponse}");


            // Assert
            TestAssertions.AssertSuccessStatusCode(deleteResponse);

            // Verify deletion by trying to get the pet (should return 404)
            var getResponse = await _apiService.GetPetByIdAsync(createResponse.Data.Id);
            TestAssertions.AssertNotFoundStatusCode(getResponse);
        }

        [Test]
        public async Task PostGetConsistency_ShouldHaveMatchingData()
        {
            // Arrange
            var testPet = TestDataHelper.CreateTestPet();
            TestContext.WriteLine($"[Console] Created test pet with Name: {testPet.Name}, Status: {testPet.Status}");

            // Act - Part 1: Create pet with POST
            var postResponse = await _apiService.CreatePetAsync(testPet);
            TestAssertions.AssertSuccessStatusCode(postResponse);
            postResponse.Data.Should().NotBeNull("POST response data should not be null");
            TestContext.WriteLine($"[Console] POST created pet with ID: {postResponse.Data!.Id}");

            // Act - Part 2: Retrieve pet with GET
            var getResponse = await _apiService.GetPetByIdAsync(postResponse.Data!.Id);
            TestAssertions.AssertSuccessStatusCode(getResponse);
            getResponse.Data.Should().NotBeNull("GET response data should not be null");
            TestContext.WriteLine($"[Console] GET retrieved pet with Name: {getResponse.Data!.Name}");

            // Assert - Verify data consistency between POST and GET
            TestContext.WriteLine($"[Console] Comparing POST and GET response data...");
            getResponse.Data!.Id.Should().Be(postResponse.Data!.Id, "Pet ID should match between POST and GET");
            getResponse.Data!.Name.Should().Be(postResponse.Data!.Name, "Pet Name should match between POST and GET");
            getResponse.Data!.Status.Should().Be(postResponse.Data!.Status, "Pet Status should match between POST and GET");
            
            // Deep equality check of all properties
            TestAssertions.AssertPetEquals(postResponse.Data!, getResponse.Data!);
            TestContext.WriteLine($"[Console] POST and GET data consistency verified successfully");
        }

    }
}
