using System.Data;

namespace SCFacade.Services
{
    public class TransportTrackingService
    {
        public static bool CheckVehicleAndLM(DataTable dataTable, List<string> noLMs)
        {
            foreach (var noLM in noLMs) 
            {
                bool isFound = false;
                foreach (DataRow row in dataTable.Rows)
                {
                   
                    string loadManifestNo = row["LoadManifestNo"].ToString();

                  
                    if (loadManifestNo == noLM)
                    {
                        isFound = true; 
                        break; 
                    }
                }

               
                if (!isFound)
                {
                    return false; 
                }
            }

         
            return true;
        }




    }
}
