using NZWalks.API.Models.Domain;
using System.Net;

namespace NZWalks.API.Repositories
{
    public interface IImagerepository
    {
        Task<Image> Upload(Image image);
    }
}
