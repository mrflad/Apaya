using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplyChainApplication.Shared.MainModel.Piditi
{
    public class AddItemBarangRusakToko
    {

        public string SelectedItemNo { get; set; }
        public string SelectedItemName { get; set; }
        public int SelectedQuantity { get; set; }
        public string SelectedShipmentID { get; set; }
        public string SelectedWaveNumber { get; set; }
        public string SelectedLottable { get; set; }
        public string SelectedUOM { get; set; }
        public string SelectedKondisiBarang { get; set; }
        public string SelectedDecision { get; set; }

    }
}
