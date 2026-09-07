using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        bool start = true;
        while (start)
        {
        Console.InputEncoding = Encoding.UTF8;
        Console.WriteLine("Velkommen til aftensmad-finderen! Tryk q for at afslutte eller en hvilken som helst anden tast for at fortsætte. Eller tryk r for at få en tilfældig opskrift.");
        string input = Console.ReadLine();
            if (input?.ToLowerInvariant() == "q")
            {
                Console.WriteLine("Afslutter programmet!");
                start = false;
            }
            else if (input?.ToLowerInvariant() == "r")
            {
                RandomRecipe.GetRandomRecipe();
            }
            else
            {
                FridgeList.UserInput();
            }
        }
    }
        
}



class FridgeList
{
    public static void UserInput()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Indtast hvad du har i dit køkken, separeret af kommaer: ");
        string items = Console.ReadLine();

        List<string> fridgeItems = new List<string>();

        foreach (string item in items.Split(','))
        {
            fridgeItems.Add(item.Trim().ToLowerInvariant());
        }

        CR.CrossReference(fridgeItems);
    }
}

class RandomRecipe
{
    public static void GetRandomRecipe()
    {
        string[] lines = File.ReadAllLines("C:\\Users\\LaurelToro\\Documents\\C#\\Project Mad\\Opskrifter.csv", Encoding.UTF8);
        Random random = new Random();
        int randomIndex = random.Next(1, lines.Length);
        string[] columns = lines[randomIndex].Split(';');

        if (columns.Length >= 2)
        {
            string recipeName = columns[0];
            string ingredients = columns[1];
            Console.WriteLine("#############################################################");
            Console.WriteLine($"\nRandom aftensmad: {recipeName}");
            Console.WriteLine($"Ingredienser: {ingredients}\n");
            Console.WriteLine("#############################################################");
        }
    }
}

class CR
{
    public static void CrossReference(List<string> fridgeItems)
    {
        const int maxRecipes = 5;
        string[] lines = File.ReadAllLines("C:\\Users\\LaurelToro\\Documents\\C#\\Project Mad\\Opskrifter.csv", Encoding.UTF8);

        Console.WriteLine("\nAftensmad du har ingredienser til:\n");

        List<string> matchingRecipes = new List<string>();
        for (int i = 1; i < lines.Length; i++)
        {
            string[] columns = lines[i].Split(';');

            if (columns.Length < 2)
                continue;

            string recipeName = columns[0];
            string[] ingredients = columns[1].Split(',');

            List<string> matchingIngredients = new List<string>();

            foreach (string ingredient in ingredients)
            {
                string cleanIngredient = ingredient.Trim().ToLowerInvariant();
                if (fridgeItems.Contains(cleanIngredient))
                {
                    matchingIngredients.Add(cleanIngredient);
                }
            }

            if (matchingIngredients.Count == ingredients.Length || matchingIngredients.Count > 0)
            {
                if (matchingIngredients.Count == ingredients.Length)
                {
                    matchingRecipes.Add("Du har alle ingredienser til: " + recipeName);
                }
                else
                {
                    matchingRecipes.Add(recipeName + " - matches: " + string.Join(", ", matchingIngredients));
                }
            }
        }

        Random random = new Random();
        for (int i = matchingRecipes.Count - 1; i > 0; i--)
        {
            int randomIndex = random.Next(i + 1);
            string recipe = matchingRecipes[i];
            matchingRecipes[i] = matchingRecipes[randomIndex];
            matchingRecipes[randomIndex] = recipe;
        }

        for (int i = 0; i < Math.Min(maxRecipes, matchingRecipes.Count); i++)
        {
            Console.WriteLine(matchingRecipes[i]);
        }
    }
}
