using System;
using dotenv.net;

namespace Frends.PlatformApi.Request.Tests;

internal abstract class TestBase
{
    internal TestBase()
    {
        DotEnv.Load();
        ApplicationId = GetEnvVar("APPLICATION_ID");
        ClientSecret = GetEnvVar("CLIENT_SECRET");
        TenantUrl = GetEnvVar("TENANT_URL");
    }

    protected string ApplicationId { get; }

    protected string ClientSecret { get; }

    protected string TenantUrl { get; }

    private static string GetEnvVar(string name) => Environment.GetEnvironmentVariable(name) ??
                                                    throw new InvalidOperationException(
                                                        $"Missing required env var: {name}");
}
