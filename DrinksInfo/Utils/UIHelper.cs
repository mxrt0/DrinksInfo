using DrinksInfo.Models;

namespace DrinksInfo.Utils
{
    public static class UIHelper
    {
        private static List<DrinkCategory> drinkCategories;
        public static async Task DisplayCategories()
        {
            Console.WriteLine(Messages.MainMenuMessage);
            if (drinkCategories is null)
            {
                drinkCategories = await APIHelper.FetchDrinkCategories();
            }

            var sortedCategories = drinkCategories
                .OrderBy(c => c.StrCategory == "Other / Unknown" ? 1 : 0)
                .ThenBy(c => c.StrCategory)
                .ToList();

            Console.WriteLine(string.Join($"{Environment.NewLine}- - - - - - - - - - -{Environment.NewLine}", sortedCategories.Select(c => c.StrCategory)));
            Console.WriteLine();
        }
    }
}
