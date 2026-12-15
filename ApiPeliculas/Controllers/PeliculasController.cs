using ApiPeliculas.Modelos;
using ApiPeliculas.Modelos.Dtos;
using ApiPeliculas.Repositorio.IRepositorio;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using static ApiPeliculas.Modelos.Dtos.CrearPeliculaDto;

namespace ApiPeliculas.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Microsoft.AspNetCore.Authorization.Authorize]
    public class PeliculasController : ControllerBase
    {
        // Inyecta las dependencias
        private readonly IPeliculaRepositorio _pelrepo;
        private readonly ICategoriaRepositorio _ctrepo;
        private readonly IMapper _mapper;

        // Constructor
        public PeliculasController(IPeliculaRepositorio pelrepo, ICategoriaRepositorio ctrepo, IMapper mapper)
        {
            _pelrepo = pelrepo;
            _mapper = mapper;
            _ctrepo = ctrepo;
        }


        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]

        public IActionResult GetPeliculas()
        {
            var listaPeliculas = _pelrepo.GetPeliculas();
            var listaPeliculasDTO = new List<PeliculaDto>();
            foreach (var lista in listaPeliculas)
            {
                listaPeliculasDTO.Add(_mapper.Map<PeliculaDto>(lista));
            }
            return Ok(listaPeliculasDTO);
        }


        [HttpGet("{peliculaId:int}", Name = "GetPelicula")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPelicula(int peliculaId)
        {
            var itemPelicula = _pelrepo.GetPelicula(peliculaId);
            if (itemPelicula == null)
            {
                return NotFound();
            }
            var itemPeliculaDTO = _mapper.Map<PeliculaDto>(itemPelicula);
            return Ok(itemPeliculaDTO);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult CrearPelicula([FromBody] CrearPeliculaDto crearPeliculaDto)
        {
            if (crearPeliculaDto == null)
            {
                return BadRequest(ModelState);
            }

            if (_pelrepo.ExistePelicula(crearPeliculaDto.Nombre))
            {
                ModelState.AddModelError("", "La película ya existe");
                return StatusCode(404, ModelState);
            }

            // Validar si la categoría existe
            if (!_ctrepo.ExisteCategoria(crearPeliculaDto.CategoriaId))
            {
                return NotFound(new { mensaje = "La categoría no existe" });
            }

            // Validar si la clasificación es válida
            if (!Enum.IsDefined(typeof(CrearTipoClasificacion), crearPeliculaDto.Clasificacion))
            {
                return BadRequest(new { mensaje = "La clasificación no es válida" });
            }

            var pelicula = _mapper.Map<Pelicula>(crearPeliculaDto);

            if (!_pelrepo.CrearPelicula(pelicula))
            {
                ModelState.AddModelError("", $"Algo salió mal al guardar la película {pelicula.Nombre}");
                return StatusCode(500, ModelState);
            }

            return CreatedAtRoute("GetPelicula", new { peliculaId = pelicula.Id }, pelicula);
        }



        [HttpPatch("{peliculaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult ActualizarPatchPelicula(int peliculaId, [FromBody] PeliculaDto peliculaDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (peliculaDto == null || peliculaId != peliculaDto.Id)
            {
                return BadRequest(ModelState);
            }

            if (!_pelrepo.ExistePelicula(peliculaId))
            {
                return NotFound($"No se encontró la pelicula {peliculaDto.Nombre}");
            }

            if (!_ctrepo.ExisteCategoria(peliculaDto.CategoriaId))
            {
                return NotFound(new { mensaje = "La categoría no existe" });
            }

            var pelicula = _mapper.Map<Pelicula>(peliculaDto);

            if (!_pelrepo.ActualizarPelicula(pelicula))
            {
                ModelState.AddModelError("", $"Algo salió mal al actualizar la pelicula {pelicula.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpDelete("{peliculaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult BorrarPelicula(int peliculaId)
        {
            if (!_pelrepo.ExistePelicula(peliculaId))
            {
                return NotFound();
            }

            var pelicula = _pelrepo.GetPelicula(peliculaId);

            if (!_pelrepo.BorrarPelicula(pelicula))
            {
                ModelState.AddModelError("", $"Algo salió mal al eliminar la pelicula {pelicula.Nombre}");
                return StatusCode(500, ModelState);
            }

            return NoContent();
        }


        [HttpPatch("GetPeliculaEnCategoria/{categoriaId:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPeliculaEnCategoria(int categoriaId)
        {
            var listaPeliculas = _pelrepo.GetPeliculasEnCategoria(categoriaId);
            if (listaPeliculas == null)
            {
                return NotFound();
            }
            var listaPeliculasDTO = new List<PeliculaDto>();
            foreach (var lista in listaPeliculas)
            {
                listaPeliculasDTO.Add(_mapper.Map<PeliculaDto>(lista));
            }
            return Ok(listaPeliculasDTO);
        }

        [HttpPatch("GetPeliculaPorNombre")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public IActionResult GetPeliculaPorNombre(string nombre)
        {
            var listaPeliculas = _pelrepo.BuscarPelicula(nombre);
            if (listaPeliculas == null)
            {
                return NotFound();
            }
            var listaPeliculasDTO = new List<PeliculaDto>();
            foreach (var lista in listaPeliculas)
            {
                listaPeliculasDTO.Add(_mapper.Map<PeliculaDto>(lista));
            }
            return Ok(listaPeliculasDTO);
        }
    }
}
