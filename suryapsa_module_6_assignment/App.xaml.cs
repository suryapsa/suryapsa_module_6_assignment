namespace suryapsa_module_6_assignment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            MainPage= new NavigationPage(new RecipeListPage());
        }

        
    }
}