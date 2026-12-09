using System.IO.Compression;
using System.Net.Http.Headers;
using System.Text;

namespace Tests.Unit.Http;

/// <summary>The test server must record what a client meant to send, even when the body is compressed.</summary>
public class LoopbackHttpServerTests
{
    private const string Body = """{"message":"plain text"}""";

    [Theory]
    [InlineData("gzip")]
    [InlineData("x-gzip")]
    [InlineData("deflate")]
    [InlineData("br")]
    [InlineData("gzip, identity")]
    public async Task Server_Should_RecordTheDecodedBody_When_TheRequestIsCompressed(string contentEncoding)
    {
        // Arrange
        using var server = new LoopbackHttpServer();
        using var client = new HttpClient();

        // Act
        await client.SendAsync(Request(server, Encode(contentEncoding), contentEncoding));

        // Assert: the recorded body is the original text, and the encoding is recorded too.
        Assert.Equal(Body, Assert.Single(server.RequestBodies));
        Assert.Equal(contentEncoding, Assert.Single(server.RequestContentEncodings));
    }

    [Fact]
    public async Task Server_Should_RecordAMarker_When_TheEncodingIsUnsupported()
    {
        // Arrange
        using var server = new LoopbackHttpServer();
        using var client = new HttpClient();

        // Act
        await client.SendAsync(Request(server, Encoding.UTF8.GetBytes("opaque"), "compress"));

        // Assert: never raw bytes that a "does not contain" check could pass on by accident.
        Assert.Equal("<undecodable request body: Content-Encoding compress>", Assert.Single(server.RequestBodies));
    }

    private static HttpRequestMessage Request(LoopbackHttpServer server, byte[] content, string contentEncoding)
    {
        var body = new ByteArrayContent(content);
        body.Headers.ContentType = new MediaTypeHeaderValue("application/json");
        body.Headers.Add("Content-Encoding", contentEncoding);
        return new HttpRequestMessage(HttpMethod.Post, server.BaseUrl + "echo") { Content = body };
    }

    private static byte[] Encode(string contentEncoding)
    {
        var output = new MemoryStream();
        using (Stream compressor = contentEncoding.Split(',')[0].Trim() switch
        {
            "gzip" or "x-gzip" => new GZipStream(output, CompressionLevel.Fastest, leaveOpen: true),
            "deflate" => new ZLibStream(output, CompressionLevel.Fastest, leaveOpen: true),
            "br" => new BrotliStream(output, CompressionLevel.Fastest, leaveOpen: true),
            var other => throw new ArgumentOutOfRangeException(nameof(contentEncoding), other, null),
        })
        {
            compressor.Write(Encoding.UTF8.GetBytes(Body));
        }
        return output.ToArray();
    }
}
