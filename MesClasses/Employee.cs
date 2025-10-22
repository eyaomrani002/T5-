using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace MesClasses
{
    public class Employee
    {
        
        public int EmployeeId { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MinLength(2)]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string? Phone { get; set; }
        public DateTime DateOfBrith { get; set; }

        public Gender Gender { get; set; }

        public string? PhotoPath { get; set; }  // Ajouter ? pour la rendre nullable


        public int DepartmentId { get; set; }

        // Navigation property must be nullable so posting only DepartmentId won't fail model validation
       
        public Department? Department { get; set; }
    }

}