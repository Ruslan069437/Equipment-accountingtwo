using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Equipment_accounting.DAL.Entities
{
    public class Equipment
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string SeriaNumber { get; set; }
        public string Status { get; set; }
        public virtual Employee EmployeeID { get; set; }
        public virtual EquipmentType Type { get; set; }
    }
}
