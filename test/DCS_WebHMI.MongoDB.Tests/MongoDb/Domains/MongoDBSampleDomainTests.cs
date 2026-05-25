using DCS_WebHMI.Samples;
using Xunit;

namespace DCS_WebHMI.MongoDB.Domains;

[Collection(DCS_WebHMITestConsts.CollectionDefinitionName)]
public class MongoDBSampleDomainTests : SampleDomainTests<DCS_WebHMIMongoDbTestModule>
{

}
