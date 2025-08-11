using DrinksInfo.Utils;

namespace DrinksInfo.Controllers
{
    public class DrinksController
    {
        public DrinksController()
        {

        }

        public async Task MainMenu()
        {
            await UIHelper.DisplayCategories();

            string? userInput = Console.ReadLine();
        }
    }
}
