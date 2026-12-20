using Microsoft.Extensions.Logging;
using NSA.Network.Core.Accounts.Connect.v1;
using NSA.Network.Core.Accounts.v2;
using NSA.Network.Core.Api;
using NSA.Network.Core.Api.v4;
using NSA.Network.Core.Common;
using NSA.Network.Core.Common.Interfaces;
using NSA.Security.Core;
using ORCA.Main.Exceptions;
using ORCA.Main.Models;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ORCA.Main.Bosses;

public class NetworkingBoss
{
    internal const string Http1ClientName = "Http1Client";
    internal const string Http2ClientName = "Http2Client";

    private readonly HttpClient _http1Client;
    private readonly HttpClient _http2Client;

    private readonly EnvInfo _envInfo;

    private readonly ILogger _logger;

    public NetworkingBoss(
        IHttpClientFactory clientFactory,
        EnvInfo envInfo,

        ILogger<NetworkingBoss> logger
    )
    {
        _http1Client = clientFactory.CreateClient(Http1ClientName);
        _http2Client = clientFactory.CreateClient(Http2ClientName);

        _envInfo = envInfo;

        _logger = logger;
    }

    #region JSON Endpoints

    public Task<ApiSessionTokenResponse> GetSessionToken(ApiSessionToken request) =>
        SendJsonAsync<ApiSessionTokenResponse, NetworkExceptions.SessionTokenGetFailure>(
            _http1Client, HttpMethod.Post, request, nameof(GetSessionToken), _envInfo.APIv1UserAgent,
            buildContent: () => new FormUrlEncodedContent(request.BuildFormFields()),
            configureHeaders: AcceptJson);


    public Task<ApiTokenResponse> GetApiTokens(ApiToken request) =>
        SendJsonAsync<ApiTokenResponse, NetworkExceptions.ApiTokensGetFailure>(
            _http1Client, HttpMethod.Post, request, nameof(GetApiTokens), _envInfo.APIv1UserAgent,
            buildContent: () => new StringContent(request.BuildJsonBody(), Encoding.UTF8, new MediaTypeHeaderValue("application/json")),
            configureHeaders: AcceptJson);


    public Task<UsersMeResponse> GetUsersMe(UsersMe request) =>
        SendJsonAsync<UsersMeResponse, NetworkExceptions.ApiTokensGetFailure>(
            _http1Client, HttpMethod.Get, request, nameof(GetUsersMe), _envInfo.APIv2UserAgent,
            buildContent: CreateEmptyJsonContent,
            configureHeaders: headers =>
            {
                headers.Authorization = new AuthenticationHeaderValue("Bearer", request.AccessToken);
                headers.TryAddWithoutValidation("Accept-Language", "en-US");
                AcceptJson(headers);
            });

    public Task<BulletTokenResponse> GetBulletToken(BulletToken request) =>
        SendJsonAsync<BulletTokenResponse, NetworkExceptions.BulletTokenGetFailure>(
            _http2Client, HttpMethod.Post, request, nameof(GetBulletToken), _envInfo.WebViewUserAgent,
            buildContent: CreateEmptyJsonContent,
            configureHeaders: headers =>
            {
                headers.TryAddWithoutValidation("x-app-ver", _envInfo.Version.ToString());
                headers.TryAddWithoutValidation("x-gamewebtoken", request.GameWebToken);
                headers.TryAddWithoutValidation("accept-language", "en-US");
                headers.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
            });

    #endregion JSON Endpoints


    #region Encrypted Endpoints

    public Task<AccountLoginResult> GetNsaToken(AccountLogin request, Session session) =>
        SendEncryptedAsync<AccountLoginResult, NetworkExceptions.NsaTokenGetFailure>(
            request, session, nameof(GetNsaToken),
            configureRequest: httpRequest =>
            {
                httpRequest.Content!.Headers.Add("x-platform", _envInfo.Platform.ToString());
                httpRequest.Content.Headers.Add("x-productversion", _envInfo.Version.ToString());
            });

    public Task<WebServiceTokenResponse> GetWebServiceToken(WebServiceToken request, Session session) =>
        SendEncryptedAsync<WebServiceTokenResponse, NetworkExceptions.GameWebTokenGetFailure>(
            request, session, nameof(GetWebServiceToken), bearerToken: request.AccountLoginToken,
            configureRequest: httpRequest =>
            {
                httpRequest.Headers.Add("x-platform", _envInfo.Platform.ToString());
                httpRequest.Headers.Add("x-productversion", _envInfo.Version.ToString());
            });

    public Task<MediaListResult> GetMedia(MediaList request, Session session) =>
        SendEncryptedAsync<MediaListResult, NetworkExceptions.MediaGetFailure>(
            request, session, nameof(GetMedia), bearerToken: request.NsaToken);

