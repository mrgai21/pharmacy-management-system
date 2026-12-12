namespace Pharmacy.Application.Common.Abstractions;

/// <summary>Hashes and verifies passwords. Implemented with PBKDF2-SHA256 in Infrastructure.</summary>
public interface IPasswordHasher
{
    string Hash(string password);

    bool Verify(string password, string passwordHash);
}
