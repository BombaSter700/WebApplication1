using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Helpers;

namespace WebApplication1.Pages.Products
{
    public class CreateModel : PageModel
    {
        [BindProperty]
        public Product NewProduct { get; set; } = new Product();

        [TempData]
        public string? ResponseMessage { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (NewProduct.Price < 1000)
            {
                ResponseMessage = "Цена товара не может быть меньше 1000 ₽";
                return Page();
            }

            // Авто ID
            int newId = FakeDatabase._products.Max(x => x.Id) + 1;
            NewProduct.Id = newId;

            FakeDatabase._products.Add(NewProduct);
            ResponseMessage = "Товар успешно добавлен";

            return RedirectToPage("Index");
        }
    }
}
