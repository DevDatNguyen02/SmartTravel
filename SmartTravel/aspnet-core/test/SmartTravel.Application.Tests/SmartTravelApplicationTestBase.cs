using Volo.Abp.Modularity;

namespace SmartTravel;

public abstract class SmartTravelApplicationTestBase<TStartupModule> : SmartTravelTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
