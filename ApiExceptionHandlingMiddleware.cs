using System.Diagnostics.CodeAnalysis;
using FluentValidation;
using LoneWolf.Common.Api.Configuration;
using LoneWolf.Common.Api.Middleware;
using LoneWolf.Common.Api.Models;
using LoneWolf.Common.Core.Models;
using LoneWolf.Common.Api.Exceptions;


    [ExcludeFromCodeCoverage]
    public class ApiExceptionHandlingMiddleware : BaseExceptionHandlingMiddleware
    {
        public ApiExceptionHandlingMiddleware(RequestDelegate next, ILogger<ApiExceptionHandlingMiddleware> logger, LoneWolfApiConfiguration configuration)
            : base(next, logger, configuration)
        {
            
        }

        protected override ApiErrorResponse? GetApiErrorResponse(HttpContext httpContext, Exception exception, IWebHostEnvironment env)
        {
            return exception switch
            {
                BadHttpRequestException => new ApiErrorResponse
                {
                    StatusCode = StatusCodes.Status400BadRequest,
                    Content = new ApiError
                    {
                        Code = 400,
                        Message = exception.Message,
                        Details = GetErrors(exception)
                    }
                },
                NotFoundException => new ApiErrorResponse
                {
                    StatusCode = StatusCodes.Status404NotFound,
                    Content = new ApiError
                    {
                        Code = 404,
                        Message = exception.Message,
                        Details = GetErrors(exception)
                    }
                },
                ValidationException => new ApiErrorResponse
                {
                    StatusCode = StatusCodes.Status422UnprocessableEntity,
                    Content = new ApiError
                    {
                        Code = 422,
                        Message = exception.Message,
                        Details = GetErrors(exception)
                    }
                },
                _ => null
            };
        }

        private static IEnumerable<string>? GetErrors(Exception exception) => exception is ValidationException validationException
            ? validationException.Errors.Select(x => x.ErrorMessage)
            : null;
    }

