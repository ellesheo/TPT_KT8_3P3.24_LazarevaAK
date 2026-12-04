using System.Net;

namespace PetstoreTests.XUnit;

public class UserTests
{
    [Fact]
    public async Task CreateUser_Ok()
    {
        var otvet = await Api.Client.PostAsync("user", Api.Json(Api.Polzovatel($"alina{Api.NovyiId()}")));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task CreateUser_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user", Api.PlohoyJson());
        Assert.Equal(HttpStatusCode.BadRequest, otvet.StatusCode);
    }

    [Fact]
    public async Task CreateWithList_Ok()
    {
        var spisok = new[] { Api.Polzovatel($"alina{Api.NovyiId()}"), Api.Polzovatel($"alina{Api.NovyiId()}") };
        var otvet = await Api.Client.PostAsync("user/createWithList", Api.Json(spisok));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task CreateWithList_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user/createWithList", Api.PlohoyJson());
        Assert.Equal(HttpStatusCode.BadRequest, otvet.StatusCode);
    }

    [Fact]
    public async Task CreateWithArray_Ok()
    {
        var massiv = new[] { Api.Polzovatel($"alina{Api.NovyiId()}"), Api.Polzovatel($"alina{Api.NovyiId()}") };
        var otvet = await Api.Client.PostAsync("user/createWithArray", Api.Json(massiv));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task CreateWithArray_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("user/createWithArray", Api.PlohoyJson());
        Assert.Equal(HttpStatusCode.BadRequest, otvet.StatusCode);
    }

    [Fact]
    public async Task GetUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"user/{login}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal(login, telo.GetProperty("username").GetString());
    }

    [Fact]
    public async Task GetUser_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"user/net{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.Client.PutAsync($"user/{login}", Api.Json(Api.Polzovatel(login, "Alya")));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task UpdateUser_NotFound_404()
    {
        var login = $"net{Api.NovyiId()}";
        var otvet = await Api.Client.PutAsync($"user/{login}", Api.Json(Api.Polzovatel(login)));
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task DeleteUser_Ok()
    {
        var login = await Api.SozdatPolzovatelya();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"user/{login}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task DeleteUser_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"user/net{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task Login_Ok()
    {
        var otvet = await Api.Client.GetAsync("user/login?username=alina&password=12345");
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Contains("logged in user session", telo.GetProperty("message").GetString());
    }

    [Fact]
    public async Task Login_NoPassword_400()
    {
        var otvet = await Api.Client.GetAsync("user/login?username=alina");
        Assert.Equal(HttpStatusCode.BadRequest, otvet.StatusCode);
    }

    [Fact]
    public async Task Logout_Ok()
    {
        var otvet = await Api.Client.GetAsync("user/logout");
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task Logout_WrongMethod_405()
    {
        var otvet = await Api.Client.PostAsync("user/logout", null);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, otvet.StatusCode);
    }
}
