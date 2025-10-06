

namespace suryapsa_module_6_assignment;

public partial class RecipeDetailsPage : ContentPage
{
    public RecipeDetailsPage(Recipe Item)
    {
        InitializeComponent();
        RecipeImage.Source = Item.Image;
        LiRecipeName.Text = Item.Title;
        LiRecipeDescription.Text = Item.Description;
        LiRecipeCategory.Text = Item.Category;
        LiRecipePrepTime.Text = Item.PrepTime;
        LiRecipeIngredients.Text = Item.Ingredients;
        LiRecipeInstruction.Text = Item.Instructions;
    }

    private void BacktohomeClicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();

    }
}