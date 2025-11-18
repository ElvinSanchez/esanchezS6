using System.Net;

namespace esanchezS6.Views;

public partial class vistaAgregar : ContentPage
{
	public vistaAgregar()
	{
		InitializeComponent();
	}

    private void btnGuardad_Clicked(object sender, EventArgs e)
    {
		try
		{
			WebClient cliente = new WebClient();
			var parametros = new System.Collections.Specialized.NameValueCollection();
			parametros.Add("nombre", txtxNombre.Text);
			parametros.Add("apellido", txtxApellido.Text);
			parametros.Add("edad", txtxEdad.Text);
			cliente.UploadValues("http://192.168.10.102/moviles/wsestudiante.php","POST", parametros);
			DisplayAlert("ALERTA","Dato Ingresado","Ok");
			Navigation.PushAsync(new Views.VistaEstudiante());
		}
		catch (Exception ex)
		{
			Console.WriteLine("Dato Ingresado" + ex);
		}

    }
}