using Volo.Abp.Modularity;

namespace SmartTravel;

[DependsOn(
    typeof(SmartTravelDomainModule),
    typeof(SmartTravelTestBaseModule)
)]
public class SmartTravelDomainTestModule : AbpModule
{

}
