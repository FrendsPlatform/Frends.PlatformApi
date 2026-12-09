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
    [TestCase(true)]
    [TestCase(false)]
    public async Task Exception_Is_Thrown_Or_Returned_As_AdditionalInfo(bool throwOnFailure)
    {
        var input = new Input { Url = string.Empty, Token = "test", Method = Methods.Get };
        var options = new Options { Timeout = 10, ThrowErrorOnFailure = throwOnFailure };

        if (throwOnFailure)
        {
            await Assert.ThrowsAsync<ArgumentNullException>(async () => await PlatformApi.Request(input, options, CancellationToken.None));
            return;
        }

        var result = await PlatformApi.Request(input, options, CancellationToken.None);
        Assert.That(result.Success, Is.False);
        Assert.That(result.Error.AdditionalInfo, Is.InstanceOf<ArgumentNullException>());
    }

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
        Assert.That(result.Error.AdditionalInfo, Is.InstanceOf<System.Net.Http.HttpRequestException>());
        Assert.That(((System.Net.Http.HttpRequestException)result.Error.AdditionalInfo).StatusCode, Is.EqualTo(HttpStatusCode.NotFound));

        async Task RespondWithNotFound()
        {
            using var client = await listener.AcceptTcpClientAsync(timeout.Token);
            await using var stream = client.GetStream();
            await ReadRequestAsync(stream, timeout.Token);
            var response = Encoding.ASCII.GetBytes("HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\nConnection: close\r\n\r\n");
            await stream.WriteAsync(response, timeout.Token);
        }

        static async Task ReadRequestAsync(NetworkStream stream, CancellationToken cancellationToken)
        {
            var header = new MemoryStream();
            var buffer = new byte[1];
            var headerTerminator = new byte[] { 13, 10, 13, 10 };
            var matched = 0;

            while (matched < headerTerminator.Length)
            {
                var bytesRead = await stream.ReadAsync(buffer, cancellationToken);
                if (bytesRead == 0)
                    throw new EndOfStreamException("The client closed the connection before sending the request headers.");

                header.WriteByte(buffer[0]);
                matched = buffer[0] == headerTerminator[matched]
                    ? matched + 1
                    : buffer[0] == headerTerminator[0] ? 1 : 0;
            }

            var contentLength = 0;
            var headers = Encoding.ASCII.GetString(header.ToArray()).Split("\r\n");
            foreach (var line in headers)
            {
                if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase))
                {
                    contentLength = int.Parse(line["Content-Length:".Length..].Trim());
                    break;
                }
            }

            var bodyBuffer = new byte[8192];
            while (contentLength > 0)
            {
                var bytesRead = await stream.ReadAsync(bodyBuffer.AsMemory(0, Math.Min(contentLength, bodyBuffer.Length)), cancellationToken);
                if (bytesRead == 0)
                    throw new EndOfStreamException("The client closed the connection before sending the complete request body.");

                contentLength -= bytesRead;
            }
        }
    }
}
