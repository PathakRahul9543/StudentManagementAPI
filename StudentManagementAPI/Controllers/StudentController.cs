using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;
using StudentManagementAPI.Repositories;
using Microsoft.AspNetCore.Authorization;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly StudentRepository _repo;

    public StudentController(StudentRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IActionResult Get()
    {
        return Ok(_repo.GetAll());
    }

    [HttpPost]
    public IActionResult Post(Student s)
    {
        _repo.Add(s);
        return Ok("Inserted");
    }

    [HttpPut]
    public IActionResult Put(Student s)
    {
        _repo.Update(s);
        return Ok("Updated");
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _repo.Delete(id);
        return Ok("Deleted");
    }
}