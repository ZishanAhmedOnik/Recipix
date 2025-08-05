using Azure;
using Azure.AI.Vision.ImageAnalysis;

namespace RecipeExtraction.Services
{
    public class ImageRecognitionService
    {
        private readonly ImageAnalysisClient client;

        public ImageRecognitionService(string endPoint, string apiKey)
        {
            client = new ImageAnalysisClient(new Uri(endPoint), new AzureKeyCredential(apiKey));
        }

        public async Task<string> IdentifyDishAsync(byte[] imageBytes)
        {
            var caption = string.Empty;

            try
            {
                ImageAnalysisResult result = await client.AnalyzeAsync(
                    new BinaryData(imageBytes), VisualFeatures.Caption | VisualFeatures.Tags);

                if (result.Caption is not null && !string.IsNullOrEmpty(result.Caption.Text))
                {
                    caption = result.Caption.Text;
                }
                else
                {
                    caption = result.Tags.Values.FirstOrDefault()?.Name ?? string.Empty;
                }
            }
            catch (RequestFailedException ex)
            {
                caption = $"Error analyzing image: {ex.Message}";
            }

            return caption;
        }
    }
}