    public Task<FriendListResult> GetFriends(FriendList request, Session session) =>
        SendEncryptedAsync<FriendListResult, NetworkExceptions.FriendGetFailure>(
            request, session, nameof(GetFriends), bearerToken: request.NsaToken,
            configureRequest: httpRequest => httpRequest.Headers.Add("x-platform", _envInfo.Platform.ToString()));

    public Task<ShowSelfResponse> GetSelf(ShowSelf request, Session session) =>
        SendEncryptedAsync<ShowSelfResponse, NetworkExceptions.SelfGetFailure>(
            request, session, nameof(GetSelf), bearerToken: request.NsaToken);

    public Task<List<PlayLogShowResponse>> GetPlayLog(PlayLogShow request, Session session) =>
        SendEncryptedAsync<List<PlayLogShowResponse>, NetworkExceptions.PlayLogShowGetFailure>(
            request, session, nameof(GetPlayLog), bearerToken: request.NsaToken);

    #endregion Encrypted Endpoints


    #region Remote Resource

    public async Task<RemoteResource> GetRemoteResourceStream(string url)
    {
        HttpResponseMessage? response = null;
        try
        {
            using var request = CreateRequest(_http2Client, HttpMethod.Get, url, _envInfo.AppUserAgent);
            response = await _http2Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            var stream = await response.Content.ReadAsStreamAsync();
            return new RemoteResource(response, stream);
        }
        catch
        {
            response?.Dispose();
            throw new NetworkExceptions.RemoteResourceGetFailure();
        }
    }

    public sealed class RemoteResource(HttpResponseMessage response, Stream stream) : IDisposable
    {
        public Stream Stream { get; } = stream;
        private readonly HttpResponseMessage _response = response;

        public void Dispose()
        {
            Stream.Dispose();
            _response.Dispose();
        }
    }

    #endregion Remote Resource


    private async Task<TResponse> SendJsonAsync<TResponse, TFailure>(
        HttpClient client,
        HttpMethod method,
        IRequestBase request,
        string operation,
        string userAgent,
        Func<HttpContent>? buildContent = null,
        Action<HttpRequestHeaders>? configureHeaders = null)
        where TFailure : Exception, new()
    {
        try
        {
            using var httpRequest = CreateRequest(client, method, request.URL, userAgent);
            httpRequest.Content = buildContent?.Invoke();
            configureHeaders?.Invoke(httpRequest.Headers);

            using var response = await client.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<TResponse>(responseJson)!;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Nintendo request {Operation} failed.", operation);
            throw new TFailure();
        }
    }

    private async Task<TResponse> SendEncryptedAsync<TResponse, TFailure>(
        ManualBase<TResponse> request,
        Session session,
        string operation,
        string? bearerToken = null,
        Action<HttpRequestMessage>? configureRequest = null)
        where TFailure : Exception, new()
    {
        try
        {
            var url = request.URL;
            var cipherBody = await session.EncryptRequest(url, bearerToken ?? string.Empty, request.BuildRequest());

            using var httpRequest = CreateRequest(_http2Client, HttpMethod.Post, url, _envInfo.AppUserAgent);
            httpRequest.Content = new ByteArrayContent(cipherBody);
            httpRequest.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            if (bearerToken is not null)
            {
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            configureRequest?.Invoke(httpRequest);

            using var response = await _http2Client.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            var responseBytes = await response.Content.ReadAsByteArrayAsync();
            var responseJson = await session.DecryptResponse(responseBytes);
            var result = request.ParseResponse(responseJson, out ApiStatus statusCode);

            if (statusCode != ApiStatus.OK)
            {
                _logger.LogError("Nintendo request {Operation} returned status {Status}.", operation, statusCode);
                throw new TFailure();
            }

            if (result is null)
            {
                _logger.LogWarning("Nintendo request {Operation} returned no result.", operation);
                throw new TFailure();
            }

            return result;
        }
        catch (Exception ex) when (ex is not TFailure)
        {
            _logger.LogWarning(ex, "Nintendo request {Operation} failed.", operation);
            throw new TFailure();
        }
    }

    private static HttpContent CreateEmptyJsonContent() => new ByteArrayContent([])
    {
        // .NET won't allow a Content-Type on a GET request by default, so add it manually.
        Headers = { ContentType = new MediaTypeHeaderValue("application/json") }
    };

    private static void AcceptJson(HttpRequestHeaders headers)
    {
        headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    private static HttpRequestMessage CreateRequest(HttpClient client, HttpMethod method, string url, string userAgent)
    {
        var request = new HttpRequestMessage(method, url)
        {
            Version = client.DefaultRequestVersion,
            VersionPolicy = client.DefaultVersionPolicy
        };

        // The native app user agent has no space before its platform comment, so add it manually.
        request.Headers.TryAddWithoutValidation("User-Agent", userAgent);
        
        return request;
    }
}
