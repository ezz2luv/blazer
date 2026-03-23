using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Globalization;
using Microsoft.AspNetCore.Components.Forms;
using BlazorApp3.ApiRequest.Model;

namespace BlazorApp3.ApiRequest;

public class Request
{
    private readonly HttpClient _httpClient;

    public Request(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<UserData> GetAllUsersAsync()
    {
        var url = "users";

        try
        {
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (String.IsNullOrEmpty(responseContent))
            {
                return new UserData();
            }
            var usersData = JsonSerializer.Deserialize<UserData>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
            return usersData ?? new UserData();
        }
        catch (Exception ex)
        {
            return new UserData();
        }
    }
    public async Task register(string number, string password, string email, string name)
    {
        var user = new UserDataShort
        {
            email = email,
            name = name,
            number = number,
            password = password
        };
        

        var response = await _httpClient.PostAsJsonAsync("http://localhost:5172/api/register", user).ConfigureAwait(false);
        
        response.EnsureSuccessStatusCode();
    }

    public async Task<string> login(string email, string password)
    {
        var user = new UserDataShort
        {
            email = email,
            password = password
        };
        
        var json = JsonSerializer.Serialize(user);
        var userJson = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsJsonAsync("http://localhost:5172/api/login",  user).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        if (response.IsSuccessStatusCode)
        {
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            using JsonDocument document = JsonDocument.Parse(responseContent);
            JsonElement root = document.RootElement;

            if (root.TryGetProperty("token", out JsonElement result))
            {
                return result.GetString();
            }
        }
        return default;
    }

    public async Task<UserDataShort?> Profile(string token)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.GetAsync("/api/user").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

        var profile = JsonSerializer.Deserialize<UserProfileResponse>(responseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        });

        return profile?.user;
    }

    public async Task deleteUser(string token,  int id)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var response = await _httpClient.DeleteAsync($"/api/user/{id}").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    public async Task editUser(string token, UserDataShort user)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        
        var json = JsonSerializer.Serialize(user);
        var userJson = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PatchAsync($"/api/user/{user.id}", userJson).ConfigureAwait(false);
    }
    public async Task createUser(string token, UserDataShort user)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        
        var json = JsonSerializer.Serialize(user);
        var userJson = new StringContent(json, Encoding.UTF8, "application/json");
        
        var response = await _httpClient.PostAsync($"/api/register", userJson).ConfigureAwait(false);
    }

    public async Task<MovieData> getMovies()
    {
        try
        {
            var response = await _httpClient.GetAsync("movies").ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            
            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (String.IsNullOrEmpty(responseContent))
            {
                return new MovieData();
            }
            var movieData = JsonSerializer.Deserialize<MovieData>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
            return movieData ?? new MovieData();
        }
        catch (Exception ex)
        {
            return new MovieData();
        }
    }
    
    public async Task<GenreData> getGenres()
    {
        try
        {
            var response = await _httpClient.GetAsync("genres").ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var responseContent = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            if (string.IsNullOrEmpty(responseContent))
                return new GenreData();

            var genreData = JsonSerializer.Deserialize<GenreData>(responseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return genreData ?? new GenreData();
        }
        catch (Exception)
        {
            return new GenreData();
        }
    }

    public async Task createMovie(string token, MovieUpsertRequest movie, IBrowserFile? posterFile)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var content = await BuildMovieMultipartContent(movie, posterFile);
        var response = await _httpClient.PostAsync("/api/movies", content).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    public async Task editMovie(string token, MovieUpsertRequest movie, IBrowserFile? posterFile)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var content = await BuildMovieMultipartContent(movie, posterFile);
        var response = await _httpClient.PutAsync($"/api/movies/{movie.Id}", content).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    public async Task deleteMovie(string token, int id)
    {
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await _httpClient.DeleteAsync($"/api/movies/{id}").ConfigureAwait(false);
        response.EnsureSuccessStatusCode();
    }

    private static async Task<MultipartFormDataContent> BuildMovieMultipartContent(MovieUpsertRequest movie, IBrowserFile? posterFile)
    {
        var content = new MultipartFormDataContent();

        content.Add(new StringContent(movie.Title ?? string.Empty), "title");
        content.Add(new StringContent(movie.Description ?? string.Empty), "description");
        if (movie.GenreId is > 0)
            content.Add(new StringContent(movie.GenreId.Value.ToString(CultureInfo.InvariantCulture)), "genreId");
        content.Add(new StringContent(movie.Genre ?? string.Empty), "genre");
        content.Add(new StringContent(movie.ReleaseDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)), "releaseDate");
        content.Add(new StringContent(movie.Rating.ToString(CultureInfo.InvariantCulture)), "rating");
        content.Add(new StringContent(movie.PosterUrl ?? string.Empty), "posterUrl");

        if (posterFile is not null)
        {
            var stream = posterFile.OpenReadStream(10 * 1024 * 1024);
            var streamContent = new StreamContent(stream);
            if (!string.IsNullOrWhiteSpace(posterFile.ContentType))
                streamContent.Headers.ContentType = new MediaTypeHeaderValue(posterFile.ContentType);
            content.Add(streamContent, "poster", posterFile.Name);
        }

        return content;
    }
}
