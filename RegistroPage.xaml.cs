namespace ehurtadoExamen;

public partial class RegistroPage : ContentPage
{
    string usuario;

    public RegistroPage(string user)
    {
        InitializeComponent();

        usuario = user;

        lblUsuario.Text = "Usuario conectado: " + user;

        pickerPais.Items.Add("Ecuador");
        pickerPais.Items.Add("Colombia");

        pickerCiudad.Items.Add("Quito");
        pickerCiudad.Items.Add("Guayaquil");
    }

    private void CalcularPago_Clicked(object sender, EventArgs e)
    {
        double costo = 1500;

        double montoInicial =
            Convert.ToDouble(txtMonto.Text);

        double restante =
            costo - montoInicial;

        double cuota =
            restante / 4;

        double cuotaConInteres =
            cuota + (costo * 0.04);

        txtPagoMensual.Text =
            cuotaConInteres.ToString("F2");
    }

    private async void VerResumen_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ResumenPage(
            usuario,
            txtNombre.Text,
            txtApellido.Text,
            txtEdad.Text,
            fecha.Date.ToShortDateString(),
            pickerCiudad.SelectedItem.ToString(),
            pickerPais.SelectedItem.ToString(),
            txtMonto.Text,
            txtPagoMensual.Text
        ));
    }
}