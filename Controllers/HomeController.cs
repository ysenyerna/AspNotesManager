using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspNotesManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace AspNotesManager.Controllers;

public class HomeController : Controller
{
	public IActionResult Index()
	{
		return View();
	}

	[Authorize]
	public IActionResult Create()
	{
		return View();
	}

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
	}
}
