using Pardut_Daniela_Lab11.Data;

namespace Pardut_Daniela_Lab11
{
    public partial class App : Application
    {
        public static ShoppingListDatabase Database { get; private set; } = null!;

        public App()
        {
            InitializeComponent();
            Database = new ShoppingListDatabase(new RestService());
            MainPage = new NavigationPage(new ListEntryPage());
        }
    }
}