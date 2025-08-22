using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace Send_an_Email_Plugin
{
    public class SendEmail : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            ITracingService tracer = (ITracingService)serviceProvider.GetService(typeof(ITracingService));
            IPluginExecutionContext context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            IOrganizationServiceFactory serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            IOrganizationService service = serviceFactory.CreateOrganizationService(context.UserId);

            try
            {
                if (context.MessageName == "Create" && context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity)

                {
                    Entity entity = (Entity)context.InputParameters["Target"];
                    if (entity.LogicalName == "contact")
                    {
                        //Get Fullname and Email from the contacts
                        string fullname = entity.Contains("fullname") ? entity["fullname"].ToString() : string.Empty;
                        string contactEmail = entity.Contains("emailaddress1") ? entity["emailaddress1"].ToString() : string.Empty;
                        tracer.Trace($"Contact Name: {fullname}");
                        tracer.Trace($"Contact Email: {contactEmail}");
                        if(string.IsNullOrEmpty(contactEmail))
                        {
                            tracer.Trace("Contact's Email address is empty. Cannot send email.");
                            return;
                        }

                        //Get the current user details
                        Guid userId = context.InitiatingUserId;
                        Entity systemUser = service.Retrieve("systemuser", userId, new ColumnSet("fullname", "internalemailaddress"));
                        string userFullName = systemUser.Contains("fullname") ? systemUser["fullname"].ToString() : string.Empty;
                        string userEmail = systemUser.Contains("internalemailaddress") ? systemUser["internalemailaddress"].ToString() : string.Empty;
                        tracer.Trace($"User FullName: {userEmail}");
                        tracer.Trace($"User Email: {userEmail}");
                        if(string.IsNullOrEmpty(userEmail))
                        {
                            tracer.Trace("Current user's email address is empty. Cannot send email.");
                            return;
                        }
                        
                        //Create 'from' activity party
                        Entity fromActivityParty = new Entity("activityparty");
                        fromActivityParty["partyId"] = new EntityReference("systemuser", userId);

                        // Create 'from' activity party
                        /*Entity fromActivityParty = new Entity("activityparty");
                        fromActivityParty["partyid"] = new EntityReference("systemuser", userId);
                        fromActivityParty["participationtypemask"] = new OptionSetValue(1); // Sender*/


                        //Create 'to' activity party
                        Entity toActivityParty = new Entity("activityparty");
                        toActivityParty["addressused"] = contactEmail;

                        // Create 'to' activity party
                        /*Entity toActivityParty = new Entity("activityparty");
                        toActivityParty["partyid"] = new EntityReference("contact", entity.Id);
                        toActivityParty["participationtypemask"] = new OptionSetValue(2); // Recipient*/


                        //Create the email activity
                        Entity email = new Entity("email");
                        email["subject"] = "Welcome to our service";
                        email["description"] = $"Dear {fullname},\n\nWelcome to our service!\n\nBest regards,\n{userFullName}";
                        email["from"] = new EntityCollection(new List<Entity> { fromActivityParty });
                        email["to"] = new EntityCollection(new List<Entity> { toActivityParty });
                        email["directioncode"] = true;
                        email["statuscode"] = new OptionSetValue(1);    //Pending Send
                        email["statecode"] = new OptionSetValue(0);     //Draft

                        //Set regarding object Id to link the email to the contact's timeline
                        email["regardingobjectid"] = new EntityReference("contact", entity.Id);

                        //Create the email record
                        Guid emailId = service.Create(email);

                        //Send the email
                        SendEmailRequest sendEmailRequest = new SendEmailRequest
                        {
                            EmailId = emailId,
                            IssueSend = true,
                            TrackingToken = string.Empty
                        };
                        service.Execute(sendEmailRequest);
                        tracer.Trace("Email sent successfully and associated with contact's timeline");
                    }
                }
            }
            catch (Exception ex)
            {
                tracer.Trace($"Exception: {ex.Message}");
                throw new InvalidPluginExecutionException($"An error occured in the send email plugin: {ex.Message}", ex);
            }
        }
    }
}
  