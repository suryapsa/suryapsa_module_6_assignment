namespace suryapsa_module_6_assignment;

public partial class RecipeListPage : ContentPage
{

    public List<Recipe> Recipes = new List<Recipe>()
    {
        new Recipe
            {
                Title = "Garlic Butter Chicken",
                Category = "Dinner",
                PrepTime = "30 minutes",
                Description = "Juicy chicken cooked in a rich garlic butter sauce.",
                Ingredients = "Chicken breasts, Butter, Garlic, Parsley, Lemon juice, Salt, Pepper",
                Instructions = "1. Melt butter and sauté garlic.\n2. Add chicken and cook until golden.\n3. Add lemon juice and parsley.\n4. Serve hot with rice or veggies.",
                Image = "garlic_chicken.jpg"
            },
            new Recipe
            {
                Title = "Chicken Fried Rice",
                Category = "Asian",
                PrepTime = "25 minutes",
                Description = "Classic fried rice with scrambled eggs and tender chicken pieces.",
                Ingredients = "Cooked rice, Chicken, Eggs, Carrots, Peas, Soy sauce, Garlic, Oil",
                Instructions = "1. Cook chicken pieces until golden.\n2. Scramble eggs and mix with rice.\n3. Add veggies and soy sauce.\n4. Stir-fry everything together.",
                Image = "chicken_fried_rice.jpg"
            },
            new Recipe
            {
                Title = "Spicy Chicken Curry",
                Category = "Indian",
                PrepTime = "45 minutes",
                Description = "A flavorful chicken curry simmered in aromatic spices.",
                Ingredients = "Chicken, Onions, Tomatoes, Garlic, Ginger, Chili powder, Curry powder",
                Instructions = "1. Sauté onions, garlic, and ginger.\n2. Add spices and chicken.\n3. Add tomatoes and simmer until tender.\n4. Serve with rice or naan.",
                Image = "spicy_chicken_curry.jpg"
            },
            new Recipe
            {
                Title = "Egg Omelette",
                Category = "Breakfast",
                PrepTime = "10 minutes",
                Description = "Fluffy omelette packed with vegetables and cheese.",
                Ingredients = "Eggs, Milk, Onion, Bell peppers, Cheese, Salt, Pepper",
                Instructions = "1. Beat eggs with milk and seasonings.\n2. Pour into pan and add veggies.\n3. Cook both sides until golden.\n4. Add cheese and fold.",
                Image = "egg_omlette.jpg"
            },
            new Recipe
            {
                Title = "Chicken Egg Stir Fry",
                Category = "Quick Meal",
                PrepTime = "20 minutes",
                Description = "A quick, protein-packed stir fry with chicken and eggs.",
                Ingredients = "Chicken, Eggs, Soy sauce, Green onions, Garlic, Oil",
                Instructions = "1. Cook chicken strips until browned.\n2. Add beaten eggs and scramble.\n3. Stir in soy sauce and green onions.\n4. Serve warm.",
                Image = "chicken_egg_fry.jpg"
            }
        };
    public RecipeListPage()
	{
		InitializeComponent();
        RecipesCollection.ItemsSource = Recipes;
    }
  
    
    private void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        var selecteditem = e.CurrentSelection.FirstOrDefault() as Recipe;
        if (selecteditem == null) return;
        Navigation.PushAsync(new RecipeDetailsPage(selecteditem));
        ((CollectionView)sender).SelectedItem = null;
    }
}