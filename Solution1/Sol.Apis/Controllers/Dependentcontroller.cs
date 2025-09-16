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
    public class DependentsController : ControllerBase
    {
        private readonly IGenaricReposatory<Dependent> _depRepo;
        public DependentsController(IGenaricReposatory<Dependent> depRepo)
        {
            _depRepo = depRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var deps = await _depRepo.GetAllAsync();
                if (deps == null || !deps.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Dependents Not Found",
                        Data = new List<Dependent>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Dependents Retrieved Successfully",
                    Data = deps
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = StatusCodes.Status500InternalServerError,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var dep = await _depRepo.GetByIdAsync(id);
                if (dep is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Dependent Not Found"
                    });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Dependent Retrieved Successfully",
                    Data = dep
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("GetByESSN/{essn}")]
        public async Task<IActionResult> GetByESSN(string essn)
        {
            try
            {
                var deps = await _depRepo.FindAsync(d => d.ESSN == essn);
                if (deps == null || !deps.Any())
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Dependents Not Found",
                        Data = new List<Dependent>()
                    });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Dependents Retrieved Successfully",
                    Data = deps
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpGet("GetByRelationship/{rel}")]
        public async Task<IActionResult> GetByRelationship(string rel)
        {
            try
            {
                var deps = await _depRepo.FindAsync(d => d.Relationship == rel);
                if (deps == null || !deps.Any())
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Dependents Not Found",
                        Data = new List<Dependent>()
                    });

                return Ok(new
                {
                    StatusCode = 200,
                    Message = "Dependents Retrieved Successfully",
                    Data = deps
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Retrieving data",
                    Error = ex.Message
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Dependent depDto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = 400,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                var dep = new Dependent
                {
                    ESSN = depDto.ESSN,
                    Dependent_name = depDto.Dependent_name,
                    Sex = depDto.Sex,
                    Bdate = depDto.Bdate,
                    Relationship = depDto.Relationship
                };

                await _depRepo.CreateAsync(dep);
                await _depRepo.SaveAsync();

                return StatusCode(201, new
                {
                    StatusCode = 201,
                    Message = "Dependent Created Successfully"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Creating data",
                    Error = ex.Message
                });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Dependent depDto)
        {
            try
            {
                var old = await _depRepo.GetByIdAsync(id);
                if (old is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Dependent Not Found"
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = 400,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                old.ESSN = depDto.ESSN;
                old.Dependent_name = depDto.Dependent_name;
                old.Sex = depDto.Sex;
                old.Bdate = depDto.Bdate;
                old.Relationship = depDto.Relationship;

                _depRepo.Update(old);
                await _depRepo.SaveAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Updating data",
                    Error = ex.Message
                });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var dep = await _depRepo.GetByIdAsync(id);
                if (dep is null)
                    return NotFound(new
                    {
                        StatusCode = 404,
                        Message = "Dependent Not Found"
                    });

                _depRepo.Delete(dep);
                await _depRepo.SaveAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    StatusCode = 500,
                    Message = "An Error Occurred While Deleting data",
                    Error = ex.Message
                });
            }
        }
    }
}
