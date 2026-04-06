using SmartTravel.Localization;
using Volo.Abp.AspNetCore.Mvc;

namespace SmartTravel.Controllers;

/* Inherit your controllers from this class.
 */
public abstract class SmartTravelController : AbpControllerBase
{
    protected SmartTravelController()
    {
        LocalizationResource = typeof(SmartTravelResource);
    }
}
