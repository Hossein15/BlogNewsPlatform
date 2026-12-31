namespace Identity.Application.Contracts.Security;
public interface IPasswordHashingService
{ string Hash(string password); bool Verify(string password,string passwordHash); }