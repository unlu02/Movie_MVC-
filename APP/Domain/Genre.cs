using CORE.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Domain
{
    public class Genre:Record
    {
        public string Name { get; set; }
        public List<MovieGenre> MovieGenres { get; set; } = new();
    }
}
