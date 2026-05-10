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
            newStudent.StudentId = (students.Count + 1);
            students.Add(newStudent);
            return Ok();
        }

        [HttpGet]
        public IActionResult GettAll()
        {
            return Ok(students);


        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = students.FirstOrDefault(x => x.StudentId == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        [HttpGet("department/{department}")]
        public IActionResult GetByDepartment(string department)
        {
            var studentsByDept = students
                .Where(x => x.Department != null && x.Department.ToLower() == department.ToLower())
                .ToList();

            if (studentsByDept.Count == 0)
            {
                return NotFound("No students found in this department");
            }

            return Ok(studentsByDept);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, StudentProparties updatedStudent)
        {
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


        [HttpDelete]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(x => x.StudentId == id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

             students.Remove(student);


            return Ok("Delete Successfully");
        }



        }
    }
