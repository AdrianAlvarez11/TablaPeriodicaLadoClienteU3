using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TablaPeriodicaLadoClienteU3.Services;

namespace TablaPeriodicaLadoClienteU3.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TablaController : ControllerBase
    {
        public TablaController(TablaService service)
        {
            Service = service;
        }

        public TablaService Service { get; }

        [HttpGet]
        public IActionResult GetTabla()
        {
            var data = Service.GetTabla();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult GetDetalles(int id)
        {
            var elemento = Service.GetDetalles(id);
            return Ok(elemento);
        }
    }
}
