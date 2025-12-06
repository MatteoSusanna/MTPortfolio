using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace AppSettingHelper
{
    public class AppSettingsHelper
    {
        private static IConfiguration GetConf(string settingsName) => new ConfigurationBuilder().AddJsonFile(settingsName, false, true).Build();
        public static string AppSettingsRead(string sectionKey, string settingsName = "appsettings.json") => GetConf(settingsName)[sectionKey] ?? "";
    }
}
