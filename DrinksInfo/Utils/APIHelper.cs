using DrinksInfo.Models;
using Newtonsoft.Json;

namespace DrinksInfo.Utils;
public static class APIHelper
{
    public static async Task<List<DrinkInfo>> FetchAllDrinks()
    {
        string baseApiUrl = @"https://www.thecocktaildb.com/api/json/v1/1/search.php?f={0}";

        List<DrinkInfo> drinks = new List<DrinkInfo>();
        using var client = new HttpClient();

        var alphabet = Enumerable.Range('a', 26).Select(l => (char)l);
        foreach (var letter in alphabet)
        {
            string apiUrl = string.Format(baseApiUrl, letter);

            var response = await client.GetAsync(apiUrl);

            if (!response.IsSuccessStatusCode)
            {
                continue;
            }

            var jsonResponse = await response.Content.ReadAsStringAsync();

            var drinkResponse = JsonConvert.DeserializeObject<DrinkResponse>(jsonResponse);
            if (drinkResponse?.Drinks is not null)
            {
                drinks.AddRange(drinkResponse.Drinks);
            }
        }

        return drinks;
    }

    public static async Task<List<DrinkCategory>> FetchDrinkCategories()
    {
        string categoriesUrl = @"https://www.thecocktaildb.com/api/json/v1/1/list.php?c=list";

        List<DrinkCategory> drinkCategories = new List<DrinkCategory>();

        using var client = new HttpClient();

        var response = await client.GetAsync(categoriesUrl);

        var jsonResponse = await response.Content.ReadAsStringAsync();

        var drinkResponse = JsonConvert.DeserializeObject<DrinkCategoryResponse>(jsonResponse);

        if (drinkResponse?.Drinks is not null)
        {
            drinkCategories.AddRange(drinkResponse.Drinks);
        }
        return drinkCategories;
    }
}
