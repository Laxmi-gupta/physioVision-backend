using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using PhysioVisionAPI.Services;
using StackExchange.Redis;
using System.Data;

namespace PhysioVisionAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AddUserController : ControllerBase
    {
        private readonly PhysioDbContext _db;
        private readonly IWebHostEnvironment _env;
        private readonly EmailService _emailService;
        SqlParameter[] sp;
        public AddUserController(PhysioDbContext db, IWebHostEnvironment env,EmailService emailService)
        {
            _db = db;
            _env = env;
            _emailService = emailService;
        }

        [HttpGet("addUser")]

        public IActionResult AddUser()

        {
            Common.WriteLog("AddUser API started", this, _env);
            try
            {

                DataSet ds = _db.GetDataSet("select * from PHY_ROLE_MASTER;", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Common.WriteLog("Roles fetched successfully", this, _env);

                    var roleList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                ROLE_ID = r.Field<int>("ROLE_ID"),
                                ROLE_NAME = r.Field<string>("ROLE_NAME")
                            })
                            .ToList();

                    return Ok(new { success = true, data = roleList });

                }
                Common.WriteLog("Role dropdown empty", this, _env);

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
            Common.WriteLog("GetOpdList API started", this, _env);
            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                DataSet ds = _db.GetDataSet($"SELECT OPD_ID, OPD_NAME FROM PHY_OPD_MASTER WHERE COMPANY_ID={companyId} AND OPD_STATUS=1", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Common.WriteLog($"OPD list fetched for CompanyId={companyId}", this, _env);
                    var opdList = ds.Tables[0].AsEnumerable().Select(row => new
                    {
                        OpdId = row.Field<int>("OPD_ID"),
                        OpdName = row.Field<string>("OPD_NAME"),
                    }).ToList();
                    return Ok(opdList);
                }
                Common.WriteLog("No OPD records found", this, _env);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Error in fetching opd list" });

        }

        [HttpPost("AddNewUser")]
        public IActionResult AddNewUser(CreateRecordRequest user)
            {
            Common.WriteLog($"AddNewUser started | Email={user.Email}", this, _env);

            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                new SqlParameter("@COMPANY_ID",companyId),
                new SqlParameter("@FULLNAME", user.UserName),
                new SqlParameter("@EMAIL", user.Email),
                new SqlParameter("@MOBILE_NO", user.Contact),
                new SqlParameter("@AGE", user.age),
                new SqlParameter("@GENDER", user.gender),
                new SqlParameter("@DESIGNATION_ID", user.desgination),
                new SqlParameter("@OPD_ID",user.opd),
                new SqlParameter("@CREATED_BY",userId),
                new SqlParameter("@MODIFIED_BY",userId),
                };

                DataSet ds = _db.GetDataSet("USP_SAVE_USER_DETAILS", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {

                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = ds.Tables[0].Rows[0]["MSG"].ToString();
                    Common.WriteLog($"AddNewUser result | FLAG={flag} | MSG={message}", this, _env);

                    if (flag == 1)
                    {
                        string email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                        string name = ds.Tables[0].Rows[0]["FULLNAME"].ToString();
                        string role = ds.Tables[0].Rows[0]["ROLE_NAME"].ToString();
                        int roleId = Convert.ToInt32(ds.Tables[0].Rows[0]["ROLE_ID"].ToString());
                        if (roleId == 3)
                        {
                            string opdName = ds.Tables[0].Rows[0]["OPD_NAME"].ToString();
                            string opdId = ds.Tables[0].Rows[0]["OPD_ID"].ToString();

                            _emailService.SendEmail(email, "Doctor Account Created - Physio", EmailTemplates.DoctorAssigned(name, opdName, opdId));
                        }
                        else
                        {
                            _emailService.SendEmail(email, "Role Assigned", EmailTemplates.RoleAssigned(name, role));
                        }
                        return Ok(new { success = true, message = message });
                    }
                    else
                    {
                        return Ok(new { success = false, message = message });

                    }

                }
               
                return BadRequest(new { message = "add user failed. No data returned." });
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return StatusCode(500, new { success = false, message = "Unhandled execution path" });
        }


        [HttpGet("userList")]
        public IActionResult GetRegIds()
        {
            Common.WriteLog("GetUsers API started", this, _env);

            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                DataSet ds = _db.GetDataSet($"SELECT * FROM PHY_USER_MASTER WHERE COMPANY_ID={companyId} AND USER_STATUS=1 AND ROLE_ID!=0", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    Common.WriteLog("User list fetched successfully", this, _env);
                    var patientList = ds.Tables[0].AsEnumerable()
                            .Select(r => new
                            {
                                user_id = r["USER_ID"].ToString(),
                                UserName = r["FULLNAME"].ToString(),
                                age = r["AGE"].ToString(),
                                gender = r["GENDER"].ToString(),
                                Contact = r["CONTACT_NO"].ToString(),
                                Email = r["EMAIL"].ToString(),
                                designation = r["ROLE_ID"].ToString(),
                                opd = r["OPD_ID"].ToString()

                            })
                            .ToList();

                    return Ok(patientList);

                }
                Common.WriteLog("No users found", this, _env);
                return BadRequest(new { message = "dropdown is empty" });
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
                return StatusCode(500, new { message = "Internal server error", Error = ex.Message });
            }
        }

        [HttpPut("editUser")]

        public ActionResult editUser([FromBody] editUserDetails patient)
        {
            Common.WriteLog($"EditUser started", this, _env);
            try
            {
                var companyId = User.FindFirst("CompanyId")?.Value;
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",companyId),
                    new SqlParameter("@USER_ID",patient.user_id),
                    new SqlParameter("@FULLNAME",patient.UserName),
                    new SqlParameter("@AGE",patient.age),
                    new SqlParameter ("@GENDER",patient.gender),
                    new SqlParameter("@EMAIL",patient.Email),
                    new SqlParameter("@CONTACT_NO",patient.Contact),
                    new SqlParameter("@OPD_ID",patient.opd),
                    new SqlParameter("@ROLE_ID",patient.roleId),
                    new SqlParameter("@MODIFIED_BY",userId)
                };
                DataSet ds = _db.GetDataSet("USP_EDIT_USER", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string msg = ds.Tables[0].Rows[0]["MSG"].ToString();
                    Common.WriteLog($"EditUser result | FLAG={flag} | MSG={msg}", this, _env);


                    if (flag == 1)
                    {
                        return Ok(new { success = true, message = msg });
                    }
                    else
                    {
                        return Ok(new { success = false, message = msg });
                    }
                }
                Common.WriteLog("EditUser failed | No data returned from SP", this, _env);
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Error in updating Patient" });
        }


        [HttpPut("deleteUser")]
        public ActionResult DeleteUser([FromBody] deleteUserDetails user)
        {
             Common.WriteLog($"DeleteUser started | UserId={user.user_id}", this, _env);

            try
            {
                var companyIdClaims = User.FindFirst("CompanyId")?.Value;
                int companyId = Convert.ToInt32(companyIdClaims);
                var userIdClaims = User.FindFirst("UserId")?.Value;
                int userId = Convert.ToInt32(userIdClaims);
                sp = new SqlParameter[]
                {
                    new SqlParameter("@USER_ID",user.user_id),
                     new SqlParameter("@COMPANY_ID", companyId),
                    new SqlParameter("@MODIFIED_BY", userId)
                };

                DataSet ds = _db.GetDataSet("USP_DELETE_USER", CommandType.StoredProcedure, sp);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message = (string)ds.Tables[0].Rows[0]["MSG"];
                    Common.WriteLog($"DeleteUser result | FLAG={flag} | MSG={message}", this, _env);

                    if (flag == 1)
                        return Ok(new { success = true, message = message });
                    else
                        return Ok(new { success = false, message = message });
                }
            }
            catch (Exception ex)
            {
                Common.WriteLog(ex.ToString(), this, _env);
            }
            return Ok(new { success = false, message = "Error in deleting USER" });
        }



    }
}
