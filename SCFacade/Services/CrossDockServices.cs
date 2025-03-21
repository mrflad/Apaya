using DocumentFormat.OpenXml.Spreadsheet;
using SCFacade.Models.CrossDock;
using System.Net;

namespace SCFacade.Services
{
    public class CrossDockServices
    {
        public class ListLM
        {
            public string NoLM { get; set; }
        }
        public async Task<bool> CheckLM(string NoLM, string Url, string User, string Password)
        {

            List<ListLM> lists = new List<ListLM>();
            lists.Clear();
            bool bol = false;
            string username = User;
            string password = Password;

            byte[] myDataBuffer = null;
            try
            {
                WebClient Client = new WebClient();
                Client.UseDefaultCredentials = true;
                NetworkCredential netCredential = new NetworkCredential(username, password);
                Client.Credentials = netCredential;
                myDataBuffer = Client.DownloadData(Url);
                //Console.WriteLine("Arbe");
                if (myDataBuffer.Length > 0)
                {
                    string bytecsvs = System.Text.Encoding.UTF8.GetString(myDataBuffer);
                    string[] header = bytecsvs.Split("\r\n");
                    foreach (string z in header)
                    {
                        if (z.Contains("UserID") == false && z.Contains("Destination Site Name") == false && z.Contains("Infliction Site Name") == false && z.Contains("Textbox18") == false && z != "" && z.Contains("ExternalDocumentNo") == false)
                        {
                            string[] zz = z.Split("|");
                            ListLM c = new ListLM();
                            c.NoLM = zz[11];
                            if (NoLM.ToUpper() ==c.NoLM.ToUpper())
                            {
                                lists.Add(c);
                            }
                        }
                    }
                }
                if (lists.Count > 0)
                {
                    bol = true;
                }
                else
                {
                    bol = false;
                }
            }
            catch(Exception ex)
            {
                bol = false;
            }
            return bol;
        }
    }
}
