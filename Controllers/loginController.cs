using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using PhysioVisionAPI.Helpers;
using PhysioVisionAPI.Models;
using System.Data;
using PhysioVisionAPI.Services;
using System.Net.Mail;
using Microsoft.AspNetCore.Authorization;

namespace PhysioVisionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class loginController : ControllerBase
    {
        private readonly PhysioDbContext _db;
        private readonly OTP _otp;
        private readonly JwtService _jwt;
        private readonly EmailService _emailService;
        private readonly IWebHostEnvironment _env;
        SqlParameter[] sp;

        public loginController(PhysioDbContext db, OTP otp, JwtService jwt, EmailService emailService, IWebHostEnvironment env)
        {
            _db = db;
            _otp = otp;
            _jwt = jwt;
            _emailService = emailService;
            _env = env;
        }

        [HttpPost("send-otp")]
        public IActionResult SendOtp([FromBody] Login data)
        {
            try
            {
                if (!string.IsNullOrEmpty(data.username))
                {
                    sp = new SqlParameter[] {
                    new SqlParameter("@USERNAME", data.username)
                };
                    DataSet ds = _db.GetDataSet("USP_CHECK_LOGIN_DETAILS", CommandType.StoredProcedure, sp);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                        string msg = ds.Tables[0].Rows[0]["MSG"].ToString();
                        string email = ds.Tables[0].Rows[0]["EMAIL"].ToString();

                        if (flag == 1)
                        {
                            int otp = _otp.generateOtp(data.username);
                            Console.WriteLine(otp);
                            _emailService.SendEmail(data.username, "Physio Login OTP", EmailTemplates.LoginOtp(otp));
                        }
                        else
                        {
                            return Ok(new { success = false, message = msg });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }


            return Ok(new { success = true, message = "OTP send successfully" });
        }

        [HttpPost("verify-otp")]
        public IActionResult verifyOtp([FromBody] Verify data)
        {
            try
            {
                if (!string.IsNullOrEmpty(data.otp))
                {
                    sp = new SqlParameter[]
                    {
                    new SqlParameter("USERNAME",data.username)
                    };
                    DataSet ds = _db.GetDataSet("USP_CHECK_LOGIN_DETAILS", CommandType.StoredProcedure, sp);
                    if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                    {
                        int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                        string email = ds.Tables[0].Rows[0]["EMAIL"].ToString();
                        int roleId = Convert.ToInt32(ds.Tables[0].Rows[0]["ROLEID"]);
                        string name = ds.Tables[0].Rows[0]["NAME"].ToString();
                        int companyId = Convert.ToInt32(ds.Tables[0].Rows[0]["COMPANYID"]);
                        int userId = Convert.ToInt32(ds.Tables[0].Rows[0]["USERID"]);
                        if (flag == 1)
                        {
                            bool isValid = _otp.verifyOtp(data.username, data.otp);
                            if (isValid)
                            {
                                var token = _jwt.GenerateToken(data.username, roleId,companyId,userId, name, true);
                                Console.WriteLine(token);
                                return Ok(new { success = true, message = "Otp verified Successfully", token = token });
                            }
                            else
                            {
                                return Ok(new { success = false, message = "Invalid or expired OTP" });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return Ok(new { success = false, message = "Enter correct otp", token = "" });
        }

    }
}
