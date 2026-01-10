using System.Text.Json;
using StackExchange.Redis;

namespace PointCommerce.Infrastructure.Caching;

/// <summary>
/// Redis-based implementation of ICacheService.
/// </summary>
public class RedisCacheService : ICacheService
{
    private readonly IConnectionMultiplexer _redis;
    private readonly IDatabase _database;
    private readonly JsonSerializerOptions _jsonOptions;

    public RedisCacheService(IConnectionMultiplexer redis)
    {
        _redis = redis;
        _database = redis.GetDatabase();
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default) where T : class
    {
        var value = await _database.StringGetAsync(key);
        
        if (!value.HasValue)
            return null;

        var jsonString = value.ToString();
        return JsonSerializer.Deserialize<T>(jsonString, _jsonOptions);
    }

    public async Task SetAsync<T>(
        string key, 
        T value, 
        TimeSpan? expiration = null, 
        CancellationToken cancellationToken = default) where T : class
    {
        var json = JsonSerializer.Serialize(value, _jsonOptions);
        
        if (expiration.HasValue)
        {
            await _database.StringSetAsync(key, json, expiration.Value);
        }
        else
        {
            await _database.StringSetAsync(key, json);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        await _database.KeyDeleteAsync(key);
    }

    public async Task RemoveByPatternAsync(string pattern, CancellationToken cancellationToken = default)
    {
        var server = _redis.GetServer(_redis.GetEndPoints().First());
        var keys = server.Keys(pattern: pattern);

        await foreach (var key in keys.ToAsyncEnumerable().WithCancellation(cancellationToken))
        {
            await _database.KeyDeleteAsync(key);
        }
    }

    public async Task<bool> ExistsAsync(string key, CancellationToken cancellationToken = default)
    {
        return await _database.KeyExistsAsync(key);
    }

    public async Task<long> IncrementAsync(
        string key, 
        long value = 1, 
        CancellationToken cancellationToken = default)
    {
        return await _database.StringIncrementAsync(key, value);
    }

    public async Task<long> DecrementAsync(
        string key, 
        long value = 1, 
        CancellationToken cancellationToken = default)
    {
        return await _database.StringDecrementAsync(key, value);
    }
}

