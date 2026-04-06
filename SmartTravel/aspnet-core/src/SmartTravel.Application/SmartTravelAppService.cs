using System;
using System.Collections.Generic;
using System.Text;
using SmartTravel.Localization;
using Volo.Abp.Application.Services;

namespace SmartTravel;

/* Inherit your application services from this class.
 */
public abstract class SmartTravelAppService : ApplicationService
{
    protected SmartTravelAppService()
    {
        LocalizationResource = typeof(SmartTravelResource);
    }
}
