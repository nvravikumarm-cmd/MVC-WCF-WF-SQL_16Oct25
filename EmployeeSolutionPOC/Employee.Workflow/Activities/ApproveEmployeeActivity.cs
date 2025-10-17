using Employee.Workflow;
using System.Activities;
using Employee.Models;
public sealed class ApproveEmployeeActivity : CodeActivity
{
    public InArgument<EmployeeDto> Employee { get; set; }
    protected override void Execute(CodeActivityContext context)
    {
        var emp = Employee.Get(context);
        // Approval logic, update DB via SP
    }
}