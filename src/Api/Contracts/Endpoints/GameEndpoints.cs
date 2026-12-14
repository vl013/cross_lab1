using System.Security.Cryptography;
using Api.Contracts;
using Api.Validation;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Api.Endpoints;

public static class GameEndpoints
{
    public static void MapGames(this WebApplication app)
    {
        var group = app.MapGroup("/api/games").WithTags("Games");

        // 1. GET /api/games?page=1&pageSize=10&search=... -> { items, total, page, pageSize }
        group.MapGet("/", async (
            IGameStore store,
            CancellationToken ct,
            int page = 1,
            int pageSize = 10,
            string? search = null) =>
        {
            page = Math.Max(1, page);
            pageSize = Math.Clamp(pageSize, 1, 100);

            var all = await store.ListAsync(ct);

            IEnumerable<Game> filtered = all;
            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim();
                filtered = filtered.Where(g =>
                    g.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    g.Genre.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    g.Id.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (g.Developer?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            var matched = filtered.ToList();
            var pagedItems = matched
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(g => g.ToDto())
                .ToList();

            return TypedResults.Ok(new PagedResponse<GameDto>(pagedItems, matched.Count, page, pageSize));
        });

        // 2. GET /api/games/{id}
        group.MapGet("/{id}", async Task<Results<Ok<GameDto>, NotFound>> (
            string id, IGameStore store, CancellationToken ct) =>
        {
            var found = await store.GetByIdAsync(id, ct);
            return found is not null
                ? TypedResults.Ok(found.ToDto())
                : TypedResults.NotFound();
        });

        // 3. POST /api/games (валідація через FluentValidation + ValidationFilter)
        group.MapPost("/", async Task<Results<Created<GameDto>, ValidationProblem>> (
            SaveGameRequest request, IGameStore store, CancellationToken ct) =>
        {
            var id = "G-" + Convert.ToHexString(RandomNumberGenerator.GetBytes(3)).ToUpperInvariant();
            var created = Game.Create(id, request.Genre, request.Title, request.Year, request.Developer);

            await store.AddAsync(created, ct);
            return TypedResults.Created($"/api/games/{created.Id}", created.ToDto());
        })
        .AddEndpointFilter<ValidationFilter<SaveGameRequest>>();

        // 4. PUT /api/games/{id}
        group.MapPut("/{id}", async Task<Results<Ok<GameDto>, NotFound, ValidationProblem>> (
            string id, SaveGameRequest request, IGameStore store, CancellationToken ct) =>
        {
            if (await store.GetByIdAsync(id, ct) is null)
                return TypedResults.NotFound();

            var replacement = Game.Create(id, request.Genre, request.Title, request.Year, request.Developer);
            await store.UpdateAsync(replacement, ct);

            return TypedResults.Ok(replacement.ToDto());
        })
        .AddEndpointFilter<ValidationFilter<SaveGameRequest>>();

        // 5. POST /api/games/{id}/archive — зміна стану (повторний виклик кидає DomainException -> 409 Conflict)
        group.MapPost("/{id}/archive", async Task<Results<Ok<GameDto>, NotFound, Conflict>> (
            string id, IGameStore store, CancellationToken ct) =>
        {
            var found = await store.GetByIdAsync(id, ct);
            if (found is null)
                return TypedResults.NotFound();

            found.Archive();
            await store.UpdateAsync(found, ct);

            return TypedResults.Ok(found.ToDto());
        });

        // 6. DELETE /api/games/{id}
        group.MapDelete("/{id}", async Task<Results<NoContent, NotFound>> (
            string id, IGameStore store, CancellationToken ct) =>
        {
            return await store.RemoveAsync(id, ct)
                ? TypedResults.NoContent()
                : TypedResults.NotFound();
        });
    }
}