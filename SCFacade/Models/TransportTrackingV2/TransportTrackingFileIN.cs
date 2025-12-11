namespace SCFacade.Models.TransportTrackingV2
{
    public class TransportTrackingFileIN
    {

        public string FileName { get; set; } = string.Empty;
        public string FileType { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string Extension { get; set; } = string.Empty;
        public long Size { get; set; } = 0;
        public byte[] fileContent { get; set; } = new byte[0];
    }
}
