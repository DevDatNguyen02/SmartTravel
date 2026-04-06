using Volo.Abp.Modularity;

namespace SmartTravel;

[DependsOn(
    typeof(SmartTravelApplicationModule),
    typeof(SmartTravelDomainTestModule)
)]
public class SmartTravelApplicationTestModule : AbpModule
{

}
