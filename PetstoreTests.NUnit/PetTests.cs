using System.Net;

namespace PetstoreTests.NUnit;

public class PetTests
{
    [Test]
    public async Task AddPet_Ok()
    {
        var id = Api.NovyiId();
        var otvet = await Api.Client.PostAsync("pet", Api.Json(Api.Pitomec(id)));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("id").GetInt64(), Is.EqualTo(id));
        Assert.That(telo.GetProperty("name").GetString(), Is.EqualTo("Муртузик"));
    }

    [Test]
    public async Task AddPet_InvalidJson_405()
    {
        var otvet = await Api.Client.PostAsync("pet", Api.PlohoyJson());
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
    }

    [Test]
    public async Task UpdatePet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.Client.PutAsync("pet", Api.Json(Api.Pitomec(id, "Кутузик")));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("name").GetString(), Is.EqualTo("Кутузик"));
    }

    [Test]
    public async Task UpdatePet_NotFound_404()
    {
        var otvet = await Api.Client.PutAsync("pet", Api.Json(Api.Pitomec(Api.NovyiId())));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [TestCase("sold", HttpStatusCode.OK)]
    [TestCase("abc", HttpStatusCode.BadRequest)]
    public async Task FindByStatus(string status, HttpStatusCode kod)
    {
        var otvet = await Api.Client.GetAsync($"pet/findByStatus?status={status}");
        Assert.That(otvet.StatusCode, Is.EqualTo(kod));
    }

    [Test]
    public async Task GetPet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"pet/{id}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("name").GetString(), Is.EqualTo("Муртузик"));
    }

    [Test]
    public async Task GetPet_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"pet/{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UpdatePetForm_Ok()
    {
        var id = await Api.SozdatPitomca();
        var forma = new Dictionary<string, string> { ["name"] = "Кутузик", ["status"] = "sold" };
        var otvet = await Api.SPovtorom(() => Api.Client.PostAsync($"pet/{id}", new FormUrlEncodedContent(forma)));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task UpdatePetForm_InvalidId_405()
    {
        var forma = new Dictionary<string, string> { ["name"] = "Кутузик" };
        var otvet = await Api.Client.PostAsync("pet/abc", new FormUrlEncodedContent(forma));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
    }

    [Test]
    public async Task DeletePet_Ok()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"pet/{id}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task DeletePet_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"pet/{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UploadImage_Ok()
    {
        var id = await Api.SozdatPitomca();
        var fail = new MultipartFormDataContent { { new ByteArrayContent([1, 2, 3]), "file", "cat.png" } };
        var otvet = await Api.Client.PostAsync($"pet/{id}/uploadImage", fail);
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task UploadImage_NoFile_415()
    {
        var id = await Api.SozdatPitomca();
        var otvet = await Api.Client.PostAsync($"pet/{id}/uploadImage", null);
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.UnsupportedMediaType));
    }
}
