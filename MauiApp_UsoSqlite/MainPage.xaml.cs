namespace MauiApp_UsoSqlite
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void btnClientes_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ClientesPage());
        }

        private async void btnVehiculos_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new VehiculosPage());
        }
    }
}
