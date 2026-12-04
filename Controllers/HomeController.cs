using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AspNotesManager.Models;
using Microsoft.AspNetCore.Authorization;

namespace AspNotesManager.Controllers;

public class HomeController : Controller
{
	IWebHostEnvironment _env;
	public HomeController(IWebHostEnvironment env)
	{
		_env = env;
	}

	public IActionResult Index()
	{
		return View();
	}

	// Open create page
	[Authorize]
	[HttpGet]
	public IActionResult Create()
	{
		return View();
	}

	// Create a note
	[HttpPost]
	public IActionResult Create(NoteModel note)
	{
		if (!ModelState.IsValid)
			return View();

		// Validate the image
		bool hasImage = note.Image is not null && note.Image.Length > 0;
		if (hasImage)
		{
			if (note.Image!.Length >= NoteModel.maxImageFileSize)
			{
				return View();
			}
			var ext = Path.GetExtension(note.Image.FileName);
			if (ext != ".png" && ext != ".jpg")
			{
				return View();
			}
		}

		// Create the note record
		NoteRecord newNote = new() { Title = note.Title, Content = note.Content };
		var notes = NoteManager.GetNotes();
		newNote.Id = notes.Count == 0 ? 0 : notes.Last().Id + 1;

		// Write the image to disk
		if (hasImage)
		{
			var filePath = Path.Combine("uploads", "note-attachement-" + newNote.Id);
			using var stream = System.IO.File.Create(Path.Combine(_env.WebRootPath, filePath));
			note.Image!.CopyTo(stream);
			newNote.ImagePath = filePath;
		}

		NoteManager.AddNote(newNote);

		return RedirectToAction("Index", "Home");
	}

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
	}
}
