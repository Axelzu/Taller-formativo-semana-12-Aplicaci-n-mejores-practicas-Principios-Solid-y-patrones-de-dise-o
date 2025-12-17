using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Best_Practices.Repositories
{
    public interface IVehicleRepository
    {
        void Add(Vehicle vehicle);
        List<Vehicle> GetAll();
    }
}