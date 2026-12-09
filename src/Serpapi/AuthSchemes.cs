using Serpapi.Core;
using Serpapi.Core.Authentication;
using Serpapi.Core.Authentication.ApiKey;

namespace Serpapi;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(SerpapiClientOptions options)
    {
        ApiKey =
            ApiKeyQueryScheme.Create(
                "ApiKey",
                "api_key",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("SERPAPI_API_KEY"));
    }
}
