using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using RecipeExtraction.Model;
using RecipeExtraction.Service;
using RecipeExtraction.Services;

namespace Recipix.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ImageRecognitionService imageRecognitionService;
        private readonly RecipeExtractorService recipeExtractorService;

        [BindProperty]
        public IFormFile? ImageFile { get; set; }
        public Recipe? Recipe { get; set; }
        public string? UploadedImageBase64 { get; set; }

        public IndexModel(ImageRecognitionService imageRecognitionService, RecipeExtractorService recipeExtractorService)
        {
            this.imageRecognitionService = imageRecognitionService;
            this.recipeExtractorService = recipeExtractorService;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if(ImageFile == null || ImageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "Please upload a valid image file.");
                return Page();
            }

            using var ms = new MemoryStream();
            await ImageFile.CopyToAsync(ms);
            var imageBytes = ms.ToArray();

            UploadedImageBase64 = $"data:{ImageFile.ContentType};base64,{Convert.ToBase64String(imageBytes)}";

            var dishName = await imageRecognitionService.IdentifyDishAsync(imageBytes);
            Recipe = await recipeExtractorService.GetRecipeFromQueryAsync(dishName);

            return Page();
        }
    }
}
