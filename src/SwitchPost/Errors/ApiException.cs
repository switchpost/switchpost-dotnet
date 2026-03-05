namespace SwitchPost.Errors;

public sealed record ErrorDetail(string? Location, string Message, object? Value);

public class ApiException : SwitchPostException
{
	public int StatusCode { get; }
	public string ErrorType { get; }
	public string Title { get; }
	public string? Instance { get; }
	public IReadOnlyList<ErrorDetail>? Errors { get; }

	public ApiException(int statusCode, string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
		: base(detail)
	{
		StatusCode = statusCode;
		ErrorType = errorType;
		Title = title;
		Instance = instance;
		Errors = errors;
	}

	public static ApiException Build(int statusCode, string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors) => statusCode switch
	{
		400 => new BadRequestException(errorType, title, detail, instance, errors),
		401 => new AuthenticationException(errorType, title, detail, instance, errors),
		403 => new PermissionDeniedException(errorType, title, detail, instance, errors),
		404 => new NotFoundException(errorType, title, detail, instance, errors),
		409 => new ConflictException(errorType, title, detail, instance, errors),
		422 => new UnprocessableEntityException(errorType, title, detail, instance, errors),
		429 => new RateLimitException(errorType, title, detail, instance, errors),
		500 => new InternalServerException(errorType, title, detail, instance, errors),
		_ => new ApiException(statusCode, errorType, title, detail, instance, errors),
	};
}
