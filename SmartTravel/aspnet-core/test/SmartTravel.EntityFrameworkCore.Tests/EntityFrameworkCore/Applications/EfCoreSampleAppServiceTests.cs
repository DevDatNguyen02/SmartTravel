using SmartTravel.Samples;
using Xunit;

namespace SmartTravel.EntityFrameworkCore.Applications;

[Collection(SmartTravelTestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<SmartTravelEntityFrameworkCoreTestModule>
{

}
