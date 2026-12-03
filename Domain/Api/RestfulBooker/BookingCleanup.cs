using Core.Api;

namespace Domain.Api.RestfulBooker;

/// <summary>
/// Deletes a booking a test created, so tests don't leave data on the shared demo API (R74). Expected outcomes are
/// logged as information; anything else is reported as an error, because the booking may still exist.
/// </summary>
public static class BookingCleanup
{
    /// <summary>
    /// DELETEs <c>booking/{id}</c>. A 401/403 (token not accepted) is retried once with a fresh token.
    /// </summary>
    /// <param name="client">Client for the API.</param>
    /// <param name="id">The booking to delete.</param>
    /// <param name="authHeaders">Returns auth headers; <c>true</c> asks for a fresh token instead of a cached one.</param>
    /// <param name="info">Sink for expected outcomes.</param>
    /// <param name="error">Sink for unexpected outcomes.</param>
    /// <returns>The final DELETE status.</returns>
    public static async Task<int> DeleteAsync(
        ApiClient client,
        int id,
        Func<bool, Task<IReadOnlyDictionary<string, string>>> authHeaders,
        Action<string> info,
        Action<string> error)
    {
        var endpoint = $"booking/{id}";
        var status = (await client.SendRawAsync("DELETE", endpoint, headers: await authHeaders(false))).Status;
        if (status is 401 or 403)
        {
            info($"[Cleanup] DELETE {endpoint} -> {status}; retrying with a fresh token");
            status = (await client.SendRawAsync("DELETE", endpoint, headers: await authHeaders(true))).Status;
        }

        var message = $"[Cleanup] DELETE {endpoint} -> {status}";
        if (IsExpected(status))
        {
            info(message);
        }
        else
        {
            error($"{message}: unexpected status, the booking may still exist");
        }
        return status;
    }

    /// <summary>2xx: deleted (Restful Booker answers 201). 404/405: already gone, e.g. the test deleted it itself.</summary>
    public static bool IsExpected(int status) => status is >= 200 and < 300 or 404 or 405;
}
