using System;
using System.Collections.Generic;
using System.Text;
using TheMovies.ViewModel;

namespace TheMovies.Model
{
    public class Movies
    {
       public int Id { get; set;  }
        public string Name { get; set; } = "";
       public double Rating { get; set; }
        public int Genres_Id { get; set; }
        public string GenreName { get; set; } = "";
        public string GenreDescription { get; set; } = "";
    }
}
