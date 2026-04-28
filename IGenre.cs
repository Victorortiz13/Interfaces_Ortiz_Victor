using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces_Ortiz_Victor
{
    internal interface IGenre
    {
        /// <summary>
        /// Automatic Properties that set automatic values for Esrb, Genre, and Title
        /// </summary>
        public string Esrb {  get; set; }

        public string Genre { get; set; }
        
        public string Title { get; set; }
        // Defines a method called Describe
        public string Describe();
    }
}
