using Volo.Abp.Settings;

namespace SmartTravel.Settings;

public class SmartTravelSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        //Define your own settings here. Example:
        //context.Add(new SettingDefinition(SmartTravelSettings.MySetting1));
    }
}
