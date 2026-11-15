using CORE.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APP.Domain
{
    public  class Director:Record
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }
        
        public bool IsRetired { get; set; }
        public List<Movie> Movies { get; set; } = new();
    }
}
