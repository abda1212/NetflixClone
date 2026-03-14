using NetflixClone.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Domain.Entities
{
    public class Movie
    {
        public MovieId Id { get; }
        public string Title { get; }
        public string Genre { get; }
        public int ReleaseYear { get; }

        public Movie(MovieId id, string title, string genre, int releaseYear)
        {
            Id = id;
            Title = title;
            Genre = genre;
            ReleaseYear = releaseYear;
        }
    }
}
