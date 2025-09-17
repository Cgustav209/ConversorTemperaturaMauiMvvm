namespace ConversorTemperaturaMauiMvvm
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();

            BindingContext = new ViewsModel.MainViewModel();
        }
       
    }
}
