using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace SmartTravel.Data;

/* This is used if database provider does't define
 * ISmartTravelDbSchemaMigrator implementation.
 */
public class NullSmartTravelDbSchemaMigrator : ISmartTravelDbSchemaMigrator, ITransientDependency
{
    public Task MigrateAsync()
    {
        return Task.CompletedTask;
    }
}
