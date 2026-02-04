using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using System.Data;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AdminDashboardController : Controller
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;

        public AdminDashboardController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }
        [HttpGet("PatientCount")]
        public IActionResult TotalPatientCount()
        {
            Common.WriteLog("TotalPatientCount started", this, _env);
            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            try
            {

                DataSet ds = _db.GetDataSet($"SELECT COUNT(REG_ID) AS PATIENT_COUNT  FROM PHY_PATIENT_REGISTER WHERE COMPANY_ID={companyId} AND (STATUS_ID=1 OR STATUS_ID=2)", CommandType.Text, null);
                int patient_count = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    patient_count = Convert.ToInt32(ds.Tables[0].Rows[0]["PATIENT_COUNT"]);
                }
                Common.WriteLog($"TotalPatientCount result = {patient_count}", this, _env);
                return Ok(patient_count);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);

            }
            return Ok(new { success = false, message = "Failed to fetch patient count" });
        }


        [HttpGet("TodayPatientCount")]
        public IActionResult TodayPatientCount()
        {
            Common.WriteLog("TodayPatientCount started", this, _env);

            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            try
            {

                DataSet ds = _db.GetDataSet($"SELECT COUNT(REG_ID) AS PATIENT_COUNT FROM PHY_PATIENT_REGISTER WHERE CAST(MODIFIED_ON AS DATE) = CAST(GETDATE() AS DATE) AND COMPANY_ID={companyId} AND STATUS_ID=1 AND  ATTENDANCE IS NULL", CommandType.Text, null);
                int patient_count = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    patient_count = Convert.ToInt32(ds.Tables[0].Rows[0]["PATIENT_COUNT"]);
                }
                Common.WriteLog($"TodayPatientCount result = {patient_count}", this, _env);
                return Ok(patient_count);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);

            }
            return Ok(new { success = false, message = "Failed to fetch patient count" });
        }

        [HttpGet("ActivePatientCount")]
        public IActionResult ActivePatientCount()
        {
            Common.WriteLog("ActivePatientCount started", this, _env);

            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            try
            {

                DataSet ds = _db.GetDataSet($"SELECT COUNT(REG_ID) AS PATIENT_COUNT FROM PHY_PATIENT_REGISTER WHERE CAST(MODIFIED_ON AS DATE) = CAST(GETDATE() AS DATE) AND COMPANY_ID=1 AND STATUS_ID=1 and ATTENDANCE=1 and OPD_ID IS NOT NULL;", CommandType.Text, null);
                int patient_count = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    patient_count = Convert.ToInt32(ds.Tables[0].Rows[0]["PATIENT_COUNT"]);
                }
                Common.WriteLog($"ActivePatientCount result = {patient_count}", this, _env);
                return Ok(patient_count);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                Console.WriteLine("patientPendingCount error", ex.ToString());

            }
            return Ok(new { success = false, message = "Failed to fetch patient count" });
        }

        [HttpGet("OpdAssignPatientCount")]
        public IActionResult OpdAssignPatientCount()
        {
            Common.WriteLog("OpdAssignPatientCount started", this, _env);
            var companyIdClaims = User.FindFirst("CompanyId")?.Value;
            int companyId = Convert.ToInt32(companyIdClaims);
            var userIdClaims = User.FindFirst("UserId")?.Value;
            int userId = Convert.ToInt32(userIdClaims);
            try
            {

                DataSet ds = _db.GetDataSet($"SELECT COUNT(REG_ID) AS PATIENT_COUNT FROM PHY_PATIENT_REGISTER WHERE CAST(MODIFIED_ON AS DATE) = CAST(GETDATE() AS DATE) AND COMPANY_ID=1 AND STATUS_ID=1 and OPD_ID IS  NULL;", CommandType.Text, null);
                int patient_count = 0;
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    patient_count = Convert.ToInt32(ds.Tables[0].Rows[0]["PATIENT_COUNT"]);
                }
                Common.WriteLog($"OpdAssignPatientCount result = {patient_count}", this, _env);
                return Ok(patient_count);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                Console.WriteLine("patientPendingCount error", ex.ToString());

            }
            return Ok(new { success = false, message = "Failed to fetch patient count" });
        }

    }
}