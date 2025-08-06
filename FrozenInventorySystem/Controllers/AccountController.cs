using System.Web.Mvc;

namespace FrozenInventorySystem.Controllers
{
    public class AccountController : Controller
    {
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
    }
}