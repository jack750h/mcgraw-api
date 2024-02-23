using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Trans
    {
        public int CardNo { get; set; }

        public int Date { get; set; }

        public int Time { get; set; }

        public string Status { get; set; }

        public int State { get; set; }

        public string Msg { get; set; }

        public string EmplNo { get; set; }

        public string ScanID { get; set; }

        public int PayWeek { get; set; }

        public string DeviceIP { get; set; }
    }
}
