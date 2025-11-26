using Microsoft.AspNetCore.Mvc;

namespace POS_Inventory.Controllers
{
    public class ProfileController : Controller
    {
        public IActionResult _Profile()
        {
            return View();
        }
    }
}
