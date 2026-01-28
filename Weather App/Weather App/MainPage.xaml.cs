using System.Net.Http;
using System.Text.Json;

namespace Weather_App;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    async void OnGetWeather(object sender, EventArgs e)
    {
        string cidade = CityEntry.Text?.ToLower();

        if (string.IsNullOrWhiteSpace(cidade))
        {
            await DisplayAlert("Erro", "Digite uma cidade", "OK");
            return;
        }

        string url = $"https://brasilapi.com.br/api/cptec/v1/previsao/{cidade}/4";

        HttpClient client = new();
        string response = await client.GetStringAsync(url);

        JsonDocument json = JsonDocument.Parse(response);

        var previsoes = new List<PrevisaoDia>();

        foreach (var dia in json.RootElement.GetProperty("clima").EnumerateArray())
        {
            previsoes.Add(new PrevisaoDia
            {
                Data = dia.GetProperty("data").GetString(),
                Condicao = dia.GetProperty("condicao_desc").GetString(),
                Maxima = dia.GetProperty("max").GetInt32(),
                Minima = dia.GetProperty("min").GetInt32(),
                Icone = GetIcone(dia.GetProperty("condicao").GetString())
            });
        }

        WeatherList.ItemsSource = previsoes;
    }

    string GetIcone(string condicao)
    {
        return condicao switch
        {
            "ec" => "sol.png",
            "ci" => "nublado.png",
            "c" => "chuva.png",
            "in" => "instavel.png",
            _ => "tempo.png"
        };
    }
}
