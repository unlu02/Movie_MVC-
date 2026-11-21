using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace APP.Services
{
    public class MovieService : DbService<Movie>, IService<MovieRequest, MovieResponse>
    {
        public MovieService(Db db) : base(db)
        {
        }


        protected override IQueryable<Movie> DbQuery()
        {
            return base.DbQuery()
                .Include(m => m.Director)
                .Include(m => m.MovieGenres)
                .ThenInclude(mg => mg.Genre);
        }

        public IQueryable<MovieResponse> Query()
        {
            return DbQuery().Select(m => new MovieResponse
            {
                Id = m.Id,
                Name = m.Name,
                ReleaseDate = m.ReleaseDate,
                TotalRevenue = m.TotalRevenue,
                DirectorId = m.DirectorId,
                DirectorNameR = m.Director.FirstName + " " + m.Director.LastName,

                GenreCountR = m.MovieGenres.Count,

                GenreNamesR = string.Join(", ", m.MovieGenres
                    .OrderBy(mg => mg.Genre.Name)
                    .Select(mg => mg.Genre.Name)),

                GenresR = m.MovieGenres
                    .OrderBy(mg => mg.Genre.Name)
                    .Select(mg => new GenreResponse
                    {
                        Id = mg.Genre.Id,
                        Name = mg.Genre.Name
                    }).ToList()
            });
        }

        public CommandResponse Add(MovieRequest request)
        {
            if (DbQuery().Any(m => m.Name == request.Name.Trim()))
                return Error("\"" + request.Name + "\" Movie with the same name already exists.");

            var movieEntity = new Movie
            {
                Name = request.Name.Trim(),
                ReleaseDate = request.ReleaseDate,
                TotalRevenue = request.TotalRevenue,
                DirectorId = request.DirectorId,
                GenreIds = request.GenreIds ?? new List<int>()
            };
            DbAdd(movieEntity);
            return Success(movieEntity.Id, "\"" + movieEntity.Name + "\" Movie added successfully.");
        }

        public MovieRequest Edit(int id)
        {
            var movieEntity = DbSingle(id);
            if (movieEntity == null)
                return null;

            return new MovieRequest
            {
                Id = movieEntity.Id,
                Name = movieEntity.Name,
                ReleaseDate = movieEntity.ReleaseDate,
                TotalRevenue = movieEntity.TotalRevenue,
                DirectorId = movieEntity.DirectorId,
                GenreIds = movieEntity.GenreIds
            };
        }

        public CommandResponse Update(MovieRequest request)
        {
            if (DbQuery().Any(m => m.Id != request.Id && m.Name == request.Name.Trim()))
                return Error("\"" + request.Name + "\" Movie with the same name already exists.");

            var movieEntity = DbSingle(request.Id);
            if (movieEntity == null)
                return Error("Movie not found.");

            DbRemove(movieEntity.MovieGenres);

            movieEntity.Name = request.Name.Trim();
            movieEntity.ReleaseDate = request.ReleaseDate;
            movieEntity.TotalRevenue = request.TotalRevenue;
            movieEntity.DirectorId = request.DirectorId;
            movieEntity.GenreIds = request.GenreIds ?? new List<int>();

            DbUpdate(movieEntity);
            return Success(movieEntity.Id, "\"" + movieEntity.Name + "\" Movie updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var movieEntity = DbSingle(id);
            if (movieEntity == null)
                return Error("Movie not found.");

            DbRemove(movieEntity.MovieGenres);
            DbRemove(movieEntity);

            return Success(movieEntity.Id, "\"" + movieEntity.Name + "\" Movie removed successfully.");
        }
    }
}