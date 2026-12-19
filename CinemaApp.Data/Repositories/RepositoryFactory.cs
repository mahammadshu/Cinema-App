using CinemaApp.DAL.Enums;

namespace CinemaApp.DAL.Repositories;

public static class RepositoryFactory
{
    public static IMovieRepository CreateMovieRepository(StorageType storageType)
    {
        return storageType switch
        {
            StorageType.InMemory => new InMemoryMovieRepository(),
            StorageType.File => new FileMovieRepository(),
            _ => throw new NotImplementedException("Bu saxlama növü hələ hazır deyil.")
        };
    }

    public static ISessionRepository CreateSessionRepository(StorageType storageType)
    {
        return storageType switch
        {
            StorageType.InMemory => new InMemorySessionRepository(),
            StorageType.File => new FileSessionRepository(),
            _ => throw new NotImplementedException("Bu saxlama növü hələ hazır deyil.")
        };
    }

    public static ITicketRepository CreateTicketRepository(StorageType storageType)
    {
        return storageType switch
        {
            StorageType.InMemory => new InMemoryTicketRepository(),
            StorageType.File => new FileTicketRepository(),
            _ => throw new NotImplementedException("Bu saxlama növü hələ hazır deyil.")
        };
    }
}