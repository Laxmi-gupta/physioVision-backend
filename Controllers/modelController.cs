using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class modelController : ControllerBase
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;
        public modelController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpPost("saveBodyDetails")]
        public IActionResult saveBodyPartName([FromBody] modelMaster body)
        {
            Common.WriteLog($"saveBodyPartName started | Part={body?.name}", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",Convert.ToInt32(companyId)),
                    new SqlParameter("@PART_NAME",body.name),
                    new SqlParameter("@X_CORD",body.x),
                    new SqlParameter("@Y_CORD",body.y),
                    new SqlParameter("@Z_CORD",body.z),
                    new SqlParameter("@CREATED_BY",userId),
                    new SqlParameter("@MODIFIED_BY",userId),

                };
                DataSet ds = _db.GetDataSet("USP_SAVE_BODY_DETAILS", CommandType.StoredProcedure, sp);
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
                        return Ok(new { success = false, message = "Error in saving body details" });
                    }

                }

                return Ok(new { message = "Error in saving body details" });
            }
            catch (Exception ex)
            {
                Common.WriteLog($"saveBodyPartName exception: {ex}", this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });

            }
        }

        [HttpGet("fetchName")]
        public IActionResult fetchBodyPartName()
          {
            Common.WriteLog("fetchBodyPartName started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var ds = _db.GetDataSet($"SELECT PART_ID, PART_NAME, X_CORD,Y_CORD,Z_CORD FROM PHY_BODY_PARTS_NAME WHERE COMPANY_ID={Convert.ToInt32(companyId)} AND STATUS=1",CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var bodyPartList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                body_partId = r.Field<int>("PART_ID"),
                                body_partName = r.Field<string>("PART_NAME"),
                                x_cord = r.Field<double>("X_CORD"),
                                y_cord = r.Field<double>("Y_CORD"),
                                z_cord = r.Field<double>("Z_CORD")
                            })  
                            .ToList();

                    return Ok(new { success = true, data = bodyPartList });

                }

                return Ok(new { message = "No body parts found" });
            }
            catch (Exception ex)
            {
                Common.WriteLog($"fetchBodyPartName exception: {ex}", this, _env);
                return StatusCode(500, new { message = "Internal server error: fetchName()", Error = ex.Message });
            }
        }


        [HttpPost("saveDiagnosis")]
        public IActionResult saveBodyDiagnosis([FromBody] diagnosisMaster diagnosis)
        {
            Common.WriteLog($"saveBodyDiagnosis started | PatientId={diagnosis.patientId}", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
            new SqlParameter("@COMPANY_ID",companyId),
            new SqlParameter("@BODY_PARTID", diagnosis.body_partId),
            new SqlParameter("@PATIENT_ID",diagnosis.patientId),
            new SqlParameter("@DIAGNOSIS",diagnosis.diagnosis),
            new SqlParameter("@PRESCRIPTION",diagnosis.prescription),
            new SqlParameter("@DOCTOR_ID", userId),
            new SqlParameter("@CREATED_BY",userId),
            new SqlParameter("@MODIFIED_BY",userId),

                };
                DataSet ds = _db.GetDataSet("USP_SAVE_DIAGNOSIS", CommandType.StoredProcedure, sp);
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

                return Ok(new { message = "Diagnosis failed." });
            }
            catch (Exception ex)
            {
                Common.WriteLog($"saveBodyDiagnosis exception: {ex}", this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });

            }

        }

        [HttpGet("bodyPart")]
        public IActionResult GetBodyPart()
        {
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);

                DataSet ds = _db.GetDataSet($"SELECT PART_ID,PART_NAME FROM PHY_BODY_PARTS_NAME WHERE COMPANY_ID={companyId}", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var patientList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                partId = r["PART_ID"].ToString(),
                                partName = r["PART_NAME"].ToString(),
                            })
                            .ToList();

                    return Ok(patientList);

                }

                return BadRequest(new { message = "BODY PART MISSING" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpGet("getDiagnosis/{patientId}")]
        public IActionResult showDiagnosis(string patientId)
        {
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);

                sp = new SqlParameter[]
                {
            new SqlParameter("@COMPANY_ID",companyId),
            new SqlParameter("@PATIENT_ID", patientId)
                };
                DataSet ds = _db.GetDataSet("USP_GET_DIAGNOSIS_DETAILS", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var allDianosis = ds.Tables[0].AsEnumerable()
                        .Select(row => new {
                            diagnosis_id = row.Field<int>("DIAGNOSIS_ID"),
                            patient_id = row.Field<string>("PATIENT_ID"),
                            patient_name = row.Field<string>("PATIENT_NAME"),
                            body_part_name = row.Field<string>("PART_NAME"),
                            diagnosis = row.Field<string>("DIAGNOSIS_DESC"),
                            prescription = row.Field<string>("PRESCRIPTION"),
                            doctor_name = row.Field<string>("FULLNAME"),
                            date = row.Field<string>("CREATED_ON")

                        }).ToList();
                    return Ok(allDianosis);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("showDiagnosis() error ", ex.ToString());
            }

            return Ok(new { success = false, message = "Error in show diagnosis details" });
        }

        [HttpPut("editTreatment")]
        public IActionResult editTreatment([FromBody] editTreatmentRow patient)
        {
            Common.WriteLog($"editTreatment started | DiagnosisId={patient.diagnosis_id}", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                    {
          new SqlParameter("@DIAGNOSIS_ID",patient.diagnosis_id),
          new SqlParameter("@DIAGNOSIS",patient.diagnosis),
          new SqlParameter("@PRESCRIPTION",patient.prescription),
          new SqlParameter("@COMPANY_ID",companyId),
          new SqlParameter("@MODIFIED_BY", userId)  
                   };   
                DataSet ds = _db.GetDataSet("USP_EDIT_TREATMENT", CommandType.StoredProcedure, sp);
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
                Common.WriteLog($"editTreatment exception: {ex}", this, _env);
            }
            return Ok(new { success = false, message = "editTreatment failed" });
        }

        [HttpPost("deleteTreatment/{diagnosisId}")]
        public ActionResult DeleteDiagnosis(int diagnosisId)
        {
            Common.WriteLog($"DeleteDiagnosis started | DiagnosisId={diagnosisId}", this, _env);

            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            try
            {
                sp = new SqlParameter[]
                {
             new SqlParameter("@COMPANY_ID", companyId),
             new SqlParameter("@MODIFIED_BY", userId),
             new SqlParameter("@DIAGNOSIS_ID", diagnosisId),
                };

                DataSet ds = _db.GetDataSet("USP_DELETE_DIAGNOSIS", CommandType.StoredProcedure, sp);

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
                Common.WriteLog($"DeleteDiagnosis exception: {ex}", this, _env);
            }
            return Ok(new { success = false, message = "Error in deleting DIAGNOSIS details" });
        }

    }


}
