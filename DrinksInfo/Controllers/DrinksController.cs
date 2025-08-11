using DrinksInfo.Utils;
using DrinksInfo.Utils.Enums;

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

            (bool isInputValid, DrinkCategoryOption? category) result = await Validator.IsUserInputValid(userInput);
            while (!result.isInputValid)
            {
                Console.WriteLine(Messages.InvalidInputMessage);
                userInput = Console.ReadLine();
                result = await Validator.IsUserInputValid(userInput);
            }

            await HandleUserInput(userInput);
        }

        public async Task HandleUserInput(string userInput)
        {
            Console.ReadKey();
        }
    }
}
