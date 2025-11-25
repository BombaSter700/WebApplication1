using Microsoft.AspNetCore.Mvc.RazorPages;
using WebApplication1.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Pages.Products
{
    public class IndexModel : PageModel
    {
        public List<Product> Products { get; set; } = new List<Product>();

        [TempData]
        public string? ResponseMessage { get; set; }

        public void OnGet()
        {
            Products = FakeDatabase._products;
        }
    }
}
