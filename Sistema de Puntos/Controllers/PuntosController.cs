using Microsoft.AspNetCore.Mvc;
using Sistema_de_Puntos.Interfaces;
using Sistema_de_Puntos.Models;
using System.Diagnostics;

namespace Sistema_de_Puntos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PuntosController : Controller
    {
        private readonly ISisPuntos puntosService;

            public PuntosController(ISisPuntos puntosServices)
            {
                puntosService = puntosServices;
            }
            public IActionResult Index()
            {
                return View();
            }

            [HttpGet]
            public IActionResult GetAll() => Ok(puntosService.GetAll());

            [HttpGet("{id}")]
            public IActionResult getById(Guid id)
            {
                var compra = puntosService.getById(id);
                return compra != null ? Ok(compra) : NotFound();
            }

            [HttpPost]
            public IActionResult Create([FromBody] Puntos newCompra)
            {
                var createdCompra = puntosService.Create(newCompra);
                return CreatedAtAction(nameof(getById), new {id = createdCompra.id }, createdCompra);
            }

            [HttpPut]
            public IActionResult Edit(Guid id, [FromBody] Puntos editedCompra)
            {

                return puntosService.Update(id, editedCompra) ? NoContent() : NotFound();
            }

            [HttpPatch("{id}/change-status")]
            public IActionResult ChangeStatus(Guid id)
            {
                return puntosService.ChangeStatus(id) ? Ok("Se cambió el estado de la compra") : NotFound();
            }
    }
}
