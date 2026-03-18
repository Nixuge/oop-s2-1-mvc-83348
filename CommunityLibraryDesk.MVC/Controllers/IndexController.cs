using Microsoft.AspNetCore.Mvc;

namespace CommunityLibraryDesk.MVC.Controllers;

public class HomeController : Controller {
    public IActionResult Index() {
        return View();
    }
}