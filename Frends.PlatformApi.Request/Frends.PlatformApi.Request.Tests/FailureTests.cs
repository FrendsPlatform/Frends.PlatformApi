namespace Frends.PlatformApi.Request.Tests;

using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Frends.PlatformApi.Request.Definitions;
using NUnit.Framework;
using RestSharp;

[TestFixture]
internal class FailureTests
{
    [TestCase(Methods.Get)]
    [TestCase(Methods.Post)]
    public async Task Failed_Request_Returns_Http_Response_In_Error(Methods method)
    {
        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        var responseTask = RespondWithNotFound();

        var input = new Input
        {
            Url = $"http://127.0.0.1:{((IPEndPoint)listener.LocalEndpoint).Port}/missing",
            Token = "test",
            Method = method,
            IsMultipart = method == Methods.Post,
            FilePaths = method == Methods.Post
                ? new[] { new SendFileParameters { Fullpath = Path.Join(AppContext.BaseDirectory, "TestData", "TaskTest.yaml") } }
                : null,
        };
        var options = new Options { Timeout = 10, ThrowErrorOnFailure = false };

        var result = await PlatformApi.Request(input, options, timeout.Token);
        await responseTask;

        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.Message, Is.EqualTo("Request failed with status code 404."));
        Assert.That(result.Error.AdditionalInfo, Is.InstanceOf<RestResponse>());

        async Task RespondWithNotFound()
        {
            using var client = await listener.AcceptTcpClientAsync(timeout.Token);
            await using var stream = client.GetStream();
            var response = Encoding.ASCII.GetBytes("HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(response, timeout.Token);
        }
    }
}
