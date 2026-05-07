namespace ehurtadoExamen;

public partial class MainPage : ContentPage
{
    string[,] usuarios =
    {
        { "estudiante", "moviles" },
        { "uisrael", "2025" }
    };

    public MainPage()
    {
        InitializeComponent();
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {
        string user = txtUsuario.Text;
        string pass = txtPassword.Text;

        bool acceso = false;

        for (int i = 0; i < 2; i++)
        {
            if (usuarios[i, 0] == user &&
                usuarios[i, 1] == pass)
            {
                acceso = true;
                break;
            }
        }

        if (acceso)
        {
            await Navigation.PushAsync(new RegistroPage(user));
        }
        else
        {
            await DisplayAlert("Error",
                "Datos incorrectos",
                "OK");
        }
    }
}