using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PetstoreTests.NUnit;

public static class Api
{
    public static readonly HttpClient Client = new() { BaseAddress = new Uri("https://petstore.swagger.io/v2/") };

    public static long NovyiId() => Random.Shared.NextInt64(100000000, 999999999);

    public static StringContent Json(object dannye) =>
        new(JsonSerializer.Serialize(dannye), Encoding.UTF8, "application/json");

    public static StringContent PlohoyJson() =>
        new("not json", Encoding.UTF8, "application/json");

    public static async Task<JsonElement> Telo(HttpResponseMessage otvet) =>
        await otvet.Content.ReadFromJsonAsync<JsonElement>();

    public static async Task<HttpResponseMessage> SPovtorom(Func<Task<HttpResponseMessage>> zapros)
    {
        var otvet = await zapros();
        for (var popytka = 0; popytka < 5 && otvet.StatusCode == HttpStatusCode.NotFound; popytka++)
        {
            await Task.Delay(500);
            otvet = await zapros();
        }
        return otvet;
    }

    public static object Pitomec(long id, string imya = "Муртузик") =>
        new { id, name = imya, photoUrls = Array.Empty<string>(), status = "available" };

    public static object Zakaz(long id) =>
        new { id, petId = 1, quantity = 1, status = "placed", complete = false };

    public static object Polzovatel(string login, string imya = "Alina") =>
        new { id = NovyiId(), username = login, firstName = imya, lastName = "Lazareva", email = "alina@test.com", password = "12345", phone = "89990000000", userStatus = 0 };

    public static async Task<long> SozdatPitomca()
    {
        var id = NovyiId();
        await Client.PostAsync("pet", Json(Pitomec(id)));
        return id;
    }

    public static async Task<long> SozdatZakaz()
    {
        var id = NovyiId();
        await Client.PostAsync("store/order", Json(Zakaz(id)));
        return id;
    }

    public static async Task<string> SozdatPolzovatelya()
    {
        var login = $"alina{NovyiId()}";
        await Client.PostAsync("user", Json(Polzovatel(login)));
        return login;
    }
}
