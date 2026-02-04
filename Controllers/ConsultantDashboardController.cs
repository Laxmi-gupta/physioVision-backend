using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using System.Data;
using PhysioVisionAPI.Models;
using Microsoft.AspNetCore.Authorization;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ConsultantDashboardController : ControllerBase
    {

        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;

        public ConsultantDashboardController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // GET: api/PatientRegister/regIds
        [HttpGet("regIds")]
        public IActionResult GetRegIds()
       {

            Common.WriteLog("GetRegIds started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                DataSet ds = _db.GetDataSet($"SELECT PATIENT_NAME,MODIFIED_ON,REG_ID FROM PHY_PATIENT_REGISTER WHERE CAST(MODIFIED_ON AS DATE) = CAST(GETDATE() AS DATE) AND COMPANY_ID={Convert.ToInt32(companyId)} AND STATUS_ID=1 ORDER BY MODIFIED_ON DESC", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var regList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                patient_id = r["REG_ID"].ToString(),
                                patientName = r["PATIENT_NAME"].ToString(),
                                time = Convert.ToDateTime(r["MODIFIED_ON"]).ToString("hh:mm tt")
                            })
                            .ToList();

                    return Ok(regList);

                }

                return BadRequest(new { message = "dropdown is empty" });
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpGet("getOpd")]
        public IActionResult getOpdList()
        {
            Common.WriteLog("GetOpdList started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                DataSet ds = _db.GetDataSet($"SELECT OPD_ID, OPD_NAME FROM PHY_OPD_MASTER WHERE COMPANY_ID={companyId} AND OPD_STATUS=1", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var opdList = ds.Tables[0].AsEnumerable().Select(row => new
                    {
                        OpdId = row.Field<int>("OPD_ID"),
                        OpdName = row.Field<string>("OPD_NAME"),
                    }).ToList();
                    return Ok(opdList);
                }
                //return BadRequest(new { message = "dropdown is empty" });
            }
            catch (Exception ex)
            {

                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Error in fetching opd list" });

        }

        [HttpPost("updatePatient")]
        public IActionResult UpdatePatient([FromBody] UpdateReagisterPatient patient)
        {
            Common.WriteLog($"UpdatePatient started | PatientId={patient.patient_id}", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
             new SqlParameter("@COMPANY_ID",companyId),
             new SqlParameter("@PATIENT_ID",patient.patient_id),
             new SqlParameter("@OPD_ID",patient.opd_id),
             new SqlParameter("@MODIFIED_BY",userId)
                };
                DataSet ds = _db.GetDataSet("USP_SET_PATIENT_OPD_ID", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {

                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = ds.Tables[0].Rows[0]["MSG"].ToString();


                    if (flag == 1)
                    {
                        return Ok(new { success = true, message = message });
                    }
                    else
                    {
                        return Ok(new { success = false, message = message });
                    }

                }

                return BadRequest(new { message = "Patient registration failed. No data returned." });
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpPut("editPatient")]
        public ActionResult editPatient([FromBody] PatientEdit patient)
        {
            Common.WriteLog($"EditPatient started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@PATIENT_ID",patient.patient_id),
                    new SqlParameter("@PATIENT_NAME",patient.patientName),
                    // new SqlParameter("@TIME",patient.time)
                    new SqlParameter("@TIME", SqlDbType.DateTime) { Value = Convert.ToDateTime(patient.time) },
                    new SqlParameter("@MODIFIED_BY",userId)

                };
                DataSet ds = _db.GetDataSet("USP_EDIT_PATIENT", CommandType.StoredProcedure, sp);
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

    [HttpPut("deletePatient")]
        public IActionResult DeletePatient([FromBody] DeletePatient request)
        {
            Common.WriteLog($"DeletePatient started | PatientId={request.patientId}", this, _env);

            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
            new SqlParameter("@COMPANY_ID", companyId),
            new SqlParameter("@PATIENT_ID", request.patientId),
            new SqlParameter("@MODIFIED_BY", userId)
                };

                DataSet ds = _db.GetDataSet("USP_DELETE_PATIENT", CommandType.StoredProcedure, sp);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = ds.Tables[0].Rows[0]["MSG"].ToString();

                    if (flag == 1)
                        return Ok(new { success = true, message = message });
                    else
                        return Ok(new { success = false, message = message });
                }

                return BadRequest(new { message = "No response from DB while deleting patient." });
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }
    }
}