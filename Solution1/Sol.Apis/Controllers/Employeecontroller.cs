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
    public class Employeescontroller : ControllerBase
    {
        // DI
        private readonly IGenaricReposatory<Employee> _employees;
        public Employeescontroller(IGenaricReposatory<Employee> employees)
        {
            _employees = employees;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var list = await _employees.GetAllAsync();
                if (list == null || !list.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employees Not Found",
                        Data = new List<Employee>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Data Retrieved Successfully",
                    Data = list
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

        [HttpGet("GetByProjectName/{pname}")]
        public async Task<IActionResult> GetByProjectName(string pname)
        {
            try
            {
                var employees = await _employees.FindAsync(e => e.Projects.Any(p => EF.Property<string>(p, "Pname") == pname));
                if (employees is null || !employees.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employees Not Found",
                        Data = new List<Employee>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Employees Retrieved Successfully",
                    Data = employees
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

        [HttpGet("GetByLastName/{lname}")]
        public async Task<IActionResult> GetByLastName(string lname)
        {
            try
            {
                var employees = await _employees.FindAsync(e => e.Lname == lname);
                if (employees is null || !employees.Any())
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employees Not Found",
                        Data = new List<Employee>()
                    });

                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Employees Retrieved Successfully",
                    Data = employees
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

        [HttpGet("{ssn}")]
        public async Task<IActionResult> GetById(int ssn)
        {
            try
            {
                var emp = await _employees.GetByIdAsync(ssn);
                if (emp is null)
                {
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employee Not Found"
                    });
                }
                return Ok(new
                {
                    StatusCode = StatusCodes.Status200OK,
                    Message = "Employee Retrieved Successfully",
                    Data = emp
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
        public async Task<IActionResult> Create(EmployeeDTos employeeDto)    // <- if your DTO name differs, change here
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

                var emp = new Employee
                {
                    SSN = employeeDto.SSN,
                    Fname = employeeDto.Fname,
                    Lname = employeeDto.Lname,
                    Address = employeeDto.Address,
                    Salary = employeeDto.Salary,
                    HireDate = employeeDto.HireDate
                };

                await _employees.CreateAsync(emp);
                await _employees.SaveAsync();

                return StatusCode(201, new
                {
                    StatusCode = StatusCodes.Status201Created,
                    Message = "Employee Created Successfully",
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

        [HttpPut("{ssn}")]
        public async Task<IActionResult> Update(int ssn, EmployeeDTos employeeDto)  // <- use Update DTO if you have one
        {
            try
            {
                var old = await _employees.GetByIdAsync(ssn);
                if (old is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employee Not Found"
                    });

                if (!ModelState.IsValid)
                    return BadRequest(new
                    {
                        StatusCode = StatusCodes.Status400BadRequest,
                        Message = "Invalid Data",
                        Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                    });

                old.Fname = employeeDto.Fname;
                old.Lname = employeeDto.Lname;
                old.Address = employeeDto.Address;
                old.Salary = employeeDto.Salary;
                old.HireDate = employeeDto.HireDate;

                _employees.Update(old);
                await _employees.SaveAsync();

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

        [HttpDelete("{ssn}")]
        public async Task<IActionResult> Delete(int ssn)
        {
            try
            {
                var emp = await _employees.GetByIdAsync(ssn);
                if (emp is null)
                    return NotFound(new
                    {
                        StatusCode = StatusCodes.Status404NotFound,
                        Message = "Employee Not Found",
                    });

                _employees.Delete(emp);
                await _employees.SaveAsync();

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

