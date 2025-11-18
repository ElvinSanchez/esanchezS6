using esanchezS6.Models;

namespace esanchezS6.Views;

public partial class vistaActua_Elim : ContentPage
{
	public vistaActua_Elim(Estudiante datos)
	{
		InitializeComponent();
        txtCodigo.Text = datos.codigo.ToString();
        txtNombre.Text = datos.nombre;
        txtApellido.Text = datos.apellido;
        txtEdad.Text = datos.edad.ToString();
	}

    private async void btnActualizar_Clicked(object sender, EventArgs e)
    {
        try 
        {
            string url = $"http://192.168.10.102/moviles/wsestudiante.php? codigo={txtCodigo.Text}&nombre={txtNombre.Text}&apellido={txtApellido.Text}&edad={txtEdad.Text}";
            HttpClient cliente = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Put,
                RequestUri = new Uri(url)
            };
            await cliente.SendAsync(request);
            await DisplayAlert("Éxito", "Datos Actualizados Correctamente", "OK");
            await Navigation.PushAsync(new Views.VistaEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    private async void btnEliminar_Clicked(object sender, EventArgs e)
    {
        bool respuesta = await DisplayAlert("Confirmar", "Desea eliminar al estudiante estudiante: " + "\n"+ txtNombre.Text + " " + txtApellido.Text, "Si", "No");
        if (!respuesta)
            return;

        try
        {
            string url = $"http://192.168.10.102/moviles/wsestudiante.php? codigo={txtCodigo.Text}";
            HttpClient cliente = new HttpClient();
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(url)
            };
            await cliente.SendAsync(request);
            await DisplayAlert("Éxito","Estudiante eliminado", "OK");
            await Navigation.PushAsync(new Views.VistaEstudiante());
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
}