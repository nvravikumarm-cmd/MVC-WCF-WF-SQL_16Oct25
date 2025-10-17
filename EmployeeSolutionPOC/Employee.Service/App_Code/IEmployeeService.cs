using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Employee.Models;

// NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IEmployeeService" in both code and config file together.
[ServiceContract]
public interface IEmployeeService
{
    [OperationContract]
    void DoWork();
    [OperationContract]
    bool RegisterEmployee(EmployeeDto employee);

    [OperationContract]
    EmployeeDto Login(string email, string password, string captcha);

    [OperationContract]
    List<EmployeeDto> GetAllEmployees();
}
