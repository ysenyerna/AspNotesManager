using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

public class AccountController : Controller
{
	// Open login page
    [AllowAnonymous]
	[HttpGet]
    public IActionResult Login()
	{
		if (User.Identity?.IsAuthenticated == true)
		{
			return RedirectToAction("Index", "Home");
		}
		return View();
	}

	// Attempt to login
	[HttpPost]
	public IActionResult Login(LogInCredentials login)
	{
		var user = UserModel.Validate(login.Username, login.Password);
		if (user is null)
		{
			ModelState.AddModelError("", "Invalid username or password.");
			return View();
		}

		var claims = new[]
		{
			new Claim(ClaimTypes.Name, user.Username)
		};

		var identity = new ClaimsIdentity(
			claims, CookieAuthenticationDefaults.AuthenticationScheme);

		HttpContext.SignInAsync(
			CookieAuthenticationDefaults.AuthenticationScheme,
			new ClaimsPrincipal(identity));
	
		return RedirectToAction("Index", "Home");
	}

	// Open logout page
	[HttpGet]
	public IActionResult Logout()
	{
		return View();
	}

	// Perform logout
	[HttpPost]
	public IActionResult LogOut()
	{
		HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
		return RedirectToAction("Index", "Home");
	}
}