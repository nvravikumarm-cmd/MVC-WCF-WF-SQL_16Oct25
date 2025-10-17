using System;
using System.Activities;
//using Employee.Service.Models;
using System.Configuration;
using System.Data.SqlClient;
using Employee.Models;
namespace Employee.Workflow
{
    public class ApproveEmployeeActivity : CodeActivity
    {
        public InArgument<EmployeeDto> Employee { get; set; }

        protected override void Execute(CodeActivityContext context)
        {
            var emp = Employee.Get(context);
            // Example business rule: approve if Role is Admin
            string newStatus = emp.Role == "Admin" ? "Approved" : "Pending";
            string connStr = ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString;
            using (var conn = new SqlConnection(connStr))
            {
                using (var cmd = new SqlCommand("usp_UpdateEmployeeStatus", conn))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Email", emp.Email);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}