namespace SwitchPost.Errors;

public sealed class BadRequestException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(400, errorType, title, detail, instance, errors);
public sealed class AuthenticationException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(401, errorType, title, detail, instance, errors);
public sealed class PermissionDeniedException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(403, errorType, title, detail, instance, errors);
public sealed class NotFoundException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(404, errorType, title, detail, instance, errors);
public sealed class ConflictException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(409, errorType, title, detail, instance, errors);
public sealed class UnprocessableEntityException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(422, errorType, title, detail, instance, errors);
public sealed class RateLimitException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(429, errorType, title, detail, instance, errors);
public sealed class InternalServerException(string errorType, string title, string detail, string? instance, IReadOnlyList<ErrorDetail>? errors)
	: ApiException(500, errorType, title, detail, instance, errors);
