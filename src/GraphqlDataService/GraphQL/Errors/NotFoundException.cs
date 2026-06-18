namespace GraphqlDataService.GraphQL.Errors;

public sealed class NotFoundException(string message) : Exception(message);
