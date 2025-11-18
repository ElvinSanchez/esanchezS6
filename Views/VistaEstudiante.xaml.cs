using esanchezS6.Models;
using Newtonsoft.Json;
using System.Collections.ObjectModel;


namespace esanchezS6.Views;

public partial class VistaEstudiante : ContentPage
{
	private const string URL = "http://10.2.14.251/moviles/wsestudiante.php";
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
}