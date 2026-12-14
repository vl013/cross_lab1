using System.Net;
using System.Net.Http.Json;
using Api.Contracts;
using Core.Dto;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Api.Tests;

public sealed class GamesApiTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Post_CreatesGame_And_GetByLocation_ReturnsOk()
    {
        var request = new SaveGameRequest("RPG", "Morrowind", 2002, "Bethesda");

        var postResponse = await _client.PostAsJsonAsync("/api/games", request);

        Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);
        Assert.NotNull(postResponse.Headers.Location);

        var getResponse = await _client.GetAsync(postResponse.Headers.Location);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var dto = await getResponse.Content.ReadFromJsonAsync<GameDto>();
        Assert.NotNull(dto);
        Assert.Equal("Morrowind", dto.Title);
    }

    [Fact]
    public async Task Post_InvalidGame_ReturnsBadRequest400()
    {
        var invalid = new SaveGameRequest("", "", 1800, null);

        var response = await _client.PostAsJsonAsync("/api/games", invalid);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Archive_Twice_ReturnsConflict409()
    {
        var first = await _client.PostAsync("/api/games/G-1002/archive", null);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);

        var second = await _client.PostAsync("/api/games/G-1002/archive", null);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }
}