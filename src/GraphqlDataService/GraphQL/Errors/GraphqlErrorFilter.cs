using System.ComponentModel.DataAnnotations;
using HotChocolate.Execution;

namespace GraphqlDataService.GraphQL.Errors;

public sealed class GraphqlErrorFilter : IErrorFilter
{
    public IError OnError(IError error)
    {
        if (error.Exception is ValidationException validationException)
        {
            return error
                .WithMessage(validationException.Message)
                .WithCode("VALIDATION_ERROR");
        }

        if (error.Exception is NotFoundException notFoundException)
        {
            return error
                .WithMessage(notFoundException.Message)
                .WithCode("NOT_FOUND");
        }

        if (error.Exception is ConflictException conflictException)
        {
            return error
                .WithMessage(conflictException.Message)
                .WithCode("CONFLICT");
        }

        return error
            .WithMessage("An unexpected error occurred.")
            .WithCode("INTERNAL_ERROR");
    }
}
