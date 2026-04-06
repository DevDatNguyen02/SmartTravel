using Xunit;

namespace SmartTravel.EntityFrameworkCore;

[CollectionDefinition(SmartTravelTestConsts.CollectionDefinitionName)]
public class SmartTravelEntityFrameworkCoreCollection : ICollectionFixture<SmartTravelEntityFrameworkCoreFixture>
{

}
