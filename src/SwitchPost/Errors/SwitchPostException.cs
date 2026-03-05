namespace SwitchPost.Errors;

public class SwitchPostException : Exception
{
	public SwitchPostException(string message) : base(message) { }
	public SwitchPostException(string message, Exception innerException) : base(message, innerException) { }
}
