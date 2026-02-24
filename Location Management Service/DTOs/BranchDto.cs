using Location_Management_Service.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Location_Management_Service.DTOs
{
    public class BranchDto
    {
        

           
            public string Code { get; set; }

           
            public string Name { get; set; }

            public int CityId { get; set; }

            public string Address { get; set; }

            public string Contact { get; set; }

           
            public string Email { get; set; }

            public string BranchManager { get; set; }

        

    }
}
