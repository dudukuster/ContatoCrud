namespace ContactManager.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string name, object key)
        : base($"A entidade \"{name}\" ({key}) não foi encontrada.") { }
}
