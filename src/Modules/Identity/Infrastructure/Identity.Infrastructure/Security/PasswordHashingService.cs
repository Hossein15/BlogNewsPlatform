using System.Security.Cryptography;
using Identity.Application.Contracts.Security;
namespace Identity.Infrastructure.Security;
public sealed class PasswordHashingService : IPasswordHashingService
{
 private const int Iterations=210_000;
 private const int SaltSize=16;
 private const int HashSize=32;
 private const string Algorithm="PBKDF2-SHA256";
 public string Hash(string password)
 {
  ArgumentException.ThrowIfNullOrWhiteSpace(password);
  var salt=RandomNumberGenerator.GetBytes(SaltSize);
  var hash=Rfc2898DeriveBytes.Pbkdf2(password,salt,Iterations,HashAlgorithmName.SHA256,HashSize);
  return string.Concat(Algorithm,"$",Iterations,"$",Convert.ToBase64String(salt),"$",Convert.ToBase64String(hash));
 }
 public bool Verify(string password,string passwordHash)
 {
  if(string.IsNullOrEmpty(password)||string.IsNullOrWhiteSpace(passwordHash)) return false;
  var parts=passwordHash.Split('$');
  if(parts.Length!=4||parts[0]!=Algorithm||!int.TryParse(parts[1],out var iterations)||iterations<100_000) return false;
  try {
   var salt=Convert.FromBase64String(parts[2]); var expected=Convert.FromBase64String(parts[3]);
   var actual=Rfc2898DeriveBytes.Pbkdf2(password,salt,iterations,HashAlgorithmName.SHA256,expected.Length);
   return CryptographicOperations.FixedTimeEquals(actual,expected);
  } catch(FormatException) { return false; }
 }
}