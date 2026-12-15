
using System.Net.Http;
using System.Net.Http.Json;
using SuperheroExplorer.Models;

namespace SuperheroExplorer.Services
{
    public class SuperheroApiService
    {
        private readonly HttpClient _http;

        private const string ApiUrl =
            "https://akabab.github.io/superhero-api/api/all.json";

        public SuperheroApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Superhero>> GetAllSuperheroesAsync()
        {
            var superheroes = await _http.GetFromJsonAsync<List<Superhero>>(ApiUrl);

            return superheroes ?? new List<Superhero>();
        }
    }
}
