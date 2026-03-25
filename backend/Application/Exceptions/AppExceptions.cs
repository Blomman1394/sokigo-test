namespace Sokigo.Notes.Application.Exceptions;

public class AppException : Exception
{
    public AppException(string message) : base(message) { }
    public AppException(string message, Exception innerException) : base(message, innerException) { }
}

public class CreateObjectException : AppException
{
    public CreateObjectException(string message) : base(message) { }
    public CreateObjectException(string message, Exception innerException) : base(message, innerException) { }
}

public class UpdateFailureException : AppException
{
    public UpdateFailureException(string message) : base(message) { }
    public UpdateFailureException(string message, Exception innerException) : base(message, innerException) { }
}

public class DeleteFailureException : AppException
{
    public DeleteFailureException(string message) : base(message) { }
    public DeleteFailureException(string message, Exception innerException) : base(message, innerException) { }
}

public class NotFoundException : AppException
{
    public NotFoundException(string message) : base(message) { }
}
