using System.Text.Json;

public static class NoteManager
{
	public const string filePath = "data/notes.json";

	private static List<NoteRecord> _notes = [];
	private static bool _jsonChanged = true;
	private static readonly JsonSerializerOptions serializerOptions = new() { WriteIndented = true };

	public static List<NoteRecord> GetNotes()
	{
		if (!_jsonChanged)
		{
			return _notes;
		}
		
		string json = File.ReadAllText(filePath);
		if (!string.IsNullOrWhiteSpace(json))
		{
			_notes = JsonSerializer.Deserialize<List<NoteRecord>>(json) ?? [];
		}
		_jsonChanged = false;
		return _notes;
	}

	public static void AddNote(NoteRecord newNote)
	{
		GetNotes();
		_notes.Add(newNote);

		WriteJson();
	}

	// Returns a note record by ID
	public static NoteRecord? GetNoteById(int id)
	{
		GetNotes();
		return _notes.FirstOrDefault(n => n.Id == id);
	}

	// Updates an existing note 
	public static void UpdateNote(NoteRecord note, string webRootPath)
	{
		GetNotes();
		var existingNote = GetNoteById(note.Id);
		if (existingNote is null)
			return;

		existingNote.Title = note.Title;
		existingNote.Content = note.Content;
		var oldImgPath = existingNote.ImagePath;
		existingNote.ImagePath = note.ImagePath;
		WriteJson();

		// Delete the old image
		if (oldImgPath is not null && existingNote.ImagePath is null)
		{
			File.Delete(Path.Combine(webRootPath, oldImgPath));
		}
	}

	// Delete a note by ID
	public static void DeleteNote(int id, string webRootPath)
	{
		GetNotes();
		// Find the note
		var note = _notes.FirstOrDefault(n => n.Id == id);
		if (note is null)
			return;

		// Remove the note and rewrite JSON
		_notes.Remove(note);
		WriteJson();
		// Delete the image
		if (note.ImagePath != null)
		{
			File.Delete(Path.Combine(webRootPath, note.ImagePath));
		}
		
	}

	// Writes note data to JSON file
	private static void WriteJson()
	{
		var newJson = JsonSerializer.Serialize(_notes, serializerOptions);
		File.WriteAllText(filePath, newJson);
		_jsonChanged = true;
	}
}