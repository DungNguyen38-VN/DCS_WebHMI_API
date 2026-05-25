using DCS_WebHMI.MongoDB;
using DCS_WebHMI.Samples;
using Xunit;

namespace DCS_WebHMI.MongoDb.Applications;

[Collection(DCS_WebHMITestConsts.CollectionDefinitionName)]
public class MongoDBSampleAppServiceTests : SampleAppServiceTests<DCS_WebHMIMongoDbTestModule>
{

}
