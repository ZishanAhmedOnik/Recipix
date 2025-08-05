using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.PromptTemplates.Handlebars;
using RecipeExtraction.Model;
using System.Text.Json;

namespace RecipeExtraction.Service
{
    public class RecipeExtractorService
    {
        private readonly Kernel _kernel;
        private readonly KernelFunction _extractFunction;

        public RecipeExtractorService(string endPoint, string apiKey, string deployment)
        {
            var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", "ExtractRecipe.prompt.yaml");

            _kernel = Kernel.CreateBuilder()
                .AddAzureOpenAIChatCompletion(deploymentName: deployment, endpoint: endPoint, apiKey: apiKey)
                .Build();

            var handlebarsPromptYaml = File.ReadAllText(promptPath);
            var templateFactory = new HandlebarsPromptTemplateFactory();
            _extractFunction = _kernel.CreateFunctionFromPromptYaml(handlebarsPromptYaml, templateFactory);
        }

        public async Task<Recipe> GetRecipeFromQueryAsync(string dishName)
        {
            var args = new KernelArguments
            {
                { "dish", dishName }
            };
            var result = await _kernel.InvokeAsync(_extractFunction, args);
            try
            {
                var recipe = JsonSerializer.Deserialize<Recipe>(result.ToString(), new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return recipe ?? new Recipe { Name = "Failed to parse recipe" };
            }
            catch
            {
                return new Recipe { Name = "Error: Invalid JSON", Steps = new List<string> { result.ToString() } };
            }
        }
    }
}
