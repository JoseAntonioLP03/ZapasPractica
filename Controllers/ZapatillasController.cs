using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using ZapasPractica.Models;
using ZapasPractica.Repositories;

namespace ZapasPractica.Controllers
{
    public class ZapatillasController : Controller
    {
        private RepositoryZapatillas repo;
        public ZapatillasController(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }
        public async Task<IActionResult> Index()
        {
            List<Zapatilla> zapatillas = await this.repo.GetZapatillasAsync(); 
            return View(zapatillas);
        }

        public async Task<IActionResult> Details(int id , int? posicion)
        {
            Zapatilla zapatilla = await this.repo.GetZapatillasDetailsAsync(id);
            ViewData["Zapatilla"] = zapatilla;

            if (posicion == null)
            {
                posicion = 1;
            }
            List<ImagenZapatilla> imagenes = await this.repo.GetImagenesXZapatillaAsync(id, posicion.Value);
            return View(imagenes);
        }

        public async Task <IActionResult> _ImagenesPartial(int id, int posicion)
        {
            List<ImagenZapatilla> imagenes = await this.repo.GetImagenesXZapatillaAsync(id, posicion);
            int numRegistros = await this.repo.GetImagenesXZapatillaCountAsync(id);

            int siguiente = posicion + 1;
            if (siguiente > numRegistros)
            {
                siguiente = 1;
            }
            int anterior = posicion - 1;
            if (anterior < 1)
            {
                anterior = numRegistros;
            }

            ViewData["ANTERIOR"] = anterior;
            ViewData["SIGUIENTE"] = siguiente;
            ViewData["ULTIMO"] = numRegistros;

            return PartialView("_ImagenesPartial", imagenes);
        }
    }
}
