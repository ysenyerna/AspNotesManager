using System.ComponentModel.DataAnnotations;

public class NoteRecord
{
	public int Id { get; set; }
	[StringLength(50, ErrorMessage = "Title cannot be longer than 50 characters.")]
	[Required] public required string Title { get; set; }
	[Required] public required string Content { get; set; }
	public string? ImagePath { get; set; }

}

// Model used for the note creation form
public class NoteModel
{
	public static readonly int maxImageFileSize = 2 * 1024 * 1024;
	[Required] public required string Title { get; set; }
	[Required] public required string Content { get; set; }
	public IFormFile? Image { get; set; }
	public int? Id { get; set; }
}