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
    public class PatientRegisterController : ControllerBase
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;
        public PatientRegisterController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost("register")]
        public IActionResult RegisterPatient([FromBody] Patient patient)

        {
            Common.WriteLog("RegisterPatient started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@PATIENT_NAME",patient.PatientName),
                    new SqlParameter("@AGE",patient.Age),
                    new SqlParameter("@GENDER",patient.Gender),
                    new SqlParameter("@MOBILE_NO",patient.MobileNo),
                    new SqlParameter("@EMAIL",patient.Email),
                    new SqlParameter("@REFERRED_BY",patient.RefferedBy),
                    new SqlParameter("@ADDRESS",patient.Address),
                    new SqlParameter("@CREATED_BY",userId),
                    new SqlParameter("@MODIFIED_BY",userId),

                };
                DataSet ds = _db.GetDataSet("USP_PHY_PATIENT_REGISTER", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {

                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = ds.Tables[0].Rows[0]["MSG"].ToString();
                    string registrationId = ds.Tables[0].Rows[0]["REG_ID"].ToString();

                    if (flag == 1)
                    {
                        return Ok(new { success = true, message = message, registrationId = registrationId });
                    }
                    else
                    {
                        return Ok(new { success = false, message = message });
                    }

                }

                return Ok(new { message = "Patient registration failed. No data returned." });
            }
            catch (Exception ex)
            {
                Common.WriteLog($"RegisterPatient exception: {ex.Message}", this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
                
            }
            
        }

        [HttpGet("patients")]
        public IActionResult GetRegIds()
        {
            Common.WriteLog("GetRegIds started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;

                DataSet ds = _db.GetDataSet($"SELECT * FROM PHY_PATIENT_REGISTER WHERE COMPANY_ID={companyId} AND (STATUS_ID=1 OR STATUS_ID=2) ORDER BY MODIFIED_ON DESC", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var patientList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                patient_id = r["REG_ID"].ToString(),
                                patientName = r["PATIENT_NAME"].ToString(),
                                age = r["AGE"].ToString(),
                                gender = r["GENDER"].ToString(),
                                mobile_no = r["MOBILE_NO"].ToString(),
                                email = r["EMAIL"].ToString(),
                                referred_by = r["REFERRED_BY"].ToString(),
                              
                            })
                            .ToList();

                    return Ok(patientList);

                }

                return BadRequest(new { message = "dropdown is empty" });
            }
            catch (Exception ex)
            {
                Common.WriteLog($"GetRegIds exception: {ex.Message}", this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpPut("editPatient")]

        public ActionResult editPatient([FromBody] editPatientDetails patient)
        {
            Common.WriteLog($"EditPatient started | PatientId={patient.patient_id}", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@PATIENT_ID",patient.patient_id),
                    new SqlParameter("@PATIENT_NAME",patient.patient_name),
                    new SqlParameter("@AGE",patient.age),
                    new SqlParameter ("@GENDER",patient.gender),
                    new SqlParameter("@REFFRED_BY",patient.reffered_by),
                    new SqlParameter("@MOBILE_NO",patient.mobile_no),
                    new SqlParameter("@ATTENDANCE",patient.attendance),
                    new SqlParameter("@MODIFIED_BY",userId)
                };
                DataSet ds = _db.GetDataSet("USP_CLERK_UPDATE_PATIENT", CommandType.StoredProcedure, sp);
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
                Common.WriteLog($"EditPatient exception: {ex.Message}", this, _env);
            }
            return Ok(new { success = false, message = "Error in updating Patient" });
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
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@PATIENT_ID", request.patientId),
                    new SqlParameter("@MODIFIED_BY",userId)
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
                Common.WriteLog($"DeletePatient exception: {ex.Message}", this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }


    }


}
