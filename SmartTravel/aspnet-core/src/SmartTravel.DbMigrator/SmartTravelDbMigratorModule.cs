using SmartTravel.EntityFrameworkCore;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;

namespace SmartTravel.DbMigrator;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(SmartTravelEntityFrameworkCoreModule),
    typeof(SmartTravelApplicationContractsModule)
    )]
public class SmartTravelDbMigratorModule : AbpModule
{
}
