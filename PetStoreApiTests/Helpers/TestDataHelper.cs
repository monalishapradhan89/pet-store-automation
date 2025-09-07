using PetStoreApiTests.Models;

namespace PetStoreApiTests.Helpers
{
    public static class TestDataHelper
    {
        private static readonly Random Random = new Random();

        public static long GenerateRandomId()
        {
            return Random.Next(100000, 99999999);
        }

        public static Pet CreateTestPet(long? id = null, string? name = null, string? status = null)
        {
            return new Pet
            {
                Id = id ?? GenerateRandomId(),
                Name = name ?? $"TestPet_{DateTime.Now.Ticks}",
                Status = status ?? "available",
                Category = new Category 
                { 
                    Id = 1, 
                    Name = "TestCategory" 
                },
                PhotoUrls = new List<string> 
                { 
                    "https://example.com/photo1.jpg",
                    "https://example.com/photo2.jpg"
                },
                Tags = new List<Tag> 
                { 
                    new Tag { Id = 1, Name = "test" },
                    new Tag { Id = 2, Name = "automation" }
                }
            };
        }

        public static Pet CreateUpdatedPet(Pet originalPet)
        {
            return new Pet
            {
                Id = originalPet.Id,
                Name = $"Updated_{originalPet.Name}",
                Status = "sold",
                Category = new Category 
                { 
                    Id = 2, 
                    Name = "UpdatedCategory" 
                },
                PhotoUrls = originalPet.PhotoUrls,
                Tags = new List<Tag> 
                { 
                    new Tag { Id = 3, Name = "updated" }
                }
            };
        }
    }
}
