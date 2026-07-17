namespace BankIO.BuildingBlocks.AspNetCore.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(Guid accountId);
}
