using System.Net;

namespace PetstoreTests.NUnit;

public class UserTests
{
    [Test]
    public async Task CreateUser_Ok()
    {
        var otvet = await Api.Client.PostAsync("user", Api.Json(Api.Polzovatel($"alina{Api.NovyiId()}")));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task CreateUser_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user", Api.PlohoyJson());
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task CreateWithList_Ok()
    {
        var spisok = new[] { Api.Polzovatel($"alina{Api.NovyiId()}"), Api.Polzovatel($"alina{Api.NovyiId()}") };
        var otvet = await Api.Client.PostAsync("user/createWithList", Api.Json(spisok));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task CreateWithList_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user/createWithList", Api.PlohoyJson());
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task CreateWithArray_Ok()
    {
        var massiv = new[] { Api.Polzovatel($"alina{Api.NovyiId()}"), Api.Polzovatel($"alina{Api.NovyiId()}") };
        var otvet = await Api.Client.PostAsync("user/createWithArray", Api.Json(massiv));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task CreateWithArray_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user/createWithArray", Api.PlohoyJson());
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task GetUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"user/{login}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("username").GetString(), Is.EqualTo(login));
    }

    [Test]
    public async Task GetUser_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"user/net{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task UpdateUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.Client.PutAsync($"user/{login}", Api.Json(Api.Polzovatel(login, "Alya")));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task UpdateUser_NotFound_404()
    {
        var login = $"net{Api.NovyiId()}";
        var otvet = await Api.Client.PutAsync($"user/{login}", Api.Json(Api.Polzovatel(login)));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task DeleteUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"user/{login}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task DeleteUser_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"user/net{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task Login_Ok()
    {
        var otvet = await Api.Client.GetAsync("user/login?username=alina&password=12345");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("message").GetString(), Does.Contain("logged in user session"));
    }

    [Test]
    public async Task Login_NoPassword_400()
    {
        var otvet = await Api.Client.GetAsync("user/login?username=alina");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task Logout_Ok()
    {
        var otvet = await Api.Client.GetAsync("user/logout");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task Logout_WrongMethod_405()
    {
        var otvet = await Api.Client.PostAsync("user/logout", null);
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
    }
}
