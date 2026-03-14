using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetflixClone.Application.UseCases.Movies.GetMovieById
{
    public class GetMovieByIdResponse
    {
        public string Id { get; }
        public string Title { get; }

        public GetMovieByIdResponse(string id, string title)
        {
            Id = id;
            Title = title;
        }
    }
}
