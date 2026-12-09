namespace PaymentProviders.Api.Square;

/// <summary>A file sent to Square.</summary>
public class SquareFile
{
	public SquareFile(Stream content, string fileName, string? contentType = null)
	{
		Content = content ?? throw new ArgumentNullException(nameof(content));
		FileName = fileName ?? throw new ArgumentNullException(nameof(fileName));
		ContentType = contentType;
	}

	public Stream Content { get; }

	public string FileName { get; }

	/// <summary>Media type; guessed from the file extension when not set.</summary>
	public string? ContentType { get; }
}
