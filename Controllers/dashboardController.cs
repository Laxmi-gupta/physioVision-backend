using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using System.Data;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class dashboardController : ControllerBase
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;
        public dashboardController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public IActionResult show(int status)
        {
            Common.WriteLog($"Dashboard Show started | Status={status}", this, _env);
            try
            {
                var username = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
                var companyId = User.FindFirst("CompanyId")?.Value;
                sp = new SqlParameter[] {
                        new SqlParameter("@USERNAME",username),
                        new SqlParameter("@COMPANY_ID",companyId),
                        new SqlParameter("@STATUS",status)
                    };

                    DataSet ds = _db.GetDataSet("USP_GET_PATIENT_BY_DOCTOR", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var patientList = ds.Tables[0].AsEnumerable()
                    .Select(r => new
                    {
                        patient_id = r["REG_ID"].ToString(),
                        patientName = r["PATIENT_NAME"].ToString(),
                        Reference = r["REFERRED_BY"].ToString(),
                        time = Convert.ToDateTime(r["MODIFIED_ON"]).ToString("hh:mm tt")
                    })
                    .ToList();

                    return Ok(patientList);
                }
                else
                {
                    return Ok(new { success = false, message = "Error in displaying Patient details" });
                }

            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);


            }

            return Ok(new { success = false, message = "Error in displaying Patient details" });
        }

        [HttpGet("visited")]
        public IActionResult visitedPatients()
        {
            Common.WriteLog("VisitedPatients started", this, _env);
            try
            {
                var username = User.FindFirst("http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value;
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                sp = new SqlParameter[] {
                    new SqlParameter("@USERNAME",username),
                    new SqlParameter("@COMPANY_ID",companyId)
                };

                DataSet ds = _db.GetDataSet("USP_GET_VISITED_PATIENT", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var patientList = ds.Tables[0].AsEnumerable()
                    .Select(r => new
                    {
                        patient_id = r["REG_ID"].ToString(),
                        patientName = r["PATIENT_NAME"].ToString(),
                        Reference = r["REFERRED_BY"].ToString(),
                        time = Convert.ToDateTime(r["MODIFIED_ON"]).ToString("hh:mm tt")
                    })
                    .ToList();

                    return Ok(patientList);
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);

            }

            return Ok(new { success = false, message = "Error in displaying visited Patient details" });
        }

        [HttpPut("editstatus")]
        public ActionResult editStatus([FromBody] updatestatus patient)
        {
            Common.WriteLog($"EditStatus started | PatientId={patient.patient_id}", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@PATIENT_ID",patient.patient_id),
                    new SqlParameter("@STATUS",patient.status),
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@MODIFIED_BY",userId)

                };
                DataSet ds = _db.GetDataSet("USP_PATIENT_VISITED", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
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
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Error in editing Patient" });
        }

        [HttpGet("patientCount")]
        public IActionResult totalPatientCount([FromQuery] int status_id)
        {
            Common.WriteLog($"PatientCount started | StatusId={status_id}", this, _env);

            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            Console.WriteLine(status_id);
            try
            {
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@USER_ID",userId),
                    new SqlParameter("@STATUS_ID",status_id)
                };
                DataSet ds = _db.GetDataSet("USP_PATIENT_COUNT", CommandType.StoredProcedure, sp);
                int patient_count = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    patient_count = Convert.ToInt32(ds.Tables[0].Rows[0]["PATIENT_COUNT"]);
                }


                return Ok(patient_count);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Failed to fetch patient count" });
        }
    }
}
