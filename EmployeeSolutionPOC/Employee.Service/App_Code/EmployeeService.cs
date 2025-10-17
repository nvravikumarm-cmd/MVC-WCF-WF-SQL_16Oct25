using Employee.Models;
using Employee.Workflow;
using System;
using System.Activities;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
//using Employee.Service;
//using Employee.Workflow;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "EmployeeService" in code, svc and config file together.
public class EmployeeService : IEmployeeService
{
    public void DoWork()
    {
    }

    private string connStr = ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString;

    public bool RegisterEmployee(EmployeeDto employee)
    {
        using (var conn = new SqlConnection(connStr))
        {
            using (var cmd = new SqlCommand("usp_InsertEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@Gender", employee.Gender);
                cmd.Parameters.AddWithValue("@DOB", employee.DOB);
                cmd.Parameters.AddWithValue("@Role", employee.Role);
                cmd.Parameters.AddWithValue("@Status", "Pending");
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Start workflow for approval
        // Employee.Workflow.EmployeeApprovalWorkflow.Start(employee);
        var inputs = new Dictionary<string, object>
        {
            { "Employee", employee }
        };

        WorkflowInvoker.Invoke(new Employee.Workflow.ApproveEmployeeActivity(), inputs);
        //WorkflowInvoker.Invoke(new Employee.Workflow.ApproveEmployeeActivity(), new Dictionary<string, object> { { "employee", employee } });
        return true;
    }

    public EmployeeDto Login(string email, string password, string captcha)
    {
        // Add actual captcha validation here

        using (var conn = new SqlConnection(connStr))
        {
            using (var cmd = new SqlCommand("LoginEmployee", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new EmployeeDto
                        {
                            Name = reader["Name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            Role = reader["Role"].ToString(),
                            Status = reader["Status"].ToString()
                        };
                    }
                }
            }
        }
        return null;
    }

    public List<EmployeeDto> GetAllEmployees()
    {
        var list = new List<EmployeeDto>();
        using (var conn = new SqlConnection(connStr))
        {
            using (var cmd = new SqlCommand("GetAllEmployees", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new EmployeeDto
                        {
                            Name = reader["Name"].ToString(),
                            Email = reader["Email"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            DOB = Convert.ToDateTime(reader["DOB"]),
                            Role = reader["Role"].ToString(),
                            Status = reader["Status"].ToString()
                        });
                    }
                }
            }
        }
        return list;
    }
}
