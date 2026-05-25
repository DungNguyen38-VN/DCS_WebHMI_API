using DCS_WebHMI.Samples;
using Xunit;

namespace DCS_WebHMI.EntityFrameworkCore.Applications;

[Collection(DCS_WebHMITestConsts.CollectionDefinitionName)]
public class EfCoreSampleAppServiceTests : SampleAppServiceTests<DCS_WebHMIEntityFrameworkCoreTestModule>
{

}
