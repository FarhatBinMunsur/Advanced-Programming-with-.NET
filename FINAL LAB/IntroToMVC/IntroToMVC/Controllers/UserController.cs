using Microsoft.AspNetCore.Mvc;

namespace IntroToMVC.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult List()
        {
            return View();
        }

        public IActionResult Create()
        {
            Response.Cookies.Append("Name", "Mahir", new CookieOptions { Expires = DateTime.Now.AddSeconds(40), HttpOnly=true});
            Response.Cookies.Append("email", "Mahir@gmail.com");

            return View();
        }

        public IActionResult DeleteCookie()
        {
            Response.Cookies.Delete("Name");
            Response.Cookies.Append("Pass", "112233", new CookieOptions { Expires = DateTime.Now.AddSeconds(10), HttpOnly = true });
            return RedirectToAction("Create");
        }

        public IActionResult Details(int id)
        {

            var user = new Models.UserModel()
            {
                id = id,
                name = "Farhat",
                email = "mahir@gmail.com",
                password = "1234"


            };
            return View(user);
        }

    }
}
