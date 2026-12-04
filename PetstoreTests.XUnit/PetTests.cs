using System.Net;

namespace PetstoreTests.XUnit;

public class PetTests
{
    [Fact]
    public async Task AddPet_Ok()
    {
        var id = Api.NovyiId();
        var otvet = await Api.Client.PostAsync("pet", Api.Json(Api.Pitomec(id)));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal(id, telo.GetProperty("id").GetInt64());
        Assert.Equal("Муртузик", telo.GetProperty("name").GetString());
    }

    [Fact]
    public async Task AddPet_InvalidJson_405()
    {
        var otvet = await Api.Client.PostAsync("pet", Api.PlohoyJson());
        Assert.Equal(HttpStatusCode.MethodNotAllowed, otvet.StatusCode);
    }

    [Fact]
    public async Task UpdatePet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.Client.PutAsync("pet", Api.Json(Api.Pitomec(id, "Кутузик")));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal("Кутузик", telo.GetProperty("name").GetString());
    }

    [Fact]
    public async Task UpdatePet_NotFound_404()
    {
        var otvet = await Api.Client.PutAsync("pet", Api.Json(Api.Pitomec(Api.NovyiId())));
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Theory]
    [InlineData("sold", HttpStatusCode.OK)]
    [InlineData("abc", HttpStatusCode.BadRequest)]
    public async Task FindByStatus(string status, HttpStatusCode kod)
    {
        var otvet = await Api.Client.GetAsync($"pet/findByStatus?status={status}");
        Assert.Equal(kod, otvet.StatusCode);
    }

    [Fact]
    public async Task GetPet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"pet/{id}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal("Муртузик", telo.GetProperty("name").GetString());
    }

    [Fact]
    public async Task GetPet_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"pet/{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task UpdatePetForm_Ok()
    {
        var id = await Api.SozdatPitomca();
        var forma = new Dictionary<string, string> { ["name"] = "Кутузик", ["status"] = "sold" };
        var otvet = await Api.SPovtorom(() => Api.Client.PostAsync($"pet/{id}", new FormUrlEncodedContent(forma)));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task UpdatePetForm_InvalidId_405()
    {
        var forma = new Dictionary<string, string> { ["name"] = "Кутузик" };
        var otvet = await Api.Client.PostAsync("pet/abc", new FormUrlEncodedContent(forma));
        Assert.Equal(HttpStatusCode.MethodNotAllowed, otvet.StatusCode);
    }

    [Fact]
    public async Task DeletePet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"pet/{id}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task DeletePet_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"pet/{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task UploadImage_Ok()
    {
        var id = await Api.SozdatPitomca();
        var fail = new MultipartFormDataContent { { new ByteArrayContent([1, 2, 3]), "file", "cat.png" } };
        var otvet = await Api.Client.PostAsync($"pet/{id}/uploadImage", fail);
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task UploadImage_NoFile_415()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.Client.PostAsync($"pet/{id}/uploadImage", null);
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, otvet.StatusCode);
    }
}
