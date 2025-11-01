using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ThreadedChannels.Core.Config;
using ThreadedChannels.Web.Services;

namespace ThreadedChannels.Web.Controllers;

public class HomeController(InstallService installService, IOptions<SlackConfig> slackConfig) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        ViewData["SlackClientId"] = slackConfig.Value.ClientId;
        return View();
    }

    [HttpGet("install")]
    public async Task<IActionResult> Install(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return RedirectToAction("Index");
        }

        var success = await installService.Install(code);

        return View();
    }
}