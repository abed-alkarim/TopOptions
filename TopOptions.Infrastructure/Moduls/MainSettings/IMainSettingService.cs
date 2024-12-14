

using System.Threading.Tasks;
using TopOptions.Models.DTOs.TopOptionSetting;
using TopOptions.Models.Enums;

namespace TopOptions.Infrastructure.Moduls.MainStatisticss
{
    public interface IMainStatisticsService
    {
        Task UpdateSettings(HomeSettingDto dto, string userId);
        Task<HomeSettingDto> GetHomeSettings();

        Task UpdateSettings(TOSettingDto dto, string userId);
        Task<TOSettingDto> GetSettings(SettingType type);
    }
}
