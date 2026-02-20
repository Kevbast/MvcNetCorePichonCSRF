using Microsoft.AspNetCore.Mvc;

namespace MvcNetCorePichonCSRF.Controllers
{
    public class TiendaController : Controller
    {
        public IActionResult Productos()
        {
            //SI EL USER NO ESTÁ VALIDAD TODAVÍA LO LLEVAMOS A DENEGADO
            if (HttpContext.Session.GetString("USUARIO") == null)
            {
                return RedirectToAction("Denied", "Managed");
            }

            return View();
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult Productos(string direccion,string[] producto)
        {
            //SI EL USER NO ESTÁ VALIDAD TODAVÍA LO LLEVAMOS A DENEGADO
            if (HttpContext.Session.GetString("USUARIO") == null)
            {
                return RedirectToAction("Denied", "Managed");
            }
            else
            {
                //LO LLEVAMOS A PEDIDO FINAL usando tempdata pq con viewdata no sirve si se lo queremos pasar al otro controlador
                TempData["PRODUCTOS"] = producto;
                TempData["DIRECCION"] = direccion;
                return RedirectToAction("PedidoFinal");
            }


        }

        public IActionResult PedidoFinal()
        {//RECUPERAMOS LOS PRODUCTOS
            string[] productos = TempData["PRODUCTOS"] as string[];
            ViewData["DIREC"]=TempData["DIRECCION"];
            return View(productos);
        }




    }
}
