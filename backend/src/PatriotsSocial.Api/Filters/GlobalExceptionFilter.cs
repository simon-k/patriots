using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PatriotsSocial.Api.Models.Responses;
using FluentValidation;

namespace PatriotsSocial.Api.Filters;

public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly ILogger<GlobalExceptionFilter> _logger;

    public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
    {
        _logger = logger;
    }

    public void OnException(ExceptionContext context)
    {
        var errorResponse = new ErrorResponse();

        switch (context.Exception)
        {
            case ValidationException validationException:
                errorResponse.Error.Code = "VALIDATION_ERROR";
                errorResponse.Error.Message = "Validation failed";
                errorResponse.Error.Details = validationException.Errors.Select(e => new ValidationError
                {
                    Field = e.PropertyName,
                    Message = e.ErrorMessage
                }).ToList();
                context.Result = new BadRequestObjectResult(errorResponse);
                break;

            case UnauthorizedAccessException:
                errorResponse.Error.Code = "UNAUTHORIZED";
                errorResponse.Error.Message = "Authentication required";
                context.Result = new UnauthorizedObjectResult(errorResponse);
                break;

            case KeyNotFoundException:
                errorResponse.Error.Code = "NOT_FOUND";
                errorResponse.Error.Message = context.Exception.Message;
                context.Result = new NotFoundObjectResult(errorResponse);
                break;

            case InvalidOperationException invalidOpException when invalidOpException.Message.Contains("already exists"):
                errorResponse.Error.Code = "CONFLICT";
                errorResponse.Error.Message = context.Exception.Message;
                context.Result = new ConflictObjectResult(errorResponse);
                break;

            default:
                _logger.LogError(context.Exception, "Unhandled exception occurred");
                errorResponse.Error.Code = "INTERNAL_ERROR";
                errorResponse.Error.Message = "An unexpected error occurred";
                context.Result = new ObjectResult(errorResponse)
                {
                    StatusCode = 500
                };
                break;
        }

        context.ExceptionHandled = true;
    }
}
