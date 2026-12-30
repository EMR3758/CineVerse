using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfMovieActorDal : GenericRepository<MovieActor>, IMovieActorDal
    {
        public EfMovieActorDal(CineverseContext context) : base(context)
        {
        }
    }
}