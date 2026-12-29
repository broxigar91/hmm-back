using HmmApp.Application.Common.Interfaces;
using InfraPasswordHasher = HmmApp.Infrastructure.Services.Interfaces.IPasswordHasher;

namespace HmmApp.Api.Adapters;

public sealed class PasswordHasherAdapter : IPasswordHasher
{
    private readonly InfraPasswordHasher _inner;

    public PasswordHasherAdapter(InfraPasswordHasher inner)
    {
        _inner = inner;
    }

    public string Hash(string password) => _inner.Hash(password);

    public bool Verify(string password, string storedHash) => _inner.Verify(password, storedHash);
}
