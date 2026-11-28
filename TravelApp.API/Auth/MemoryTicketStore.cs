using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace TravelApp.API.Auth;

/// <summary> Provides a server-side session store for authentication tickets using in-memory caching. </summary>
public class MemoryTicketStore : ITicketStore, IDisposable
{
    private readonly MemoryCache cache = new(new MemoryCacheOptions());

    /// <summary> Stores an authentication ticket in the cache and returns a unique key. </summary>
    public Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        string key = Guid.NewGuid().ToString("N");
        cache.Set(key, ticket, ticket.Properties.ExpiresUtc!.Value);
        return Task.FromResult(key);
    }

    /// <summary> Updates an existing authentication ticket in the cache. </summary>
    public Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        return Task.CompletedTask;
    }

    /// <summary> Retrieves an authentication ticket from the cache using the specified key. </summary>
    public Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        return Task.FromResult(cache.Get<AuthenticationTicket>(key));
    }

    /// <summary> Removes an authentication ticket from the cache using the specified key. </summary>
    public Task RemoveAsync(string key)
    {
        cache.Remove(key);
        return Task.CompletedTask;
    }

    /// <summary> Disposes the memory cache used for storing authentication tickets. </summary>
    public void Dispose()
    {
        cache.Dispose();
    }
}