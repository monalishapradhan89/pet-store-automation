using TechTalk.SpecFlow;

namespace PetStoreApiTests
{
    [Binding]
    public class TestHooks
    {
        [BeforeScenario]
        public void BeforeScenario(ScenarioContext scenarioContext)
        {
            Console.WriteLine($"Starting scenario: {scenarioContext.ScenarioInfo.Title}");
        }

        [AfterScenario]
        public void AfterScenario(ScenarioContext scenarioContext)
        {
            if (scenarioContext.TestError != null)
            {
                Console.WriteLine($"Scenario failed: {scenarioContext.TestError.Message}");
            }
            else
            {
                Console.WriteLine($"Scenario completed successfully: {scenarioContext.ScenarioInfo.Title}");
            }
        }

        [BeforeFeature]
        public static void BeforeFeature(FeatureContext featureContext)
        {
            Console.WriteLine($"Starting feature: {featureContext.FeatureInfo.Title}");
        }

        [AfterFeature]
        public static void AfterFeature(FeatureContext featureContext)
        {
            Console.WriteLine($"Feature completed: {featureContext.FeatureInfo.Title}");
        }
    }
}
