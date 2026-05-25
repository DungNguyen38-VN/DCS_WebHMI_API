using System.Threading.Tasks;
using Shouldly;
using Xunit;

namespace DCS_WebHMI.Pages;

public class Index_Tests : DCS_WebHMIWebTestBase
{
    [Fact]
    public async Task Welcome_Page()
    {
        var response = await GetResponseAsStringAsync("/");
        response.ShouldNotBeNull();
    }
}
