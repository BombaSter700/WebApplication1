using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Helpers;

namespace WebApplication1.Pages.Products
{
    public class EditClassModelModel : PageModel
    {
        [BindProperty]
        public Product MyProduct { get; set; } = new Product();

        [TempData]
        public string? ResponseMessage { get; set; }

        public IActionResult OnGet(int Id)
        {
            try
            {
                var product = FakeDatabase._products.FirstOrDefault(x => x.Id == Id);

                if (product == null)
                {
                    throw new Exception($"Товар с ID {Id} не найден.");
                }

                MyProduct = product;
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return Page();
        }

        public IActionResult OnPost()
        {
            try
            {
                var product = FakeDatabase._products.FirstOrDefault(x => x.Id == MyProduct.Id);

                if (product == null)
                {
                    throw new Exception($"Товар с ID {MyProduct.Id} не существует.");
                }

                if (MyProduct.Price < 1000)
                {
                    ResponseMessage = "Цена товара не может быть ниже 1000 ₽";
                    return Page();
                }

                product.Name = MyProduct.Name;
                product.Code = MyProduct.Code;
                product.Price = MyProduct.Price;
                product.Quantity = MyProduct.Quantity;

                ResponseMessage = "Товар успешно обновлен";
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return RedirectToPage("Index");
        }
    }
}
