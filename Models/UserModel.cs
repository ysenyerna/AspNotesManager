using System.Text.Json;
using Microsoft.AspNetCore.Identity;

public class UserModel
{ 
	required public string Username { get; set; } 
	required public string PasswordHash { get; set;}


	const string filePath = "data/users.json";

	// Validate a user
	public static UserModel? Validate(string username, string pass)
	{
		if (!File.Exists(filePath))
			return null;

		// Read user data from JSON file
		var json = File.ReadAllText(filePath);
		var users = JsonSerializer.Deserialize<List<UserModel>>(json) ?? [];

		// Check if the username exists
		var user = users.FirstOrDefault(u => u.Username == username);
		if (user is null) 
			return null;

		// Check if the password matches
		var hasher = new PasswordHasher<UserModel>();
		var result = hasher.VerifyHashedPassword(user, user.PasswordHash, pass);
		return result == PasswordVerificationResult.Failed ? null : user;
	}

}