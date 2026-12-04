using System.Net;
using System.Text.Json;

namespace PetstoreTests.XUnit;

public class StoreTests
{
    [Fact]
    public async Task GetInventory_Ok()
    {
        var otvet = await Api.Client.GetAsync("store/inventory");
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal(JsonValueKind.Object, telo.ValueKind);
    }

    [Fact]
    public async Task GetInventory_WrongMethod_405()
    {
        var otvet = await Api.Client.PostAsync("store/inventory", null);
        Assert.Equal(HttpStatusCode.MethodNotAllowed, otvet.StatusCode);
    }

    [Fact]
    public async Task PlaceOrder_Ok()
    {
        var id = Api.NovyiId();
        var otvet = await Api.Client.PostAsync("store/order", Api.Json(Api.Zakaz(id)));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal(id, telo.GetProperty("id").GetInt64());
    }

    [Fact]
    public async Task PlaceOrder_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("store/order", Api.PlohoyJson());
        Assert.Equal(HttpStatusCode.BadRequest, otvet.StatusCode);
    }

    [Fact]
    public async Task GetOrder_Ok()
    {
        var id = await Api.SozdatZakaz();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"store/order/{id}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
        var telo = await Api.Telo(otvet);
        Assert.Equal(id, telo.GetProperty("id").GetInt64());
    }

    [Fact]
    public async Task GetOrder_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"store/order/{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }

    [Fact]
    public async Task DeleteOrder_Ok()
    {
        var id = await Api.SozdatZakaz();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"store/order/{id}"));
        Assert.Equal(HttpStatusCode.OK, otvet.StatusCode);
    }

    [Fact]
    public async Task DeleteOrder_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"store/order/{Api.NovyiId()}");
        Assert.Equal(HttpStatusCode.NotFound, otvet.StatusCode);
    }
}
