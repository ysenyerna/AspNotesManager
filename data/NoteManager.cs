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

		var newJson = JsonSerializer.Serialize(_notes, serializerOptions);
		File.WriteAllText(filePath, newJson);
		_jsonChanged = true;
	}
}