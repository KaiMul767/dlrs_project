using Dlrs00EntityLib;
using Dlrs06AppUil;
using Dlrs25WebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Dlrs25WebApp.Controllers;

public class HomeController : Controller
{
    private uimLisGeneral uimGen1 = new uimLisGeneral();
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public async Task<JsonResult> GetService_Recipient()
    {
        CustomClasses.DlrsApiAccParms pap1 = uimGen1.SetParamSysGetServiceReceipant();
        string JsonDs1a = await WebProcessClass.GetDlrsAppJsonData(pap1);
        if (JsonDs1a == null)
            return null;

        var data = JsonConvert.DeserializeObject<object>(JsonDs1a);
        return Json(data);
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult Contact()
    {

        return View();
    }

    public IActionResult Offices()
    {

        return View();
    }

    public IActionResult Mouza()
    {

        return View();
    }

    public IActionResult SubmitComplaint(string email, string message)
    {
        // Save to DB or send email here
        return Json(new { success = true });
    }

}
