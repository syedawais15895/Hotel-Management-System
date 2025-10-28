using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using HotelManagement.Models;
using System.Threading.Tasks;
namespace HotelManagement.Controllers
{
    public class Accesscontroller : Controller
    {
        public bool AllowRefresh { get; private set; }

        public IActionResult Login()
        {
            ClaimsPrincipal claimuser = HttpContext.User;
            if (claimuser.Identity.IsAuthenticated)
                return RedirectToAction("Index", "Home");
            return View();
            
        }
        [HttpPost]
        public async Task <IActionResult> Login(VMLogin modelLogin)
        { 
            if(modelLogin.Email == "syedawais14211@gmail.com" && modelLogin.Password == "12345")
            {
                List<Claim> claims = new List<Claim>()
                {
                 new Claim(ClaimTypes.NameIdentifier, modelLogin.Email),
                new Claim("OtherProperties", "ExampleRole")
                };
                ClaimsIdentity claimsidentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                AuthenticationProperties properties = new AuthenticationProperties();
                {
                    AllowRefresh = true;
                }
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsidentity), properties);
                return RedirectToAction("Index", "Home");          
            }
            ViewData["ValidateMessage"] = "Invalid Credentials";
            return View();
        }
    }
}
