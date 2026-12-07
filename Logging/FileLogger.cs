// Custom implementation of ILoggerProvider and ILogger for writing logs to a file

public class FileLoggerProvider : ILoggerProvider
{

	private readonly StreamWriter _writer;
	public FileLoggerProvider(string filePath)
	{
		Directory.CreateDirectory("logs");
		_writer = new StreamWriter(filePath, append: true);
		_writer.AutoFlush = true;
	}


	public ILogger CreateLogger(string categoryName)
	{
		return new FileLogger(_writer);
	}

	public void Dispose()
	{
		_writer.Dispose();
	}
}

// ILogger class which writes logs to a file
public class FileLogger(StreamWriter writer) : ILogger
{
	// Return null, scopes are not implemented
	public IDisposable? BeginScope<TState>(TState state) where TState : notnull
	{
		return null;
	}

	public bool IsEnabled(LogLevel logLevel)
	{
		return logLevel != LogLevel.None;
	}

	// Write logs
	public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
	{
		if (!IsEnabled(logLevel))
			return;

		// Write the line to the file
		var line = $"{DateTimeOffset.Now:O} [{logLevel}]: {formatter(state, exception)}";
		writer.WriteLine(line);
	}
}