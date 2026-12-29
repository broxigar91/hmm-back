namespace HmmApp.Infrastructure.Exceptions;

public sealed class InvalidAvatarFileException : Exception
{
    public InvalidAvatarFileException(string message) : base(message)
    {
    }
}
