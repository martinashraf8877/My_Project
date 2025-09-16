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
    public class DepartmentsController : ControllerBase
    {
        private readonly IGenaricReposatory<Department> _deptRepo;
        public DepartmentsController(IGenaricReposatory<Department> deptRepo)
        {
            _deptRepo = deptRepo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var depts = await _deptRepo.GetAllAsync();
                if (depts == null || !depts.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Departments Not Found",
                        Data = new List<Department>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Departments Retrieved Successfully",
                    Data = depts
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

        [HttpGet("{dnum:int}")]
        public async Task<IActionResult> GetById(int dnum)
        {
            try
            {
                var dept = await _deptRepo.GetByIdAsync(dnum);
                if (dept is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Department Not Found"
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Department Retrieved Successfully",
                    Data = dept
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

        [HttpGet("GetByName/{dname}")]
        public async Task<IActionResult> GetByName(string dname)
        {
            try
            {
                var depts = await _deptRepo.FindAsync(d => d.Dname == dname);
                if (depts == null || !depts.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Departments Not Found",
                        Data = new List<Department>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Departments Retrieved Successfully",
                    Data = depts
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

        [HttpGet("GetByStartDate/{date}")]
        public async Task<IActionResult> GetByStartDate(DateTime date)
        {
            try
            {
                var depts = await _deptRepo.FindAsync(d => d.Start_date.Date == date.Date);
                if (depts == null || !depts.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Departments Not Found",
                        Data = new List<Department>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Departments Retrieved Successfully",
                    Data = depts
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

        [HttpGet("GetBySSN/{ssn}")]
        public async Task<IActionResult> GetBySSN(string ssn)
        {
            try
            {
                var depts = await _deptRepo.FindAsync(d => d.SSN == ssn);
                if (depts == null || !depts.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Departments Not Found",
                        Data = new List<Department>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Departments Retrieved Successfully",
                    Data = depts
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
        public async Task<IActionResult> Create([FromBody] Department deptDto)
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

                var dept = new Department
                {
                    Dname = deptDto.Dname,
                    Start_date = deptDto.Start_date,
                    SSN = deptDto.SSN
                };

                await _deptRepo.CreateAsync(dept);
                await _deptRepo.SaveAsync();

                return StatusCode(201, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Department Created Successfully"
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

        [HttpPut("{dnum:int}")]
        public async Task<IActionResult> Update(int dnum, [FromBody] Department deptDto)
        {
            try
            {
                var old = await _deptRepo.GetByIdAsync(dnum);
                if (old is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Department Not Found"
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                old.Dname = deptDto.Dname;
                old.Start_date = deptDto.Start_date;
                old.SSN = deptDto.SSN;

                _deptRepo.Update(old);
                await _deptRepo.SaveAsync();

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

        [HttpDelete("{dnum:int}")]
        public async Task<IActionResult> Delete(int dnum)
        {
            try
            {
                var dept = await _deptRepo.GetByIdAsync(dnum);
                if (dept is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Department Not Found"
                    });

                _deptRepo.Delete(dept);
                await _deptRepo.SaveAsync();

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


