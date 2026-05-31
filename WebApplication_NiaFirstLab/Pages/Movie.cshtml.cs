using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApplication_NiaFirstLab.Pages
{
    public class MovieModel : PageModel
    {
        private readonly List<string> fruits = new List<string>
        {
            "Banana",
            "Apple",
            "Grape",
            "Apricot",
            "Mango"
        };

        public int RandomNumber { get; set; }

        public string FruitOfTheDay { get; set; } = null!;

        public void OnGet()
        {
            this.RandomNumber = Random.Shared.Next(1, 101); // 1-100
            this.FruitOfTheDay = fruits[Random.Shared.Next(0, fruits.Count)];
        }
    }
}
