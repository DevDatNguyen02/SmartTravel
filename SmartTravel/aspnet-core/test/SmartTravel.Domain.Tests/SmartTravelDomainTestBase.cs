using Volo.Abp.Modularity;

namespace SmartTravel;

/* Inherit from this class for your domain layer tests. */
public abstract class SmartTravelDomainTestBase<TStartupModule> : SmartTravelTestBase<TStartupModule>
    where TStartupModule : IAbpModule
{

}
