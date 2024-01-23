using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Stream
{
    public class StreamData
    {
        public string? type { get; set; } = string.Empty;
        public string? fileName { get; set; } = string.Empty;
        public string? fileType { get; set; } = string.Empty;
        public long? fileSize { get; set; } = 0;
        public byte[]? fileContent { get; set; } = new byte[0];
        public string filePath { get; set; } = string.Empty;
    }
}
