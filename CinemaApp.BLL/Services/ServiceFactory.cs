using CinemaApp.DAL.Enums;
using CinemaApp.DAL.Repositories;

namespace CinemaApp.BLL.Services;

public enum AppStorageType
{
    InMemory,
    File
}

public static class ServiceFactory
{
    private static StorageType MapStorage(AppStorageType storageType) =>
        storageType == AppStorageType.File ? StorageType.File : StorageType.InMemory;

    public static MovieService CreateMovieService(AppStorageType storageType)
    {
        var dal = MapStorage(storageType);
        return new MovieService(
            RepositoryFactory.CreateMovieRepository(dal),
            RepositoryFactory.CreateSessionRepository(dal));
    }

    public static SessionService CreateSessionService(AppStorageType storageType)
    {
        var dal = MapStorage(storageType);
        return new SessionService(
            RepositoryFactory.CreateSessionRepository(dal),
            RepositoryFactory.CreateMovieRepository(dal));
    }

    public static TicketService CreateTicketService(AppStorageType storageType)
    {
        var dal = MapStorage(storageType);
        return new TicketService(
            RepositoryFactory.CreateTicketRepository(dal),
            RepositoryFactory.CreateSessionRepository(dal),
            RepositoryFactory.CreateMovieRepository(dal));
    }

    public static ReportService CreateReportService(AppStorageType storageType)
    {
        var dal = MapStorage(storageType);
        return new ReportService(
            RepositoryFactory.CreateMovieRepository(dal),
            RepositoryFactory.CreateSessionRepository(dal),
            RepositoryFactory.CreateTicketRepository(dal));
    }
}