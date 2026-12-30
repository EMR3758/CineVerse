using CineVerse.EntityLayer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.Abstract
{
    public interface IMovieDal : IGenericDal<Movie>
    {
        List<Movie> GetTrendingMovies(int count);
        List<Movie> GetTopRatedMovies(int count);
    }
}
