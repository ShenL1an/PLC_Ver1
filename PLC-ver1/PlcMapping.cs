using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PLC_ver1
{
    public class CarConfig
    {
        public string aisleAddress_Out { get; set; } = "";
        public string bayAddress_Out { get; set; } = "";
        public string levelAddress_Out { get; set; } = "";

        public string aisleAddress_In { get; set; } = "";
        public string bayAddress_In { get; set; } = "";
        public string levelAddress_In { get; set; } = "";

        public string lastAisleAddress_Out { get; set; } = "";
        public string lastBayAddress_Out { get; set; } = "";
        public string lastLevelAddress_Out { get; set; } = "";

        public string havePlate { get; set; } = "";
        public string carWorking { get; set; } = "";
        public string carArrive { get; set; } = "";
        public string carActive { get; set; } = "";
      
    }

    public class SuckerConfig
    {
        public string oneToTwo { get; } = "M1003";
        public string twoToOne { get; } = "M1004";
        public string oneToThree { get; } = "M1410";
        public string twoToThree { get; } = "M1411";
        public string suckerReady { get; } = "M4010";
        public string finishOnce { get; } = "M4003";
    }

    public static class MappingManager
    {
        public static readonly Dictionary<string, CarConfig> carConfigs = new()
        {
        { "car1", new CarConfig
            {
            aisleAddress_Out = "D3011", bayAddress_Out = "D3012", levelAddress_Out = "D3013",
            aisleAddress_In = "D3015", bayAddress_In = "D3016", levelAddress_In = "D3017",
            lastAisleAddress_Out = "D3031", lastBayAddress_Out = "D3032", lastLevelAddress_Out = "D3033",
            havePlate = "M4004", carWorking = "M301", carArrive = "M4001", carActive = "M1011"
        }},
        { "car2", new CarConfig {
            aisleAddress_Out = "D3021", bayAddress_Out = "D3022", levelAddress_Out = "D3023",
            aisleAddress_In = "D3025", bayAddress_In = "D3026", levelAddress_In = "D3027",
            lastAisleAddress_Out = "D3041", lastBayAddress_Out = "D3042", lastLevelAddress_Out = "D3043",
            havePlate = "M4005", carWorking = "M601", carArrive = "M4002", carActive = "M1012"
        }},
        { "car3", new CarConfig{}

        },
    };
        public static readonly SuckerConfig suckerConfig = new SuckerConfig();
    }
}
