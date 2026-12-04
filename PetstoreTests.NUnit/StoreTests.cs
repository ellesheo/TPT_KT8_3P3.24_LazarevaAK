using System.Net;
using System.Text.Json;

namespace PetstoreTests.NUnit;

public class StoreTests
{
    [Test]
    public async Task GetInventory_Ok()
    {
        var otvet = await Api.Client.GetAsync("store/inventory");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.ValueKind, Is.EqualTo(JsonValueKind.Object));
    }

    [Test]
    public async Task GetInventory_WrongMethod_405()
    {
        var otvet = await Api.Client.PostAsync("store/inventory", null);
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.MethodNotAllowed));
    }

    [Test]
    public async Task PlaceOrder_Ok()
    {
        var id = Api.NovyiId();
        var otvet = await Api.Client.PostAsync("store/order", Api.Json(Api.Zakaz(id)));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("id").GetInt64(), Is.EqualTo(id));
    }

    [Test]
    public async Task PlaceOrder_InvalidJson_400()
    {
        var otvet = await Api.Client.PostAsync("store/order", Api.PlohoyJson());
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }

    [Test]
    public async Task GetOrder_Ok()
    {
        var id = await Api.SozdatZakaz();
        var otvet = await Api.SPovtorom(() => Api.Client.GetAsync($"store/order/{id}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        var telo = await Api.Telo(otvet);
        Assert.That(telo.GetProperty("id").GetInt64(), Is.EqualTo(id));
    }

    [Test]
    public async Task GetOrder_NotFound_404()
    {
        var otvet = await Api.Client.GetAsync($"store/order/{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }

    [Test]
    public async Task DeleteOrder_Ok()
    {
        var id = await Api.SozdatZakaz();
        var otvet = await Api.SPovtorom(() => Api.Client.DeleteAsync($"store/order/{id}"));
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.OK));
    }

    [Test]
    public async Task DeleteOrder_NotFound_404()
    {
        var otvet = await Api.Client.DeleteAsync($"store/order/{Api.NovyiId()}");
        Assert.That(otvet.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
    }
}
