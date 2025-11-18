using esanchezS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;


namespace esanchezS6.Views;

public partial class VistaEstudiante : ContentPage
{
	private const string URL = "http://192.168.10.102/moviles/wsestudiante.php";
	private readonly HttpClient cliente = new HttpClient();
	private ObservableCollection <Estudiante> _Estudiantes;

	public async void mostrar()
	{
		var content = await cliente.GetStringAsync(URL); //get
		List <Estudiante> lista = JsonConvert.DeserializeObject <List<Estudiante>>(content);
		_Estudiantes = new ObservableCollection<Estudiante>(lista);
		lvEstudiante.ItemsSource = lista;
	}

    public VistaEstudiante()
	{
		InitializeComponent();
		mostrar();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
		Navigation.PushAsync(new Views.vistaAgregar());
    }

    private void lvEstudiante_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
		var ObjEstudiante = (Estudiante)e.SelectedItem;
		Navigation.PushAsync(new Views.vistaActua_Elim(ObjEstudiante));
    }
}