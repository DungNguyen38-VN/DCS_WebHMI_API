using DCS_WebHMI.Samples;
using Xunit;

namespace DCS_WebHMI.EntityFrameworkCore.Domains;

[Collection(DCS_WebHMITestConsts.CollectionDefinitionName)]
public class EfCoreSampleDomainTests : SampleDomainTests<DCS_WebHMIEntityFrameworkCoreTestModule>
{

}
