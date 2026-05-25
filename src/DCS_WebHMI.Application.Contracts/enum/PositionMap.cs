using System.Collections.Generic;
using System.Linq;
namespace DCS_WebHMI.Application.Contracts.Shared.Mapping
{
    public static class PositionMapping
    {

        private static readonly Dictionary<string, int> PositionDictionary = new()
    {

        { "all",0 },
        { "decoiler", 1000 },
        { "welder", 1100 },
        { "entryLooper", 1200 },
        { "tensionLeveller", 1300 },
        { "plSection", 1600 },
        { "rinsingSection", 1700 },
        { "exitLooper", 1720 },
        { "sideTrimmer", 1800 },
        { "coupLooper", 2100 },
        { "infrontStand1", 3000 },
        { "mill", 3110 },
        { "Stand1", 3200 },
        { "betwS1S2", 3220 },
        { "stand2", 3300 },
        { "betwS2S3", 3320 },
        { "Stand3", 3400 },
        { "betwS3S4", 3420 },
        { "stand4", 3500 },
        { "betwS4S5", 3520 },
        { "stand5", 3600 },
        { "betwS5S6", 3620 },
        { "stand6", 3700 },
        { "flatnessS6", 3710 },
        { "exitStand6", 3720 },
        { "coiler", 4000 },
        { "weighing", 4100 }
    };

        /// <summary>
        /// 获取所有文字串列表（按数字排序）
        /// </summary>
        public static List<string> GetAllPositionNames()
        {
            return PositionDictionary
                .OrderBy(kv => kv.Value)
                .Select(kv => kv.Key)
                .ToList();
        }

        /// <summary>
        /// 根据文字获取对应的数字
        /// </summary>
        public static int? GetCodeByName(string name)
        {
            return PositionDictionary.TryGetValue(name, out var code) ? code : null;
        }

        /// <summary>
        /// 根据数字获取对应的文字
        /// </summary>
        public static string GetNameByCode(int code)
        {
            return PositionDictionary.FirstOrDefault(kv => kv.Value == code).Key;
        }
    }

    public class PositionOptionDto
    {
        public string Name { get; set; }
        public int Code { get; set; }
    }

    public class QueryByPositionRequestDto
    {
        public string ProcessName { get; set; }
    }
}