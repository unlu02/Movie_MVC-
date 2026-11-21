using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Services
{
    public class GenreService : DbService<Genre>, IService<GenreRequest, GenreResponse>
    {
        public GenreService(Db db) : base(db)
        {
        }
        protected override IQueryable<Genre> DbQuery()
        {
            return base.DbQuery()
                .Include(g => g.MovieGenres)
                .ThenInclude(mg => mg.Movie);
        }

        public CommandResponse Add(GenreRequest request)
        {
            if (DbQuery().Any(genreEntity => genreEntity.Name == request.Name.Trim()))
                return Error("\"" + request.Name + "\" Genre with the same name already exists.");
            var genreEntity = new Genre
            {
                Name = request.Name.Trim()
            };
            DbAdd(genreEntity);
            return Success(genreEntity.Id,"\""+ genreEntity.Name + "\" Genre added successfully.");
        }

        public GenreRequest Edit(int id)
        {
            var genreEntity = DbSingle(id);
            if (genreEntity == null)
                return null;
            var genreRequest = new GenreRequest
            {
                Id = genreEntity.Id,
                Name = genreEntity.Name
            };
            return genreRequest;
        }

        public IQueryable<GenreResponse> Query()
        {
            return DbQuery().Select(genreEntity => new GenreResponse
            {
                Id = genreEntity.Id,
                Name = genreEntity.Name,

                MovieCountR = genreEntity.MovieGenres.Count,

                MovieNamesR = string.Join(", ", genreEntity.MovieGenres
                    .OrderBy(mg => mg.Movie.Name)
                    .Select(mg => mg.Movie.Name)),

                MoviesR = genreEntity.MovieGenres
                    .OrderBy(mg => mg.Movie.Name)
                    .Select(mg => new MovieResponse
                    {
                        Id = mg.Movie.Id,
                        Name = mg.Movie.Name,
                        ReleaseDate = mg.Movie.ReleaseDate,
                        TotalRevenue = mg.Movie.TotalRevenue
                    }).ToList()
            });
        }

        public CommandResponse Remove(int id)
        {
            var genreEntity = DbSingle(id);
            if (genreEntity == null)
                return Error("Genre not found.");
            DbRemove(genreEntity);
            return Success(id, "\"" + genreEntity.Name + "\" Genre removed successfully.");
        }

        public CommandResponse Update(GenreRequest request)
        {
            var genreEntity = DbSingle(request.Id);
            if (genreEntity == null)
                return Error("Genre not found.");
            if (DbQuery().Any(g => g.Id != request.Id && g.Name == request.Name.Trim()))
                return Error("\"" + request.Name + "\" Genre with the same name already exists.");
            genreEntity.Name = request.Name.Trim();
            DbUpdate(genreEntity);
            return Success(genreEntity.Id, "\"" + genreEntity.Name + "\" Genre updated successfully.");
        }
    }
}
