using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Hotel.Api;

namespace Hotel.Tests;

public class ApiSmokeTests
{
    [Fact]
    public async Task Get_Products_ReturnsOk()
    {
        await using var app = new WebApplicationFactory<Program>();
        var client = app.CreateClient();

        var resp = await client.GetAsync("/api/products");
        resp.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Create_Product_WithoutToken_Returns401()
    {
        await using var app = new WebApplicationFactory<Program>();
        var client = app.CreateClient();

        var resp = await client.PostAsJsonAsync("/api/products", new { name="X", price=10 });
        resp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
