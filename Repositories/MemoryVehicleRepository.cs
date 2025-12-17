using Best_Practices.Models;
using System.Collections.Generic;

// Se implementa el patrón Repository en memoria.
// Permite almacenar vehículos sin depender de una base de datos.
// Esta clase facilita las pruebas y será reemplazada en el futuro


namespace Best_Practices.Repositories
{
    public class MemoryVehicleRepository : IVehicleRepository
    {
        private readonly List<Vehicle> _vehicles = new List<Vehicle>();
        // aqui se agrega el vehiculo a la lista de la memoria
        public void Add(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
        }
        // esto retorna todos los vehiculos almacenados
        public List<Vehicle> GetAll()
        {
            return _vehicles;
        }
    }
}