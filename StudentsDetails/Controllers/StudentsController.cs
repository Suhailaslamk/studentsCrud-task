using Microsoft.AspNetCore.Mvc;
using StudentsDetails.Models;

namespace StudentsDetails.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class StudentsController : ControllerBase
    {
        public static List<Students> students = new List<Students>()
        {
            new Students {Id = 1 , Name = "suhail aslam" , Course = "dot net"},
            new Students {Id = 2 , Name = "shakeera " , Course = "python django"},
            new Students {Id = 3 , Name = "thabsheer" , Course = "python django"},
            new Students {Id = 4 , Name = "salman " , Course = "python django"},
            new Students {Id = 5 , Name = "asfak kp" , Course = "react "},
            new Students {Id = 6 , Name = "safuvan " , Course = "mern "},
            new Students {Id = 7 , Name = "nisar  falily" , Course = "python django"}


        };

        [HttpGet]
        public ActionResult<List<Students>> GetAll()
        {
            var all = students;
            return Ok(all);
        }


        [HttpGet("{id}")]

        public ActionResult<Students> GetStudent(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);
                if (student == null) return NotFound($"student not found with the id {id}");
                
                return Ok(student);
                
            }
            catch(Exception ex)
            {

                return StatusCode(500, ex.Message);

            }
            
        }

        [HttpPost]

        public  ActionResult  AddStudent(Students stud)
        {
            students.Add(stud);
            return StatusCode(200,"student added successsful");
        }
        [HttpPut("{id}")]

        public ActionResult UpdateStudent(int id,Students stud)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);
                if (student == null) return NotFound("student not found");

                student.Name = stud.Name;
                student.Course = student.Course;
                

                return StatusCode(200,"Student Updated successfull");
            }
            catch(Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
            
        }

        [HttpDelete("{id}")]

        public ActionResult DeleteStudent(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);
                if (student == null) return NotFound("student not found");

                students.Remove(student);


                return StatusCode(200, "Student Removed successfull");
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }


        }
           
        
    }
}
