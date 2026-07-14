namespace forum.Application.InfrastructureContracts;

public record IntegrationUserContract(Guid Id, string Username,  string Email, bool IsEmailConfirmed);