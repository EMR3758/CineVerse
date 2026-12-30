using CineVerse.DataAccessLayer.Abstract;
using CineVerse.DataAccessLayer.Context;
using CineVerse.DataAccessLayer.Repositories;
using CineVerse.EntityLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CineVerse.DataAccessLayer.EntityFramework
{
    public class EfMovieDal : GenericRepository<Movie>,IMovieDal
    {
        public EfMovieDal(CineverseContext context) : base(context)
        {

        }

        public List<Movie> GetTopRatedMovies(int count)
        {
            return _context.Movies
       .AsNoTracking()
       .Include(x => x.MovieGenres)
       .ThenInclude(x => x.Genre)
       .Where(x => x.MovieStatus)
       .OrderByDescending(x => x.MovieImdbRating)
       .Take(count)
       .ToList();
        }

        public List<Movie> GetTrendingMovies(int count)
        {
            return _context.Movies
        .AsNoTracking()
        .Include(x => x.MovieGenres)
        .ThenInclude(x => x.Genre)
        .Where(x => x.MovieStatus && x.MovieIsTrending)
        .OrderByDescending(x => x.MovieViewCount)
        .Take(count)
        .ToList();
        }
    }
}
