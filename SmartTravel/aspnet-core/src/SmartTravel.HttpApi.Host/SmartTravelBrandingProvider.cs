using Microsoft.Extensions.Localization;
using SmartTravel.Localization;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Ui.Branding;

namespace SmartTravel;

[Dependency(ReplaceServices = true)]
public class SmartTravelBrandingProvider : DefaultBrandingProvider
{
    private IStringLocalizer<SmartTravelResource> _localizer;

    public SmartTravelBrandingProvider(IStringLocalizer<SmartTravelResource> localizer)
    {
        _localizer = localizer;
    }

    public override string AppName => _localizer["AppName"];
}
