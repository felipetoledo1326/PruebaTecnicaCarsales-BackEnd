using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Hybrid;

namespace RickAndMorty.Bff.Api.Application.Services;

// DTOs para Frontend
public record EpisodeResponse(Info Info, IEnumerable<EpisodeDto> Results);
public record Info(int Count, int Pages, string? Next, string? Prev);

public record EpisodeDto(int Id, string Name, string AirDate, string EpisodeCode, int Season, int EpisodeNumber, int CharacterCount);

public record EpisodeDetailsDto(int Id, string Name, string AirDate, string EpisodeCode, IEnumerable<CharacterDto> Characters);
public record CharacterDto(int Id, string Name, string Image, int? LocationId, string LocationName);
public record LocationDto(int Id, string Name, string Type, string Dimension);

// Modelos internos
internal record RawEpisodeResponse(Info Info, IEnumerable<RawEpisode> Results);
internal record RawEpisode(
    int Id, string Name, [property: JsonPropertyName("air_date")] string AirDate, 
    [property: JsonPropertyName("episode")] string EpisodeCode, [property: JsonPropertyName("characters")] string[] Characters);

internal record RawCharacter(
    int Id, string Name, string Image, RawLocationRef Location);
internal record RawLocationRef(string Name, string Url);

internal record RawLocation(int Id, string Name, string Type, string Dimension);

public interface IRickAndMortyService
{
    Task<EpisodeResponse?> GetEpisodesAsync(int page, string? name, CancellationToken cancellationToken);
    Task<EpisodeDetailsDto?> GetEpisodeDetailsAsync(int id, CancellationToken cancellationToken);
    Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken);
}

public sealed class RickAndMortyService(HttpClient httpClient, HybridCache cache) : IRickAndMortyService
{
    private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<EpisodeResponse?> GetEpisodesAsync(int page, string? name, CancellationToken cancellationToken)
    {
        var cacheKey = $"episodes_p{page}_{name ?? "all"}";
        
        return await cache.GetOrCreateAsync(cacheKey, async ct => 
        {
            var url = $"api/episode?page={page}";
            if (!string.IsNullOrWhiteSpace(name)) url += $"&name={Uri.EscapeDataString(name)}";

            var response = await httpClient.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound) 
                    return new EpisodeResponse(new Info(0, 0, null, null), Array.Empty<EpisodeDto>());
                response.EnsureSuccessStatusCode();
            }

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            var rawData = await JsonSerializer.DeserializeAsync<RawEpisodeResponse>(stream, _jsonOptions, ct);

            if (rawData == null) return null;

            var mappedResults = rawData.Results.Select(r => 
            {
                int season = 0, episodeNum = 0;
                if (r.EpisodeCode.Length >= 6 && r.EpisodeCode.StartsWith("S", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(r.EpisodeCode.Substring(1, 2), out season);
                    int.TryParse(r.EpisodeCode.Substring(4, 2), out episodeNum);
                }
                return new EpisodeDto(r.Id, r.Name, r.AirDate, r.EpisodeCode, season, episodeNum, r.Characters?.Length ?? 0);
            }).ToList();

            return new EpisodeResponse(rawData.Info, mappedResults);
        }, cancellationToken: cancellationToken);
    }

    public async Task<EpisodeDetailsDto?> GetEpisodeDetailsAsync(int id, CancellationToken cancellationToken)
    {
        var cacheKey = $"episode_details_{id}";

        return await cache.GetOrCreateAsync(cacheKey, async ct => 
        {
            // 1. Obtener Episodio
            var epResponse = await httpClient.GetAsync($"api/episode/{id}", ct);
            if (!epResponse.IsSuccessStatusCode) return null;
            await using var epStream = await epResponse.Content.ReadAsStreamAsync(ct);
            var rawEp = await JsonSerializer.DeserializeAsync<RawEpisode>(epStream, _jsonOptions, ct);
            if (rawEp == null || rawEp.Characters == null || rawEp.Characters.Length == 0) return null;

            // 2. Extraer IDs de los personajes y pedir todos en batch (Data Aggregation)
            var characterIds = rawEp.Characters
                .Select(url => url.Split('/').LastOrDefault())
                .Where(idStr => !string.IsNullOrEmpty(idStr))
                .ToList();

            var charsUrl = $"api/character/{string.Join(",", characterIds)}";
            var charsResponse = await httpClient.GetAsync(charsUrl, ct);
            charsResponse.EnsureSuccessStatusCode();
            await using var charsStream = await charsResponse.Content.ReadAsStreamAsync(ct);

            var rawChars = new List<RawCharacter>();
            if (characterIds.Count == 1)
            {
                var singleChar = await JsonSerializer.DeserializeAsync<RawCharacter>(charsStream, _jsonOptions, ct);
                if (singleChar != null) rawChars.Add(singleChar);
            }
            else
            {
                var charArray = await JsonSerializer.DeserializeAsync<RawCharacter[]>(charsStream, _jsonOptions, ct);
                if (charArray != null) rawChars.AddRange(charArray);
            }

            // 3. Mapeo Unificado
            var characters = rawChars.Select(c => 
            {
                int? locId = null;
                if (!string.IsNullOrEmpty(c.Location?.Url))
                {
                    var locIdStr = c.Location.Url.Split('/').LastOrDefault();
                    if (int.TryParse(locIdStr, out var parsed)) locId = parsed;
                }
                return new CharacterDto(c.Id, c.Name, c.Image, locId, c.Location?.Name ?? "Unknown");
            }).ToList();

            return new EpisodeDetailsDto(rawEp.Id, rawEp.Name, rawEp.AirDate, rawEp.EpisodeCode, characters);
        }, cancellationToken: cancellationToken);
    }

    public async Task<LocationDto?> GetLocationAsync(int id, CancellationToken cancellationToken)
    {
        var cacheKey = $"location_{id}";

        return await cache.GetOrCreateAsync(cacheKey, async ct => 
        {
            var response = await httpClient.GetAsync($"api/location/{id}", ct);
            if (!response.IsSuccessStatusCode) return null;
            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            var rawLoc = await JsonSerializer.DeserializeAsync<RawLocation>(stream, _jsonOptions, ct);
            if (rawLoc == null) return null;
            return new LocationDto(rawLoc.Id, rawLoc.Name, rawLoc.Type, rawLoc.Dimension);
        }, cancellationToken: cancellationToken);
    }
}
