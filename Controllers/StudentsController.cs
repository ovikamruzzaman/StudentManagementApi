using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        public static List<StudentProparties> students = new List<StudentProparties>();

        [HttpPost]
        public IActionResult Create(StudentProparties newStudent)
        {
            try
            {
                if (newStudent == null)
                {
                    return BadRequest("Student data is required");
                }

                if (string.IsNullOrEmpty(newStudent.Name))
                {
                    return BadRequest("Student name is required");
                }

                newStudent.StudentId = (students.Count + 1);
                students.Add(newStudent);

                return Ok(newStudent);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult GettAll()
        {
            try
            {
                return Ok(students);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid student id");
                }

                var student = students.FirstOrDefault(x => x.StudentId == id);

                if (student == null)
                {
                    return NotFound("Student not found");
                }

                return Ok(student);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("department/{department}")]
        public IActionResult GetByDepartment(string department)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(department))
                {
                    return BadRequest("Department is required");
                }

                var studentsByDept = students
                    .Where(x => x.Department != null &&
                                x.Department.ToLower() == department.ToLower())
                    .ToList();

                if (studentsByDept.Count == 0)
                {
                    return NotFound("No students found in this department");
                }

                return Ok(studentsByDept);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, StudentProparties updatedStudent)
        {
            try
            {
                if (updatedStudent == null)
                {
                    return BadRequest("Student data is required");
                }

                var student = students.FirstOrDefault(x => x.StudentId == id);

                if (student == null)
                {
                    return NotFound("Student not found");
                }

                student.Name = updatedStudent.Name;
                student.Age = updatedStudent.Age;
                student.Department = updatedStudent.Department;
                student.Created = updatedStudent.Created;

                return Ok("Student updated successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }


        [HttpDelete]
        public IActionResult DeleteStudent(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid student id");
                }

                var student = students.FirstOrDefault(x => x.StudentId == id);

                if (student == null)
                {
                    return NotFound("Student not found");
                }

                students.Remove(student);

                return Ok("Deleted successfully");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

    }
}
