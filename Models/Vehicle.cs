using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Clase base del dominio que representa un vehículo genérico.
// Contiene las propiedades comunes que serán compartidas por todos los modelos.
// Esta clase se simplifico para facilitar la extensión futura.

namespace Best_Practices.Models
{
    public class Vehicle
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string Color { get; set; }
        public int Year { get; set; }

        // Preparado para futuras propiedades
        public string DefaultProperties { get; set; }
    }
}
