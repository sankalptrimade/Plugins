using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace SamplePulginCode
{
    public class SampleUpdateOperation : IPlugin
    {
        public const string getContactRecords =
                "<fetch>"+
                    "<entity name='contact'>"+
		                "<attribute name = 'contactid' />"+
                        "<attribute name='parentcontactid' />"+
		                "<attribute name = 'parentcontactidname' />"+
		                "<filter type = 'and' >"+
                            "< condition attribute='parentcustomerid' operator='eq' value='{0}' />"+
		                "</filter>"+
	                "</entity>"+
                "</fetch>";
            public void Execute(IServiceProvider serviceProvider)
            {
                IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
                IOrganizationServiceFactory factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
                IOrganizationService _service = factory.CreateOrganizationService(context.InitiatingUserId);
                if (context.PrimaryEntityName == "account")
                {
                    Entity accountRecord = _service.Retrieve("account", context.PrimaryEntityId, new ColumnSet("accountratingcode", "numberofemployees"));
                    int accountRating = accountRecord.Contains("accountratingcode") ? accountRecord.GetAttributeValue<OptionSetValue>("accountratingcode").Value : 100;
                    int numberOfEmployees = accountRecord.Contains("numberofemployees") ? accountRecord.GetAttributeValue<int>("numberofemployees") : 0;
                    Entity accountToUpdate = new Entity("account");
                    accountToUpdate.Id = context.PrimaryEntityId;
                    if(accountRating == 1 && numberOfEmployees < 10)
                    {
                        accountToUpdate["revenue"] = new Money(50);
                    }
                    else
                    {
                        accountToUpdate["revenue"] = new Money(50);
                    }
                    _service.Update(accountToUpdate);
                    //_service.Delete(accountToUpdate);                                     //To delete any particular record

                    //****Query Expression****
                    QueryExpression queryExpression = new QueryExpression("contact");
                    queryExpression.ColumnSet = new ColumnSet("fullname", "telephone1", "parentcustomerid", "creditlimit");
                    queryExpression.Criteria.AddCondition(new ConditionExpression("parentcustomerid", ConditionOperator.Equal, context.PrimaryEntityId));
                    EntityCollection contactRecords = _service.RetrieveMultiple(queryExpression);

                //****Fetch XML****
                EntityCollection contactRecordsFetchXML = _service.RetrieveMultiple(new FetchExpression(string.Format(getContactRecords, context.PrimaryEntityId)));
                }
            }
    }
}
