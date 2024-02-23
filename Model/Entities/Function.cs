using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Function
    {
        public int FunctionNo { get; set; }

        public string Description { get; set; }

        public string Enabled { get; set; }

        public int DepartmentNo { get; set; }

        public string ClockList { get; set; }

        public string UpdateList { get; set; }

        public int FKeyNo { get; set; }

        public string PaidTime { get; set; }

        public string GLCODE { get; set; }

        public string PayCode { get; set; }

        public decimal PayRate { get; set; }
    }
}