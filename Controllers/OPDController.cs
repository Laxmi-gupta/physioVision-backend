using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class OPDController : ControllerBase
    {

        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;
        public OPDController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost]
        public IActionResult AddOpd([FromBody] OpdMaster opd)
        {
            Common.WriteLog("AddOpd started", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
            new SqlParameter("@COMPANY_ID",companyId),
            new SqlParameter("@OPD_NAME",opd.opd_name),
            new SqlParameter("@OPD_CONTACT",opd.opd_contact),
            new SqlParameter("@OPD_ADDRESS",opd.opd_address),
            new SqlParameter("@OPD_EMAIL",opd.opd_email),
            new SqlParameter("@CREATED_BY",userId),
            new SqlParameter("@MODIFIED_BY",userId),
                };
                DataSet ds = _db.GetDataSet("USP_SAVE_OPD", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string msg = ds.Tables[0].Rows[0]["MSG"].ToString();

                    if (flag == 1)
                    {
                        return Ok(new { success = true, message = msg });
                    }
                    else
                    {
                        return Ok(new { success = false, message = msg });
                    }
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog($"AddOpd exception: {ex.Message}", this, _env);
            }


            return Ok(new { success = false, message = "Error in saving opd" });
        }

        [HttpGet("fetchOpd")]
        public IActionResult get()
        {
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                DataSet ds = _db.GetDataSet($"SELECT OPD_ID, OPD_NAME, OPD_EMAIL, OPD_CONTACT, OPD_ADDRESS  FROM PHY_OPD_MASTER WHERE OPD_STATUS=1 AND COMPANY_ID={companyId}", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0)
                {
                   
                    var opdList = ds.Tables[0].AsEnumerable().Select(row => new
                    {
                        opd_id = row.Field<int>("OPD_ID"),
                        opd_name = row.Field<string>("OPD_NAME"),
                        opd_email = row.Field<string>("OPD_EMAIL"),
                        opd_contact = row.Field<string>("OPD_CONTACT"),
                        opd_address = row.Field<string>("OPD_ADDRESS")
                    }).ToList();

                    return Ok(new { success = true, message = "Opd fetched successfully", data = opdList });
                        
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Api get opd failed", ex.Message);
            }
            return Ok(new { success = false, message = "Error in fetching opd" });
            }

        [HttpPut("editOpd")]
        public IActionResult editOpd([FromBody] OpdMaster data)
        {
            Common.WriteLog($"EditOpd started | OPD_ID={data.opd_id}", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                    {
                 new SqlParameter("@OPD_ID",data.opd_id),
                 new SqlParameter("@OPD_NAME",data.opd_name),
                 new SqlParameter("@OPD_EMAIL",data.opd_email),
                 new SqlParameter("@OPD_ADDRESS",data.opd_address),
                 new SqlParameter("@OPD_CONTACT",data.opd_contact),
                 new SqlParameter("@COMPANY_ID",companyId),
                 new SqlParameter("@MODIFIED_BY", userId)
                   };
                DataSet ds = _db.GetDataSet("USP_EDIT_OPD", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string msg = ds.Tables[0].Rows[0]["MSG"].ToString();
                    if (flag == 0)
                    {
                        return Ok(new { success = false, message = msg });
                    }

                    return Ok(new { success = true, message = msg });
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog($"EditOpd exception: {ex.Message}", this, _env);
            }
            return Ok(new { success = false, message = "editOpd failed" });
        }

        [HttpPut("deleteOpd")]
        public ActionResult DeleteOpd([FromBody] deleteOpdMaster opd)
        {
            Common.WriteLog($"DeleteOpd started | OPD_ID={opd.opd_id}", this, _env);

            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
            new SqlParameter("@OPD_ID", opd.opd_id),
             new SqlParameter("@COMPANY_ID", companyId),
            new SqlParameter("@MODIFIED_BY", userId)
                };

                DataSet ds = _db.GetDataSet("USP_DELETE_OPD", CommandType.StoredProcedure, sp);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = (string)ds.Tables[0].Rows[0]["MSG"];

                    if (flag == 1)
                        return Ok(new { success = true, message = message });
                    else
                        return Ok(new { success = false, message = message });
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog($"DeleteOpd exception: {ex.Message}", this, _env);
            }
            return Ok(new { success = false, message = "Error in deleting OPD" });
        }

    }
}
