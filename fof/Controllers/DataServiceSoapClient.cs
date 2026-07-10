using System;
using System.ServiceModel;
using System.ServiceModel.Channels;

namespace fof.Controllers
{
    internal class DataServiceSoapClient
    {
        private Binding binding;
        private EndpointAddress endpointAddress;

        public DataServiceSoapClient(Binding binding, EndpointAddress endpointAddress)
        {
            this.binding = binding;
            this.endpointAddress = endpointAddress;
        }

        internal object Sendcustomermail(string v1, string v2, string v3, object emailContent, string v4, string v5)
        {
            throw new NotImplementedException();
        }
    }
}