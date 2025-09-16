using Sol.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sol.core.DTos;
using Sol.core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Sol.Apis.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IGenaricReposatory<Projects> _projectsRepo;
        public ProjectsController(IGenaricReposatory<Projects> projectsRepo)
        {
            _projectsRepo = projectsRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var projects = await _projectsRepo.GetAllAsync();
                if (projects == null || !projects.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Projects Not Found",
                        Data = new List<Projects>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Projects Retrieved Successfully",
                    Data = projects
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("{pnumber:int}")]
        public async Task<IActionResult> GetById(int pnumber)
        {
            try
            {
                var project = await _projectsRepo.GetByIdAsync(pnumber);
                if (project is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Project Not Found"
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Project Retrieved Successfully",
                    Data = project
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("GetByName/{pname}")]
        public async Task<IActionResult> GetByName(string pname)
        {
            try
            {
                var projects = await _projectsRepo.FindAsync(p => p.Pname == pname);
                if (projects == null || !projects.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Projects Not Found",
                        Data = new List<Projects>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Projects Retrieved Successfully",
                    Data = projects
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("GetByLocation/{plocation}")]
        public async Task<IActionResult> GetByLocation(string plocation)
        {
            try
            {
                var projects = await _projectsRepo.FindAsync(p => p.Plocation == plocation);
                if (projects == null || !projects.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Projects Not Found",
                        Data = new List<Projects>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Projects Retrieved Successfully",
                    Data = projects
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Projects projectDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                var project = new Projects
                {
                    Pname = projectDto.Pname,
                    Plocation = projectDto.Plocation,
                };

                await _projectsRepo.CreateAsync(project);
                await _projectsRepo.SaveAsync();

                return StatusCode(201, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Project Created Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Creating data",
                    Error = ex.Message
                });
            }
        }

        [HttpPut("{pnumber:int}")]
        public async Task<IActionResult> Update(int pnumber, [FromBody] Projects projectDto)
        {
            try
            {
                var old = await _projectsRepo.GetByIdAsync(pnumber);
                if (old is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Project Not Found"
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                old.Pname = projectDto.Pname;
                old.Plocation = projectDto.Plocation;

                _projectsRepo.Update(old);
                await _projectsRepo.SaveAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Updating data",
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{pnumber:int}")]
        public async Task<IActionResult> Delete(int pnumber)
        {
            try
            {
                var project = await _projectsRepo.GetByIdAsync(pnumber);
                if (project is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Project Not Found"
                    });

                _projectsRepo.Delete(project);
                await _projectsRepo.SaveAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Deleting data",
                    Error = ex.Message
                });
            }
        }
    }
}
