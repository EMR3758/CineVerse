using CineVerse.BusinessLayer.Abstract;
using CineVerse.DataAccessLayer.Abstract;
using CineVerse.EntityLayer.Entities;

namespace CineVerse.BusinessLayer.Concrete
{
    public class GenreManager : IGenreService
    {
        private readonly IGenreDal _genreDal;

        public GenreManager(IGenreDal genreDal)
        {
            _genreDal = genreDal;
        }

        public void TDelete(Genre entity)
        {
            if (entity != null)
            {
                _genreDal.Delete(entity);
            }
        }

        public List<Genre> TGetAll()
        {
            return _genreDal.GetAll();
        }

        public Genre TGetById(int id)
        {
            return _genreDal.GetById(id);
        }

        public void TInsert(Genre entity)
        {
            if (entity != null && !string.IsNullOrWhiteSpace(entity.GenreTitle))
            {
                _genreDal.Insert(entity);
            }
        }

        public void TUpdate(Genre entity)
        {
            if (entity != null && entity.GenreId > 0 && !string.IsNullOrWhiteSpace(entity.GenreTitle))
            {
                _genreDal.Update(entity);
            }
        }
    }
}
