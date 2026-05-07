namespace ehurtadoExamen;

public partial class ResumenPage : ContentPage
{
    public ResumenPage(
        string usuario,
        string nombre,
        string apellido,
        string edad,
        string fecha,
        string ciudad,
        string pais,
        string monto,
        string pagoMensual)
    {
        InitializeComponent();

        lblUsuario.Text =
            "Usuario conectado: " + usuario;

        lblNombre.Text =
            "Nombre: " + nombre;

        lblApellido.Text =
            "Apellido: " + apellido;

        lblEdad.Text =
            "Edad: " + edad;

        lblFecha.Text =
            "Fecha: " + fecha;

        lblCiudad.Text =
            "Ciudad: " + ciudad;

        lblPais.Text =
            "País: " + pais;

        lblMonto.Text =
            "Monto inicial: " + monto;

        lblPagoMensual.Text =
            "Pago mensual: " + pagoMensual;

        double total =
            Convert.ToDouble(pagoMensual) * 4 +
            Convert.ToDouble(monto);

        lblTotal.Text =
            "Pago total: " + total.ToString("F2");
    }
}