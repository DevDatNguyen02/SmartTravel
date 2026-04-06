using System.Threading.Tasks;

namespace SmartTravel.Data;

public interface ISmartTravelDbSchemaMigrator
{
    Task MigrateAsync();
}
