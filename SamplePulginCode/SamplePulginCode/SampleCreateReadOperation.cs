using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace SamplePulginCode
{
    public class SampleCreateReadOperation : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider) 
        { 
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            IOrganizationService _service = factory.CreateOrganizationService(context.InitiatingUserId);
            ITracingService tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            if (context.PrimaryEntityName == "account")
            {
                tracingService.Trace("Entered the method. Passed the test of context.PrimaryName = account");
                //read operation
                Entity accountRecord = _service.Retrieve("account", context.PrimaryEntityId, new ColumnSet("name", "telephone1"));
                string accountName = accountRecord.GetAttributeValue<string>("name");
                string phoneNumber = accountRecord.GetAttributeValue<string>("telephone1");

                tracingService.Trace("Retrieved the values from the account. Phone Number: " +phoneNumber);
                //create operation
                Entity contactRecord = new Entity("contact");
                contactRecord["fullname"] = accountName;
                contactRecord["telephone1"] = phoneNumber;
                contactRecord["parentcustomerid"] = new EntityReference("account", context.PrimaryEntityId);
                contactRecord["accountrolecode"] = new OptionSetValue(2);
                contactRecord["creditlimit"] = new Money(100);
                contactRecord["lastonholdtime"] = new DateTime(2024, 01, 01);
                contactRecord["donotphone"] = true;
                contactRecord["numberofchildren"] = 0;
                Guid contactId = _service.Create(contactRecord);
            }
        }
    }
}
