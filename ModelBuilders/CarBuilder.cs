using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// Implementación del patrón Builder.
// Esta seccion se encarga de construir objetos Vehicle paso a paso,
// asignando valores por defecto y permitiendo futuras extensiones
// sin modificar otras partes del sistema.


namespace Best_Practices.ModelBuilders
{
    public class CarBuilder
    {
        private readonly Vehicle _vehicle = new Vehicle();

        //se asigna tanto el año como las propiedades  por defecto del vehiculo
        public CarBuilder WithDefaultProperties()
        {
            _vehicle.Year = DateTime.Now.Year;
            _vehicle.DefaultProperties = "Propiedades por defecto iniciales";
            return this;
        }
        //se define la marca
        public CarBuilder WithBrand(string brand)
        {
            _vehicle.Brand = brand;
            return this;
        }
        //se define el modelo 
        public CarBuilder WithModel(string model)
        {
            _vehicle.Model = model;
            return this;
        }
        // se define el color 
        public CarBuilder WithColor(string color)
        {
            _vehicle.Color = color;
            return this;
        }
        // retorna el objeto vehicle
        public Vehicle Build()
        {
            return _vehicle;
        }
    }
}