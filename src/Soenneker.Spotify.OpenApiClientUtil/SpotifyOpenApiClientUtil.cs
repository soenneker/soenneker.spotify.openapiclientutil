using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.Spotify.HttpClients.Abstract;
using Soenneker.Spotify.OpenApiClientUtil.Abstract;
using Soenneker.Spotify.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.Spotify.OpenApiClientUtil;

/// <inheritdoc cref="ISpotifyOpenApiClientUtil" />
public sealed class SpotifyOpenApiClientUtil : ISpotifyOpenApiClientUtil
{
    private static readonly AnonymousAuthenticationProvider _authenticationProvider = new();
    private readonly AsyncSingleton<SpotifyOpenApiClient> _client;

    public SpotifyOpenApiClientUtil(ISpotifyOpenApiHttpClient httpClientUtil, IConfiguration _)
    {
        _client = new AsyncSingleton<SpotifyOpenApiClient>(httpClientUtil, static async (state, token) =>
        {
            var clientProvider = (ISpotifyOpenApiHttpClient)state;
            HttpClient httpClient = await clientProvider.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(_authenticationProvider, httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.ToString().TrimEnd('/')
            };

            return new SpotifyOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<SpotifyOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}
