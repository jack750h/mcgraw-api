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
        public int TransID { get; set; }

        public int CardNo { get; set; }

        public int Date { get; set; }

        public int Time { get; set; }

        public string Status { get; set; }

        public string Msg { get; set; }

        public string DeviceIP { get; set; }

        public bool Sent { get; set; }
    }
}
