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

public class NetworkingBoss(
    IHttpClientFactory clientFactory,
    EnvInfo envInfo,
    Splatnet3Info splatnet3Info,

    ILogger<NetworkingBoss> logger
    )
{
    internal const string Http1ClientName = "Http1Client";
    internal const string Http2ClientName = "Http2Client";

    private readonly HttpClient _http1Client = clientFactory.CreateClient(Http1ClientName);
    private readonly HttpClient _http2Client = clientFactory.CreateClient(Http2ClientName);

    private readonly EnvInfo _envInfo = envInfo;
    private readonly Splatnet3Info _s3Info = splatnet3Info;

    private readonly ILogger _logger = logger;


    #region JSON Endpoints

    public Task<ApiSessionTokenResponse> GetSessionToken(ApiSessionToken request) =>
        SendJsonAsync<ApiSessionTokenResponse, NetworkExceptions.SessionTokenGetFailure>
        (
            client: _http1Client,
            method: HttpMethod.Post,
            request: request,
            requestName: nameof(GetSessionToken),
            userAgent: _envInfo.APIv1UserAgent,
            buildContent: () =>
            {
                return new FormUrlEncodedContent(request.BuildFormFields());
            },
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        );


    public Task<ApiTokenResponse> GetApiTokens(ApiToken request) =>
        SendJsonAsync<ApiTokenResponse, NetworkExceptions.ApiTokensGetFailure>
        (
            client: _http1Client,
            method: HttpMethod.Post,
            request: request,
            requestName: nameof(GetApiTokens),
            userAgent: _envInfo.APIv1UserAgent,
            buildContent: () =>
            {
                return new StringContent(
                    request.BuildJsonBody(),
                    Encoding.UTF8,
                    new MediaTypeHeaderValue("application/json")
                );
            },
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        );


    public Task<UsersMeResponse> GetUsersMe(UsersMe request) =>
        SendJsonAsync<UsersMeResponse, NetworkExceptions.AboutMeGetFailure>
        (
            client: _http1Client,
            method: HttpMethod.Get,
            request: request,
            requestName: nameof(GetUsersMe),
            userAgent: _envInfo.APIv2UserAgent,
            buildContent: EmptyJsonContent,
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", request.AccessToken);
                httpRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
            }
        );


    public Task<BulletTokenResponse> GetBulletToken(BulletToken request) =>
        SendJsonAsync<BulletTokenResponse, NetworkExceptions.BulletTokenGetFailure>
        (
            client: _http2Client,
            method: HttpMethod.Post,
            request: request,
            requestName: nameof(GetBulletToken),
            userAgent: _envInfo.WebViewUserAgent,
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.TryAddWithoutValidation("x-gamewebtoken", request.GameWebToken);
                httpRequest.Headers.TryAddWithoutValidation("x-app-ver", _envInfo.Version.ToString());

                httpRequest.Headers.AcceptLanguage.ParseAdd(request.Locale);
                httpRequest.Headers.TryAddWithoutValidation("cookie", "_dnt=1");
            }
        );

    public Task<TResponse> SendGraphQuery<TResponse>(GraphQuery request) =>
        SendJsonAsync<TResponse, NetworkExceptions.GraphQueryGetFailure>
        (
            client: _http2Client,
            method: HttpMethod.Post,
            request: request,
            requestName: nameof(SendGraphQuery),
            userAgent: _envInfo.WebViewUserAgent,
            buildContent: () =>
            {
                return new StringContent(
                    request.BuildJsonBody(),
                    Encoding.UTF8,
                    new MediaTypeHeaderValue("application/json")
                );
            },
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", request.BulletToken);
                httpRequest.Headers.TryAddWithoutValidation("x-requested-with", _envInfo.Identifier);
                httpRequest.Headers.TryAddWithoutValidation("x-web-view-ver", _s3Info.WebAppVersion);

                httpRequest.Headers.AcceptLanguage.ParseAdd(request.Locale);
                httpRequest.Headers.TryAddWithoutValidation("cookie", "_dnt=1");
            }
        );

    #endregion JSON Endpoints


    #region Encrypted Endpoints

    public Task<AccountLoginResult> GetNsaToken(AccountLogin request, Session session) =>
        SendEncryptedAsync<AccountLoginResult, NetworkExceptions.NsaTokenGetFailure>
        (
            request,
            session,
            nameof(GetNsaToken),
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Add("x-platform", _envInfo.Platform.ToString());
                httpRequest.Headers.Add("x-productversion", _envInfo.Version.ToString());
            }
        );


    public Task<WebServiceTokenResponse> GetWebServiceToken(WebServiceToken request, Session session) =>
        SendEncryptedAsync<WebServiceTokenResponse, NetworkExceptions.GameWebTokenGetFailure>
        (
            request,
            session,
            nameof(GetWebServiceToken),
            bearerToken: request.AccountLoginToken,
            configureRequest: (httpRequest) =>
            {
                httpRequest.Headers.Add("x-platform", _envInfo.Platform.ToString());
                httpRequest.Headers.Add("x-productversion", _envInfo.Version.ToString());
            }
        );


    public Task<MediaListResult> GetMedia(MediaList request, Session session) =>
        SendEncryptedAsync<MediaListResult, NetworkExceptions.MediaGetFailure>
        (
            request,
            session,
            nameof(GetMedia),
            bearerToken: request.NsaToken
        );


    public Task<FriendListResult> GetFriends(FriendList request, Session session) =>
        SendEncryptedAsync<FriendListResult, NetworkExceptions.FriendGetFailure>
        (
            request,
            session,
            nameof(GetFriends),
            bearerToken: request.NsaToken,
            configureRequest: httpRequest =>
            {
                httpRequest.Headers.Add("x-platform", _envInfo.Platform.ToString());
            }
        );


    public Task<ShowSelfResponse> GetSelf(ShowSelf request, Session session) =>
        SendEncryptedAsync<ShowSelfResponse, NetworkExceptions.SelfGetFailure>
        (
            request,
            session,
            nameof(GetSelf),
            bearerToken: request.NsaToken
        );


    public Task<List<PlayLogShowResponse>> GetPlayLog(PlayLogShow request, Session session) =>
        SendEncryptedAsync<List<PlayLogShowResponse>, NetworkExceptions.PlayLogShowGetFailure>
        (
            request,
            session,
            nameof(GetPlayLog),
            bearerToken: request.NsaToken
        );

    #endregion Encrypted Endpoints


    #region Remote Resource

    public async Task<byte[]> GetImage(string url)
    {
        try
        {
            using var request = CreateRequest(_http2Client, HttpMethod.Get, url, _envInfo.WebViewUserAgent);
            request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("image/*"));

            using var response = await _http2Client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsByteArrayAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Image download failed.");
            throw new NetworkExceptions.RemoteResourceGetFailure();
        }
    }

    public async Task<RemoteResource> GetRemoteResourceStream(string url)
    {
        HttpResponseMessage? response = null;
        try
        {
            using var request = CreateRequest(_http2Client, HttpMethod.Get, url, _envInfo.WebViewUserAgent);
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
        string requestName,
        string userAgent,
        Func<HttpContent>? buildContent = null,
        Action<HttpRequestMessage>? configureRequest = null)
        where TFailure : Exception, new()
    {
        try
        {
            // Build the HTTP request.
            using var httpRequest = CreateRequest(client, method, request.URL, userAgent);
            httpRequest.Content = buildContent?.Invoke();
            configureRequest?.Invoke(httpRequest);

            // Send the request and validate response.
            using var response = await client.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<TResponse>(responseJson)!;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Nintendo request {Operation} failed.", requestName);
            throw new TFailure();
        }
    }

    private async Task<TResponse> SendEncryptedAsync<TResponse, TFailure>(
        ManualBase<TResponse> request,
        Session session,
        string requestName,
        string? bearerToken = null,
        Action<HttpRequestMessage>? configureRequest = null)
        where TFailure : Exception, new()
    {
        try
        {
            // Encrypt the body and build the request.
            var url = request.URL;
            var cipherBody = await session.EncryptRequest(url, bearerToken ?? string.Empty, request.BuildRequest());

            using var httpRequest = CreateRequest(_http2Client, HttpMethod.Post, url, _envInfo.AppUserAgent);
            httpRequest.Content = new ByteArrayContent(cipherBody);
            httpRequest.Content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");

            if (!string.IsNullOrEmpty(bearerToken))
            {
                httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
            }

            configureRequest?.Invoke(httpRequest);

            // Send the request.
            using var response = await _http2Client.SendAsync(httpRequest);
            response.EnsureSuccessStatusCode();

            // Decrypt the response.
            var responseBytes = await response.Content.ReadAsByteArrayAsync();
            var responseJson = await session.DecryptResponse(responseBytes);
            var result = request.ParseResponse(responseJson, out ApiStatus statusCode);

            // Validate the embedded status code also indicates success.
            if (statusCode != ApiStatus.OK)
            {
                _logger.LogError("Nintendo request {Operation} returned status {Status}.", requestName, statusCode);
                throw new TFailure();
            }

            if (result == null)
            {
                _logger.LogWarning("Nintendo request {Operation} returned no result.", requestName);
                throw new TFailure();
            }

            return result;
        }
        catch (Exception ex) when (ex is not TFailure)
        {
            _logger.LogWarning(ex, "Nintendo request {Operation} failed.", requestName);
            throw new TFailure();
        }
    }

    private static HttpContent EmptyJsonContent() => new ByteArrayContent([])
    {
        // .NET won't allow a Content-Type on a GET request by default, so add it manually.
        Headers = { ContentType = new MediaTypeHeaderValue("application/json") }
    };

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
