using Microsoft.AspNetCore.Mvc;
using Practica01.Domain;
using Practica01.Services.Interfaces;

namespace Practica01WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacturaController : ControllerBase
    {
        private IFacturaService _facturaService;

        public FacturaController(IFacturaService facturaService)
        {
            _facturaService = facturaService;
        }

        [HttpGet]
        public ActionResult Get()
        {
            try
            {
                return Ok(_facturaService.ObtenerFacturas());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public ActionResult GetById([FromQuery]int id)
        {
            try
            {
                return Ok(_facturaService.ObtenerFactura(id));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult Post([FromBody]Factura factura)
        {
            try
            {
                if (factura == null)
                {
                    return BadRequest("Se esperaba una factura completa");
                }
                if (_facturaService.AgregarFactura(factura))
                    return Ok("Factura agregada!!");
                else
                    return StatusCode(500, "No se pudo registrar la factura!");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut]
        public IActionResult Put([FromBody]Factura factura)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromQuery]int id)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
