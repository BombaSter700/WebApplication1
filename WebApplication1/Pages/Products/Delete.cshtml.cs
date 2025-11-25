using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Helpers;

namespace WebApplication1.Pages.Products
{
    public class DeleteModel : PageModel
    {
        public Product? Product { get; set; }

        public IActionResult OnGet(int id)
        {
            Product = FakeDatabase._products.FirstOrDefault(x => x.Id == id);

            if (Product == null)
            {
                return NotFound($"Товар с ID {id} не найден!");
            }

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            var product = FakeDatabase._products.FirstOrDefault(x => x.Id == id);

            if (product == null)
            {
                return NotFound($"Товар с ID {id} не найден!");
            }

            FakeDatabase._products.Remove(product);

            TempData["ResponseMessage"] = $"Товар \"{product.Name}\" успешно удалён.";

            return RedirectToPage("Index");
        }
    }
}
