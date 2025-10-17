using System;
using System.Runtime.Serialization;

namespace Employee.Models
{
    [DataContract]
    public class EmployeeDto
    {
        [DataMember]
        public string Name { get; set; }
        [DataMember]
        public string Email { get; set; }
        [DataMember]
        public string Gender { get; set; }
        [DataMember]
        public DateTime DOB { get; set; }
        [DataMember]
        public string Role { get; set; }
        [DataMember]
        public string Status { get; set; }
    }
}
