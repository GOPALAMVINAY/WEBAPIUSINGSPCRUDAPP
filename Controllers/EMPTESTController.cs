using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WEBAPIUSINGSPCRUDAPP.Models;

namespace WEBAPIUSINGSPCRUDAPP.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EMPTESTController : ControllerBase
    {
        private readonly AptonlineContext _context;
        public EMPTESTController(AptonlineContext context)
        {
            _context = context;
        }

        [HttpGet]
        [Route("GetAll")]
        public ActionResult GetAll()
        {
            var result = _context.Emptests.FromSqlRaw("Exec sp_getemployee").ToList();
            return Ok(result);
        }
        [HttpGet]
        [Route("GetEmployeeByid/{id}")]
        public ActionResult GetEmployeeByid(int id)
        {
            var result1 = _context.Emptests.FromSqlRaw("Exec sp_getemployeebyid @id",
                new SqlParameter("id",id)
                ).AsEnumerable().FirstOrDefault();
            return Ok(result1);
        }
        [HttpPost]
        [Route("AddEmployee")]
        public ActionResult AddEmployee(Emptest emp)
        {
            var emps = _context.Database.ExecuteSqlRaw("Exec sp_insertemployee @name,@description,@duration,@modules",
                new SqlParameter("name", emp.Name),
                new SqlParameter("description", emp.Description),
                new SqlParameter("duration", emp.Duration),
                new SqlParameter("modules", emp.Modules)
                );
            return Ok("INSERTED SUCCESSFULLY");
        }
        [HttpPut]
        [Route("UpdateEmployee")]
        public ActionResult UpdateEmployee(Emptest model)
        {
            var mp = _context.Database.ExecuteSqlRaw("Exec  sp_updatemployee @id,@name,@description,@duration,@modules",
                new SqlParameter("id", model.Id),
                new SqlParameter("name", model.Name),
                new SqlParameter("description", model.Description),
                new SqlParameter("duration", model.Duration),
                new SqlParameter("modules", model.Modules)
                );
            return Ok("UPDATED SUCCESSFULLY");
        }
        [HttpDelete]
        [Route("DeleteEmployee")]
        public ActionResult DeleteEmployee(int id)
        { 
            var res = _context.Database.ExecuteSqlRaw("Exec sp_deleteemployee @id",
                new SqlParameter("id", id)
                );
            return Ok("deleted sucessfully");
        }
    }
}
