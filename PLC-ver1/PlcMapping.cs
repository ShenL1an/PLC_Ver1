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

        public string aisleAddress_In_W { get; set; } = "";
        public string bayAddress_In_W { get; set; } = "";
        public string levelAddress_In_W { get; set; } = "";

        public string aisleAddress_In_R { get; set; } = "";
        public string bayAddress_In_R { get; set; } = "";
        public string levelAddress_In_R { get; set; } = "";

        public string lastAisleAddress_Out { get; set; } = "";
        public string lastBayAddress_Out { get; set; } = "";
        public string lastLevelAddress_Out { get; set; } = "";

        public string havePlate { get; set; } = "";
        public string carWorking { get; set; } = "";
        public string carArriveBack { get; set; } = "";
        public string carArriveMid { get; set; } = "";
        public string carArriveFront { get; set; } = "";
        public string carActive { get; set; } = "";

        public string moveToBack { get; set; } = "";
        public string moveToMiddle { get; set; } = "";
      
    }

    public class SuckerConfig
    {
        public string oneToTwo { get; } = "M1003";
        public string twoToOne { get; } = "M1004";
        public string oneToThree { get; } = "M1410";
        public string twoToThree { get; } = "M1411";
        public string suckerReady { get; } = "M4010";
        public string finishOnce { get; } = "M4003";
        public string isWorking { get; } = "M4024";
    }

    public static class MappingManager
    {
        public static readonly Dictionary<string, CarConfig> carConfigs = new()
        {
        { "car1", new CarConfig
            {
            aisleAddress_Out = "D3011", bayAddress_Out = "D3012", levelAddress_Out = "D3013",
            aisleAddress_In_W = "D3015", bayAddress_In_W = "D3016", levelAddress_In_W = "D3017",
            aisleAddress_In_R = "D3055", bayAddress_In_R = "D3056", levelAddress_In_R = "D3057",
            lastAisleAddress_Out = "D3031", lastBayAddress_Out = "D3032", lastLevelAddress_Out = "D3033",
            havePlate = "M4004", carWorking = "M4022", carArriveMid = "M4001", carArriveBack = "M4018", carArriveFront = "M4020", carActive = "M1011",
            moveToMiddle = "M4014", moveToBack = "M4016"
        }},
        { "car2", new CarConfig {
            aisleAddress_Out = "D3021", bayAddress_Out = "D3022", levelAddress_Out = "D3023",
            aisleAddress_In_W = "D3025", bayAddress_In_W = "D3026", levelAddress_In_W = "D3027",
            aisleAddress_In_R = "D3065", bayAddress_In_R = "D3066", levelAddress_In_R = "D3067",
            lastAisleAddress_Out = "D3041", lastBayAddress_Out = "D3042", lastLevelAddress_Out = "D3043",
            havePlate = "M4005", carWorking = "M4023", carArriveMid = "M4002", carArriveBack = "M4019", carArriveFront = "M4021", carActive = "M1012",
            moveToMiddle = "M4015", moveToBack = "M4017"            
        }},
        { "car3", new CarConfig{}

        },
    };
        public static readonly SuckerConfig suckerConfig = new SuckerConfig();
    }
}
