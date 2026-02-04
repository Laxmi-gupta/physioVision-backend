using Microsoft.Data.SqlClient;
using System.Data;

namespace PhysioVisionAPI.Helpers
{
    public class PhysioDbContext
    {
        private readonly string constr = String.Empty;
        public PhysioDbContext(IConfiguration configuration)
        {
            constr = configuration.GetConnectionString("conn");
        }

        public DataSet GetDataSet(string query, CommandType commandType, SqlParameter[] param)
        {
            DataSet ds = new DataSet();
            try
            {
                SqlConnection con = new SqlConnection(constr);
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.CommandType = commandType;
                    if (param != null && param.Length > 0)
                    {
                        foreach (SqlParameter p in param)
                        {
                            cmd.Parameters.AddWithValue(p.ParameterName, p.Value == null ? 0 : p.Value);
                        }
                    }
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(ds);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

            return ds;
        }
    }
}
