using System;
using System.Activities;
//using Employee.Service.Models;
using Employee.Models;

namespace Employee.Workflow
{
    public class EmployeeApprovalWorkflow
    {
        public static void Start(EmployeeDto employee)
        {
            var workflow = new WorkflowInvoker(new ApproveEmployeeActivity
            {
                Employee = new InArgument<EmployeeDto>(employee)
            });
            workflow.Invoke();
        }
    }
}