using System.Net;
using Cafebee.Tests.Support;

namespace Cafebee.Tests.Api;

public class HealthEndpointTests(CafebeeApiFactory factory) : IClassFixture<CafebeeApiFactory>
{
    [Fact]
    public async Task Health_ReturnsOk()
    {
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
