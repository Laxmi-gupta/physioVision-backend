using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using System.Data;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;

        public UserController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPut("update-profile")]
        public IActionResult UpdateProfile([FromBody] UpdateProfile data)
        {
            Common.WriteLog("UpdateProfile started", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@USER_ID", userId),
                    new SqlParameter("@FULL_NAME", data.fullName),
                    new SqlParameter("@MODIFIED_BY", userId)
                };

                DataSet ds = _db.GetDataSet("USP_UPDATE_USER_PROFILE", CommandType.StoredProcedure, sp);

                if (ds != null && ds.Tables.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string msg = ds.Tables[0].Rows[0]["MSG"].ToString();

                    return Ok(new { success = flag == 1, message = msg });
                    Common.WriteLog("UpdateProfile failed | No data returned from DB", this, _env);
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog($"UpdateProfile exception | {ex}", this, _env);
            }

            return Ok(new { success = false, message = "Error updating profile" });
        }
    }
}

