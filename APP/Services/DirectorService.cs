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
    public class DirectorService : DbService<Director>,IService<DirectorRequest, DirectorResponse>
    {
        public DirectorService(Db db) : base(db)
        {
        }
        protected override IQueryable<Director> DbQuery()
        {
            return base.DbQuery()
                .Include(d => d.Movies);
        }


        public CommandResponse Add(DirectorRequest request)
        {
            if(DbQuery().Any(directorEntity => directorEntity.FirstName == request.FirstName.Trim() && directorEntity.LastName == request.LastName.Trim()))
                return Error("\""+request.FirstName + " " + request.LastName + "\" Director with the same name already exists.");
            var directorEntity = new Director
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                IsRetired = request.IsRetired
            };
            DbAdd(directorEntity);
            return Success(directorEntity.Id,"\""+ directorEntity.FirstName + " " + directorEntity.LastName + "\" Director added successfully.");
        }

        public DirectorRequest Edit(int id)
        {
            var directorEntity = DbSingle(id);
            if (directorEntity == null)
                return null;
            var directorRequest = new DirectorRequest
            {
                Id = directorEntity.Id,
                FirstName = directorEntity.FirstName,
                LastName = directorEntity.LastName,
                IsRetired = directorEntity.IsRetired
            };
            return directorRequest;
        }

        public IQueryable<DirectorResponse> Query()
        {
            return DbQuery().Select(directorEntity => new DirectorResponse
            {
                Id = directorEntity.Id,
                FirstName = directorEntity.FirstName,
                LastName = directorEntity.LastName,
                IsRetired = directorEntity.IsRetired,
                FullNameR = directorEntity.FirstName + " " + directorEntity.LastName,

                IsRetiredR = directorEntity.IsRetired ? "Yes" : "No",
                MovieCountR = directorEntity.Movies.Count,
                MovieNamesR = string.Join(", ", directorEntity.Movies
                                    .OrderBy(m => m.Name)
                                    .Select(m => m.Name)),

                MoviesR = directorEntity.Movies.Select(movieEntity => new MovieResponse
                {
                    Id = movieEntity.Id,
                    Name = movieEntity.Name,
                    TotalRevenue = movieEntity.TotalRevenue,
                    ReleaseDate = movieEntity.ReleaseDate
                }).ToList()
            });
        }

        public CommandResponse Remove(int id)
        {
            var directorEntity = DbSingle(id);
            if (DbQuery().Any(d => d.Id == id && d.Movies.Any()))
                return Error("Director has movies and cannot be deleted. Delete the movies first.");
            if (directorEntity == null)
                return Error("Director not found.");
            DbRemove(directorEntity);
            return Success(directorEntity.Id,"\""+ directorEntity.FirstName + " " + directorEntity.LastName + "\" Director removed successfully.");
        }

        public CommandResponse Update(DirectorRequest request)
        {
            if(DbQuery().Any(directorEntity => directorEntity.Id != request.Id && directorEntity.FirstName == request.FirstName.Trim() && directorEntity.LastName == request.LastName.Trim()))
                return Error("\""+request.FirstName + " " + request.LastName + "\" Director with the same name already exists.");
            var directorEntity = DbSingle(request.Id);
            if (directorEntity == null)
                return Error("Director not found.");
            directorEntity.FirstName = request.FirstName.Trim();
            directorEntity.LastName = request.LastName.Trim();
            directorEntity.IsRetired = request.IsRetired;
            DbUpdate(directorEntity);
            return Success(directorEntity.Id,"\""+ directorEntity.FirstName + " " + directorEntity.LastName + "\" Director updated successfully.");
        }
    }
}
