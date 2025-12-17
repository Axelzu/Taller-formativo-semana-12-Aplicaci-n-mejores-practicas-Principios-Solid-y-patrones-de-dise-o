using Best_Practices.Infraestructure.Factories;
using Best_Practices.Infraestructure.Singletons;
using Best_Practices.Models;
using Best_Practices.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

// Controlador principal de la aplicación.
// Utiliza inyección de dependencias para acceder al repositorio
// y delega la creación de vehículos a las fábricas,
// evitando el acoplamiento con clases concretas.

namespace Best_Practices.Controllers
{
    public class HomeController : Controller
    {
        private readonly IVehicleRepository _repository;

        public HomeController(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public IActionResult Index()
        {
            var vehicles = _repository.GetAll();
            return View(vehicles);
        }
        //accion en la cual agrega un mustang usando el factory method
        public IActionResult AddMustang()
        {
            var factory = new FordMustangCreator();
            _repository.Add(factory.Create());
            return RedirectToAction("Index");
        }
         // Acción que agrega un explorer usando Factory Method
        public IActionResult AddExplorer()
        {
            var factory = new FordExplorerCreator();
            _repository.Add(factory.Create());
            return RedirectToAction("Index");
        }
         // Acción que agrega el nuevo modelo Escape
        public IActionResult AddEscape()
        {
            var factory = new FordEscapeCreator();
            _repository.Add(factory.Create());
            return RedirectToAction("Index");
        }
    }
}
