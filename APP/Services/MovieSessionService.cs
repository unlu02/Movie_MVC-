using APP.Models;
using CORE.Models;
using CORE.Services;
using CORE.Session.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Services
{
    /// <summary>
    /// Manages the watchlist (movies kept in the session) of the
    /// authenticated user by using the generic SessionService.
    /// </summary>
    public class MovieSessionService
    {
        // Constant key value to store and retrieve the watchlist
        // data in the session.
        const string KEY = "MovieSession";

        // Services to be injected for watchlist data management.
        private readonly SessionService _sessionService;
        private readonly IService<MovieRequest, MovieResponse> _movieService;

        public MovieSessionService(SessionService sessionService,
            IService<MovieRequest, MovieResponse> movieService)
        {
            _sessionService = sessionService;
            _movieService = movieService;
        }

        // Gets the watchlist items of all users kept in the session.
        // Always modify this whole list when writing to the session so
        // other users' items are not lost.
        private List<MovieSessionResponse> GetAll()
        {
            return _sessionService.Get<List<MovieSessionResponse>>(KEY)
                ?? new List<MovieSessionResponse>();
        }

        /// <summary>
        /// Gets the watchlist of the authenticated user.
        /// </summary>
        public List<MovieSessionResponse> Get()
        {
            var userId = _sessionService.AuthenticatedUserId;
            return GetAll()
                .Where(m => m.AuthenticatedUserId == userId)
                .OrderBy(m => m.Name)
                .ToList();
        }

        /// <summary>
        /// Adds the movie to the authenticated user's watchlist.
        /// </summary>
        public CommandResponse Add(int movieId)
        {
            var movie = _movieService.Single(movieId);
            if (movie is null)
                return new CommandResponse(false, "Movie not found!");

            var userId = _sessionService.AuthenticatedUserId;
            var items = GetAll();

            if (items.Any(m => m.AuthenticatedUserId == userId
                && m.MovieId == movieId))
                return new CommandResponse(false,
                    "\"" + movie.Name + "\" is already in your watchlist.",
                    movieId);

            items.Add(new MovieSessionResponse
            {
                AuthenticatedUserId = userId,
                MovieId = movie.Id,
                Name = movie.Name,
                ReleaseDateText = movie.ReleaseDate.HasValue
                    ? movie.ReleaseDate.Value.ToString("MM/dd/yyyy")
                    : string.Empty,
                TotalRevenue = movie.TotalRevenue,
                TotalRevenueText = movie.TotalRevenue.ToString("N2"),
                DirectorName = movie.DirectorNameR,
                GenreNames = movie.GenreNamesR
            });
            _sessionService.Set(KEY, items);

            return new CommandResponse(true,
                "\"" + movie.Name + "\" added to your watchlist.", movieId);
        }

        /// <summary>
        /// Removes the movie from the authenticated user's watchlist.
        /// </summary>
        public CommandResponse Remove(int movieId)
        {
            var userId = _sessionService.AuthenticatedUserId;
            var items = GetAll();

            var item = items.FirstOrDefault(m =>
                m.AuthenticatedUserId == userId && m.MovieId == movieId);
            if (item is null)
                return new CommandResponse(false,
                    "Movie not found in your watchlist!");

            items.Remove(item);
            _sessionService.Set(KEY, items);

            return new CommandResponse(true,
                "\"" + item.Name + "\" removed from your watchlist.", movieId);
        }

        /// <summary>
        /// Removes all movies of the authenticated user's watchlist.
        /// </summary>
        public CommandResponse Clear()
        {
            var userId = _sessionService.AuthenticatedUserId;
            var items = GetAll();
            items.RemoveAll(m => m.AuthenticatedUserId == userId);
            _sessionService.Set(KEY, items);
            return new CommandResponse(true, "Your watchlist is cleared.");
        }
    }
}
