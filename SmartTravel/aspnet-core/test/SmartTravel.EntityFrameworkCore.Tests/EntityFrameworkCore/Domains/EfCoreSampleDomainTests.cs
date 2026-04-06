using SmartTravel.Samples;
using Xunit;

namespace SmartTravel.EntityFrameworkCore.Domains;

[Collection(SmartTravelTestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<SmartTravelEntityFrameworkCoreTestModule>
{

}
