using Newtonsoft.Json;
using NUnit.Framework;
using PetStoreApiTests.Models;
using RestSharp;

namespace PetStoreApiTests.Services
{
    public class PetStoreApiService
    {
        private readonly RestClient _client;
        private const string BaseUrl = "https://petstore.swagger.io/v2";

        public PetStoreApiService()
        {
            _client = new RestClient(BaseUrl);
        }

        public async Task<RestResponse<Pet>> CreatePetAsync(Pet pet)
        {
            var request = new RestRequest("/pet", Method.Post);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(pet);
            
            return await _client.ExecuteAsync<Pet>(request);
        }

        public async Task<RestResponse<Pet>> GetPetByIdAsync(long petId)
        {
            var request = new RestRequest($"/pet/{petId}", Method.Get);
            request.AddHeader("Accept", "application/json");
            
            return await _client.ExecuteAsync<Pet>(request);
        }

        public async Task<RestResponse<Pet>> UpdatePetAsync(Pet pet)
        {
            var request = new RestRequest("/pet", Method.Put);
            request.AddHeader("Content-Type", "application/json");
            request.AddJsonBody(pet);
            
            return await _client.ExecuteAsync<Pet>(request);
        }

        public async Task<RestResponse> DeletePetAsync(long petId)
        {
            TestContext.WriteLine($"[Console] DeletePetAsync Deleting Pet ID: {petId}");
            var Part_URL = $"/pet/{petId}";
            TestContext.WriteLine($"[Console] DeletePetAsync URL: {Part_URL}");
            var request = new RestRequest(Part_URL, Method.Delete);
            request.AddHeader("Accept", "application/json");
            
            return await _client.ExecuteAsync(request);
        }

        public async Task<RestResponse<List<Pet>>> GetPetsByStatusAsync(string status)
        {
            var request = new RestRequest("/pet/findByStatus", Method.Get);
            request.AddParameter("status", status);
            request.AddHeader("Accept", "application/json");
            
            return await _client.ExecuteAsync<List<Pet>>(request);
        }

        public Pet CreateSamplePet(long id, string name = "TestPet", string status = "available")
        {
            return new Pet
            {
                Id = id,
                Name = name,
                Status = status,
                Category = new Category { Id = 1, Name = "Dogs" },
                PhotoUrls = new List<string> { "https://example.com/photo1.jpg" },
                Tags = new List<Tag> { new Tag { Id = 1, Name = "friendly" } }
            };
        }
    }
}
