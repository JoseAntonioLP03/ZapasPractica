using Microsoft.AspNetCore.Mvc;
using ZapasPractica.Models;
using ZapasPractica.Repositories;

namespace ZapasPractica.ViewComponents
{
    public class MenuImagenesViewComponent : ViewComponent
    {
        private RepositoryZapatillas repo;

        public MenuImagenesViewComponent(RepositoryZapatillas repo)
        {
            this.repo = repo;
        }

        //PODEMOS TENER AQUI TODOS LOS METODOS QUE QUERAMOS PERO SI QUEREMOS DEVOLVER DATOS A LA VISTA Y AL LAYOUT 
        //NECESITAMOS EL METODO InvokeAsync()

        public async Task<IViewComponentResult> InvokeAsync(int id, int? posicion)
        {
            List<ImagenZapatilla> imagenes = await this.repo.GetImagenesXZapatillaAsync(id, posicion.Value);
            return View(imagenes);
        }
    }
}
