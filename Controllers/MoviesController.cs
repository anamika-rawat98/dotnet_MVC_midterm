using Microsoft.AspNetCore.Mvc;
using MoviesApp.Dtos;
using MoviesApp.Models;
using MoviesApp.Repository;
using System.Globalization;

namespace MoviesApp.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class MoviesController : ControllerBase
{
    private readonly IMovieRepository _movieRepository;

    public MoviesController(IMovieRepository movieRepository)
    {
        _movieRepository = movieRepository;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<MovieReadDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<PagedResult<MovieReadDto>> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
    {
        if (pageNumber <= 0)
        {
            return BadRequest(new { message = "pageNumber must be greater than 0." });
        }

        if (pageSize <= 0)
        {
            return BadRequest(new { message = "pageSize must be greater than 0." });
        }

        var allMovies = _movieRepository.GetAll();
        var totalRecords = allMovies.Count;
        var totalPages = (int)Math.Ceiling(totalRecords / (double)pageSize);

        var skip = (pageNumber - 1) * pageSize;

        var data = allMovies
            .Skip(skip)
            .Take(pageSize)
            .Select(ToReadDto)
            .ToList();

        return Ok(new PagedResult<MovieReadDto>
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = totalPages,
            Data = data
        });
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(MovieReadDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<MovieReadDto> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var movie = _movieRepository.GetById(id);
        if (movie is null)
        {
            return NotFound();
        }

        return Ok(ToReadDto(movie));
    }

    [HttpPost]
    [ProducesResponseType(typeof(MovieReadDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<MovieReadDto> Create([FromBody] MovieCreateDto dto)
    {
        var entity = new Movie
        {
            Title = dto.Title,
            ReleaseYear = dto.ReleaseYear.ToString(CultureInfo.InvariantCulture),
            Genre = dto.Genre,
            ImgUrl = dto.ImgUrl ?? string.Empty
        };

        _movieRepository.Add(entity);

        var readDto = ToReadDto(entity);
        return CreatedAtAction(nameof(GetById), new { id = readDto.Id }, readDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Update(int id, [FromBody] MovieUpdateDto dto)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var existing = _movieRepository.GetById(id);
        if (existing is null)
        {
            return NotFound();
        }

        existing.Title = dto.Title;
        existing.ReleaseYear = dto.ReleaseYear.ToString(CultureInfo.InvariantCulture);
        existing.Genre = dto.Genre;
        existing.ImgUrl = dto.ImgUrl ?? string.Empty;

        _movieRepository.Update(existing);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest();
        }

        var existing = _movieRepository.GetById(id);
        if (existing is null)
        {
            return NotFound();
        }

        _movieRepository.Delete(id);
        return NoContent();
    }

    private static MovieReadDto ToReadDto(Movie movie)
    {
        _ = int.TryParse(movie.ReleaseYear, NumberStyles.Integer, CultureInfo.InvariantCulture, out var releaseYear);

        return new MovieReadDto
        {
            Id = movie.Id,
            Title = movie.Title,
            ReleaseYear = releaseYear,
            Genre = movie.Genre,
            ImgUrl = string.IsNullOrWhiteSpace(movie.ImgUrl) ? null : movie.ImgUrl
        };
    }
}
