using GTC.AudioReceiver.Services;
using Microsoft.AspNetCore.Mvc;

namespace GTC.AudioReceiver.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AudioController : ControllerBase
    {
        private readonly VoicemeeterService _voicemeeter;

        public AudioController(VoicemeeterService voicemeeter)
        {
            _voicemeeter = voicemeeter;
        }

        [HttpGet("estado")]
        public IActionResult Estado()
        {
            return Ok(new
            {
                conectado = true,
                mensaje = "GTC Audio Receiver funcionando"
            });
        }

        [HttpPost("unificar")]
        public IActionResult Unificar()
        {
            _voicemeeter.Unificar();

            return Ok(new
            {
                exito = true,
                modo = "UNIFICADO"
            });
        }

        [HttpPost("independiente")]
        public IActionResult Independiente()
        {
            _voicemeeter.Independiente();

            return Ok(new
            {
                exito = true,
                modo = "INDEPENDIENTE"
            });
        }
    }
}