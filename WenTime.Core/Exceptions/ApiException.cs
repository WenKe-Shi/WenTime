using System;
using System.Net;

namespace WenTime.Core.Exceptions
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public string ErrorCode { get; }

        public ApiException(string message) : base(message)
        {
            StatusCode = HttpStatusCode.BadRequest;
            ErrorCode = "BadRequest";
        }

        public ApiException(string message, HttpStatusCode statusCode) : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = statusCode.ToString();
        }

        public ApiException(string message, HttpStatusCode statusCode, string errorCode) : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }
    }

    public class ResourceNotFoundException : ApiException
    {
        public ResourceNotFoundException(string message) : base(message, HttpStatusCode.NotFound, "ResourceNotFound")
        {
        }
    }

    public class UnauthorizedException : ApiException
    {
        public UnauthorizedException(string message) : base(message, HttpStatusCode.Unauthorized, "Unauthorized")
        {
        }
    }

    public class ForbiddenException : ApiException
    {
        public ForbiddenException(string message) : base(message, HttpStatusCode.Forbidden, "Forbidden")
        {
        }
    }

    public class ValidationException : ApiException
    {
        public ValidationException(string message) : base(message, HttpStatusCode.BadRequest, "ValidationError")
        {
        }
    }

    public class ConflictException : ApiException
    {
        public ConflictException(string message) : base(message, HttpStatusCode.Conflict, "Conflict")
        {
        }
    }

    public class AuthenticationFailedException : ApiException
    {
        public AuthenticationFailedException(string message) : base(message, HttpStatusCode.Unauthorized, "AuthenticationFailed")
        {
        }
    }
} 