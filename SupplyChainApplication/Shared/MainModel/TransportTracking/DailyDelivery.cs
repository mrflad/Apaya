using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.TransportTracking
{
    public class DailyDelivery
    {

        public string Departure_Site_Name { get; set; }
        public string Transporter { get; set; }
        public string Vehicle_No { get; set; }
        public string Container_No { get; set; }
        public string SealNo { get; set; }
        public string DriverName { get; set; }
        public string StartLoadingDate { get; set; }
        public string StartLoadingTime { get; set; }
        public string FinishLoadingDate { get; set; }
        public string FinishLoadingTime { get; set; }
        public string StartUnloadingDate { get; set; }
        public string StartUnloadingTime { get; set; }
        public string FinishUnloadingDate { get; set; }
        public string FinishUnloadingTime { get; set; }
        public string DepartureDate { get; set; }
        public string DepartureTime { get; set; }
        public string ReturnDate { get; set; }
        public string ReturnTime { get; set; }
        public string ArrivalDate { get; set; }
        public string ArrivalTime { get; set; }
        public string DocumentReturnDate { get; set; }
        public string DocumentReturnTime { get; set; }
        public string AuthenticationNo { get; set; }
        public string DestinationName { get; set; }
        public string DeliveryOrderNo { get; set; }
        public string OrderType { get; set; }
        public string OrderDate { get; set; }
        public string OrderTime { get; set; }
        public string RequestedShipDate { get; set; }
        public string Days { get; set; }
        public string Lates { get; set; }
        public string LoadManifestNo { get; set; }
        public string GINo { get; set; }
        public string TRNo { get; set; }
        public string TONo { get; set; }
        public string TINo { get; set; }
        public string TIDate { get; set; }
        public string LMStatus { get; set; }
        public string DOStatus { get; set; }
        public bool IsValid { get; set; }

    


}
}
