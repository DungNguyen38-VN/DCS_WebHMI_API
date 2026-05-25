using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;

namespace DCS_WebHMI.Web.Pages;

public class IndexModel : DCS_WebHMIPageModel
{
    public void OnGet()
    {

    }

    public async Task OnPostLoginAsync()
    {
        await HttpContext.ChallengeAsync("oidc");
    }
}
