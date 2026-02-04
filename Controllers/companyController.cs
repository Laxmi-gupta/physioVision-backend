using Microsoft.AspNetCore.Mvc;
using PhysioVisionAPI.Models;
using Microsoft.Data.SqlClient;
using System.Data;
using PhysioVisionAPI.Helpers;
using Microsoft.AspNetCore.Authorization;
using Azure.Core;
namespace PhysioVisionAPI.Controllers
{
   
    [ApiController]
    [Route("api/[controller]")]  // https:/localhost:345/api/company
    public class companyController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly PhysioDbContext _db;
        SqlParameter[] sp;

        public companyController(PhysioDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        [HttpGet]
        public IActionResult showCompany()
        {
            try
            {
                DataSet ds = _db.GetDataSet("SELECT * FROM PHY_COMPANY_MASTER WHERE RECORD_STATUS=1", CommandType.Text, null);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    var companies = ds.Tables[0].AsEnumerable()
                        .Select(row => new {
                            company_id = row.Field<int>("COMPANY_ID"),
                            company_name = row.Field<string>("COMPANY_NAME"),
                            company_address = row.Field<string>("COMPANY_ADDRESS"),
                            company_email = row.Field<string>("COMPANY_EMAIL"),
                            company_contact = row.Field<string>("COMPANY_CONTACT"),
                            company_state = row.Field<string>("COMPANY_STATE"),
                            company_city = row.Field<string>("COMPANY_CITY"),
                            company_pincode = row.Field<string>("COMPANY_PINCODE")

                        }).ToList();
                    Console.WriteLine(companies);
                    return Ok(companies);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return Ok(null);
        }


        [HttpPost]
        public IActionResult AddCompany([FromBody] CompanyMaster company)
        {
            try
            {
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_NAME", company.company_name),
                    new SqlParameter("@COMPANY_EMAIL", company.company_email),
                    new SqlParameter("@COMPANY_CONTACT", company.company_contact),
                    new SqlParameter("@COMPANY_ADDRESS", company.company_address),
                    new SqlParameter("@COMPANY_PINCODE", company.company_pincode),
                    new SqlParameter("@COMPANY_STATE", company.company_state),
                    new SqlParameter("@COMPANY_CITY", company.company_city),
                    new SqlParameter("@ADMIN_NAME", company.admin_name),
                    new SqlParameter("@ADMIN_EMAIL", company.admin_email),
                    new SqlParameter("@ADMIN_CONTACTNO",company.admin_contactNo),
                    new SqlParameter("@CREATED_BY", 1),
                    new SqlParameter("@MODIFIED_BY", 1)
                };
                DataSet ds = _db.GetDataSet("USP_SAVE_COMPANY_DETAILS", CommandType.StoredProcedure, sp);
                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string? msg = ds.Tables[0].Rows[0]["MSG"].ToString();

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
                Console.WriteLine(ex.Message);
            }
            return Ok(new { success = false, message = "Error in saving company" });
        }

        [HttpPut("editCompany")]
        public ActionResult EditCompany([FromBody] updateCompany company)
        {
            try
             {
                sp = new SqlParameter[]
                {
                    new SqlParameter("@COMPANY_ID",company.company_id),
                    new SqlParameter("@COMPANY_NAME",company.company_name),
                    new SqlParameter("@COMPANY_EMAIL",company.company_email),
                    new SqlParameter("@COMPANY_ADDRESS",company.company_address),
                    new SqlParameter("@COMPANY_CONTACT",company.company_contact),
                    new SqlParameter("@COMPANY_PINCODE",company.company_pincode),
                    new SqlParameter("@COMPANY_STATE",company.company_state),
                    new SqlParameter("@COMPANY_CITY",company.company_city),
                    new SqlParameter("@MODIFIED_BY",company.modified_by)
                };
                 DataSet ds = _db.GetDataSet("USP_UPDATE_COMPANY_DETAILS", CommandType.StoredProcedure, sp);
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
                Common.WriteLog(ex.Message, this,_env);
            }
            return Ok(new { success = false, message = "Error in editing company" });
        }

        [HttpPut("deleteCompany")]
        public ActionResult DeleteCompany([FromBody] deleteCompany company)
        {
            try
            {
                sp = new SqlParameter[]
                {
            new SqlParameter("@COMPANY_ID", company.company_id),
            new SqlParameter("@MODIFIED_BY", company.modified_by)
                };

                DataSet ds = _db.GetDataSet("USP_DELETE_COMPANY", CommandType.StoredProcedure, sp);

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    int flag = Convert.ToInt32(ds.Tables[0].Rows[0]["FLAG"]);
                    string message =(string)ds.Tables[0].Rows[0]["MSG"];

                    if (flag == 1)
                        return Ok(new { success = true, message = message });
                    else
                        return Ok(new { success = false, message = message });
                }        
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return Ok(new { success = false, message = "Error in deleting company" });
        }
    }





}
