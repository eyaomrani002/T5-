using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MesClasses
{
    public class Department
    {
        [Key]
        public int DepartmentId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        // ✅ Initialisation pour éviter les erreurs de validation
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
