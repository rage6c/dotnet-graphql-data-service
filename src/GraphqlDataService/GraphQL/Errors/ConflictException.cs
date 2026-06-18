namespace GraphqlDataService.GraphQL.Errors;

public sealed class ConflictException(string message) : Exception(message);
