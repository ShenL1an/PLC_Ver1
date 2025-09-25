using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLC_ver1
{
    public class TaskInfo
    {
        public string compid { get; set; }
        public string siteid { get; set; }
        public string wcstono { get; set; }
        public int wcstosno { get; set; }
        public long autono { get; set; }
        public string invmno { get; set; }
        public int? invsno { get; set; }
        public int? allseq { get; set; }
        public string materid { get; set; }
        public string matername { get; set; }
        public string whid { get; set; }
        public string whname { get; set; }
        public string sgid { get; set; }
        public string sgname { get; set; }
        public string whidin { get; set; }
        public string whnamein { get; set; }
        public string sgidin { get; set; }
        public string sgnamein { get; set; }
        public decimal qty { get; set; } = 0m;
        public decimal alrqty { get; set; } = 0m;
        public string agvid { get; set; }
        public DateTime? starttime { get; set; }
        public DateTime? endtime { get; set; }
        public int? aisleno { get; set; } = 0;
        public int? bayno { get; set; } = 0;
        public int? levelno { get; set; } = 0;
        public int? movetype { get; set; }
        public string asrstype { get; set; }
        public string dstatus { get; set; }
        public string PLCstatus { get; set; }
        public string memo { get; set; }
        public string PLCthickness { get; set; }
        public string PLCPlate { get; set; }
        public string PLCmemo { get; set; }
        public string PLCstart { get; set; }
        public string createuser { get; set; }
        public DateTime? createdate { get; set; } = DateTime.Now;
        public string modifyuser { get; set; }
        public DateTime? modifydate { get; set; } = DateTime.Now;
        public string agvidin { get; set; }
        public string mwhid { get; set; }
        public string mwhname { get; set; }
        public string msgid { get; set; }
        public string msgname { get; set; }
        public int? maisleno { get; set; } = 0;
        public int? mbayno { get; set; } = 0;
        public int? mlevelno { get; set; } = 0;
        public string taskno { get; set; }
        public int? totalqty { get; set; }
        public int? alrtotalqty { get; set; }
        public string mPLCthickness { get; set; }
        public string mPLCPlate { get; set; }
    }
}
