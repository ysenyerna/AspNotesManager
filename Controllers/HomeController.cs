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
		{
			ModelState.AddModelError("", "Please fill in title and content.");
			return View();
		}

		// Assign an ID
		var notes = NoteManager.GetNotes();
		var id = notes.Count == 0 ? 0 : notes.Last().Id + 1;

		// Validate and create the note
		if (!ValidateNote(note, id, out var newNote, out var err))
		{
			ModelState.AddModelError("", err);
			return View();
		}
		NoteManager.AddNote(newNote!);

		return RedirectToAction("Index", "Home");
	}

	// Delete a note
	[HttpPost]
	public IActionResult DeleteNote(int id)
	{
		NoteManager.DeleteNote(id, _env.WebRootPath);
		return RedirectToAction("Index", "Home");
	}

	// Open update page
	[HttpGet]
	public IActionResult Update(int id)
	{
		var note = NoteManager.GetNoteById(id);
		if (note is null)
			return RedirectToAction("Index", "Home");
		
		NoteModel model = new()
		{
			Id = note.Id,
			Title = note.Title,
			Content = note.Content,
		};
		return View(model);
	}

	// Apply updates to note
	[HttpPost]
	public IActionResult Update(NoteModel note)
	{
		if (!ModelState.IsValid)
		{
			ModelState.AddModelError("", "Please fill in title and content.");
			return View();
		}

		if (!ValidateNote(note, note.Id!.Value, out var newNote, out var err))
		{
			ModelState.AddModelError("", err);
			return View();
		}
		NoteManager.UpdateNote(newNote!, _env.WebRootPath);

		return RedirectToAction("Index", "Home");
	}

	[ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
	public IActionResult Error()
	{
		return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
	}


	// Validates a note model and creates a note record
	private bool ValidateNote(NoteModel note, int id, out NoteRecord? newNote, out string errMsg)
	{
		errMsg = "";
		newNote = null;
		// Validate the image
		bool hasImage = note.Image is not null && note.Image.Length > 0;
		string imgExt = "";
		if (hasImage)
		{
			if (note.Image!.Length >= NoteModel.maxImageFileSize)
			{
				errMsg = "Image must be less than 2 MB";
				return false;
			}
			imgExt = Path.GetExtension(note.Image.FileName);
			if (imgExt != ".png" && imgExt != ".jpg")
			{
				errMsg = "Image must be .png or .jpg.";
				return false;
			}
		}

		// Create the note record
		newNote = new() { Id = id, Title = note.Title, Content = note.Content };

		// Write the image to disk
		if (hasImage)
		{
			var filePath = Path.Combine("uploads", "note-attachement-" + newNote.Id + imgExt);
			using var stream = System.IO.File.Create(Path.Combine(_env.WebRootPath, filePath));
			note.Image!.CopyTo(stream);
			newNote.ImagePath = filePath;
		}

		return true;
	}
}
