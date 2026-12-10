using System.ComponentModel;
using System.Data.SqlClient;
using System.Net;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/song")]
    public class SongController : ApiController
    {
        private readonly SongRepository songRepository = new SongRepository();

        [HttpGet, Route(""), Route("~/api/songs")]
        [Description("Lista todas las canciones.")]
        public IHttpActionResult Get()
        {
            return Ok(songRepository.GetSongs());
        }

        [HttpGet, Route("{id:int}", Name = "SongById"), Route("~/api/songs/{id:int}")]
        [Description("Consulta una canción por su identificador.")]
        public IHttpActionResult Get(int id)
        {
            var song = songRepository.GetSongById(id);
            return song == null ? (IHttpActionResult)NotFound() : Ok(song);
        }

        [HttpPost, Route("")]
        [Description("Registra una canción y devuelve su identificador.")]
        public IHttpActionResult Post([FromBody] Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (song == null)
            {
                return BadRequest("Envía los datos de la canción.");
            }

            song.Id = songRepository.AddSong(song);
            return CreatedAtRoute("SongById", new { id = song.Id }, song);
        }

        [HttpPut, Route("{id:int}")]
        [Description("Actualiza una canción existente. El Id del cuerpo debe coincidir con el de la URL.")]
        public IHttpActionResult Put(int id, [FromBody] Song song)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (song == null || song.Id != id)
            {
                return BadRequest("Envía una canción cuyo Id coincida con el de la URL.");
            }

            return songRepository.UpdateSong(song) == 0
                ? (IHttpActionResult)NotFound()
                : StatusCode(HttpStatusCode.NoContent);
        }

        [HttpDelete, Route("{id:int}")]
        [Description("Elimina una canción que carece de referencias en otras tablas.")]
        public IHttpActionResult Delete(int id)
        {
            try
            {
                return songRepository.DeleteSong(id) == 0 ? (IHttpActionResult)NotFound() : Ok();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                return Conflict();
            }
        }
    }
}
