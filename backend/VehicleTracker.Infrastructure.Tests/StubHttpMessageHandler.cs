using System.Net;

namespace VehicleTracker.Infrastructure.Tests;

/// <summary>Answers every request from a delegate and remembers the request bodies.</summary>
internal sealed class StubHttpMessageHandler(Func<string, HttpContent> respond) : HttpMessageHandler
{
    public List<string> RequestBodies { get; } = [];

    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.OK;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var body = request.Content is null
            ? string.Empty
            : await request.Content.ReadAsStringAsync(cancellationToken);

        RequestBodies.Add(body);

        return new HttpResponseMessage(StatusCode) { Content = respond(body) };
    }
}
