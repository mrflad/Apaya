using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using SCFacade.Models.TransportTrackingV2;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using static System.Net.WebRequestMethods;

namespace SCFacade.Services
{
    public class TransportTrackingV2Service
    {
        private Dictionary<string, int> CountAllLMByVehicleType(IXLWorksheet worksheet)
        {
            // Dictionary untuk menyimpan HashSet LM unik per vehicle type
            var uniqueLMByType = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            var row = GetFirstDataRow(worksheet);
            var last = worksheet.LastRowUsed()?.RowNumber() ?? row;

            while (row <= last)
            {
                var lmNumber = worksheet.Cell(row, "L").GetString().Trim();
                var vehicleType = worksheet.Cell(row, "G").GetString().Trim();

                // ✅ Simpan LM yang unik per vehicle type
                if (!string.IsNullOrWhiteSpace(lmNumber) &&
                    !string.IsNullOrWhiteSpace(vehicleType))
                {
                    if (!uniqueLMByType.ContainsKey(vehicleType))
                        uniqueLMByType[vehicleType] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                    // ✅ HashSet otomatis handle duplikat
                    uniqueLMByType[vehicleType].Add(lmNumber);
                }

                row++;
            }

            // ✅ Convert HashSet ke count
            var lmCountByType = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var kvp in uniqueLMByType)
                lmCountByType[kvp.Key] = kvp.Value.Count; // Jumlah LM unik per vehicle type

            return lmCountByType;
        }
        private int CountTotalTRForMatchedLM(IXLWorksheet worksheet, HashSet<string> inputLMSet, string inputType)
        {
            int start = GetFirstDataRow(worksheet);
            int last = worksheet.LastRowUsed()?.RowNumber() ?? start;

            int count = 0;
            for (int r = start; r <= last; r++)
            {
                var lm = worksheet.Cell(r, "L").GetString().Trim();
                if (string.IsNullOrWhiteSpace(lm) || !inputLMSet.Contains(lm))
                    continue;

                var statusZ = worksheet.Cell(r, "Z").GetString().Trim();
                if (!statusZ.Equals("NEW", StringComparison.OrdinalIgnoreCase))
                    continue;

                var vtype = worksheet.Cell(r, "G").GetString().Trim();
                bool typeOk = string.IsNullOrWhiteSpace(inputType) ||
                              vtype.Equals(inputType, StringComparison.OrdinalIgnoreCase);
                if (!typeOk) continue;

                count++;
            }
            return count;
        }

        // ✅ METHOD: Hitung jumlah unique ShipmentId dari Excel
        public int CountUniqueShipmentIdFromExcel(IXLWorksheet worksheet, List<string> inputLMList)
        {
            var uniqueShipmentIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var row = 8;
            while (!worksheet.Cell(row, 1).IsEmpty())
            {
                var lmNumber = worksheet.Cell(row, "L").GetString().Trim();
                var externalDocNo = worksheet.Cell(row, "M").GetString().Trim();

                if (string.IsNullOrWhiteSpace(lmNumber) || string.IsNullOrWhiteSpace(externalDocNo))
                {
                    row++;
                    continue;
                }

                bool isLMMatch = inputLMList.Any(inputLM =>
                    inputLM.Equals(lmNumber, StringComparison.OrdinalIgnoreCase));

                if (isLMMatch)
                    uniqueShipmentIds.Add(externalDocNo);

                row++;
            }

            return uniqueShipmentIds.Count;
        }

        // ✅ METHOD: Hitung TR yang CLOP saja (berdasarkan Model data)
        //public int CountCLOPTRFromExcel(
        //    IXLWorksheet worksheet,
        //    List<string> inputLMList,
        //    List<ReturnHasilNya> inputDataList)
        //{
        //    var uniqueCLOPTR = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        //    var row = 8;
        //    while (!worksheet.Cell(row, 1).IsEmpty())
        //    {
        //        var lmNumber = worksheet.Cell(row, "L").GetString().Trim();
        //        var externalDocNo = worksheet.Cell(row, "M").GetString().Trim();
        //        var itemNo = worksheet.Cell(row, "Q").GetString().Trim();
        //        var qty = worksheet.Cell(row, "T").GetString().Trim();

        //        if (string.IsNullOrWhiteSpace(lmNumber))
        //        {
        //            row++;
        //            continue;
        //        }

        //        // ✅ Cek apakah LM match
        //        bool isLMMatch = inputLMList.Any(inputLM =>
        //            inputLM.Equals(lmNumber, StringComparison.OrdinalIgnoreCase));

        //        if (isLMMatch)
        //        {
        //            // ✅ Cek apakah data ini CLOP dengan model
        //            bool isCLOP = inputDataList.Any(model =>
        //                model.ShipmentId.Equals(externalDocNo, StringComparison.OrdinalIgnoreCase) &&
        //                model.ItemNo.Equals(itemNo, StringComparison.OrdinalIgnoreCase) &&
        //                model.TotalQty.Equals(qty, StringComparison.OrdinalIgnoreCase));

        //            if (isCLOP && !string.IsNullOrWhiteSpace(externalDocNo))
        //            {
        //                uniqueCLOPTR.Add(externalDocNo);
        //            }
        //        }

        //        row++;
        //    }

        //    return uniqueCLOPTR.Count;
        //}

        private int GetFirstDataRow(IXLWorksheet ws)
        {
            var last = ws.LastRowUsed()?.RowNumber() ?? 1;

            for (int r = 1; r <= last; r++)
            {
                var a = ws.Cell(r, "A").GetString().Trim();
                var c = ws.Cell(r, "C").GetString().Trim();
                var g = ws.Cell(r, "G").GetString().Trim();

                if (a.Equals("Departure Site", StringComparison.OrdinalIgnoreCase) &&
                    c.Equals("Destination Site", StringComparison.OrdinalIgnoreCase) &&
                    g.Equals("Vehicle Type Name", StringComparison.OrdinalIgnoreCase))
                {
                    return r + 1; // data mulai setelah header
                }
            }

            // Fallback: kolom A angka (site code)
            for (int r = 1; r <= last; r++)
            {
                var a = ws.Cell(r, "A").GetString().Trim();
                if (!string.IsNullOrEmpty(a) && a.All(char.IsDigit))
                    return r;
            }

            // Fallback terakhir: kompatibel format lama
            return 8;
        }

        private int CountDistinctLMInExcel(IXLWorksheet worksheet)
        {
            int start = GetFirstDataRow(worksheet);
            int last = worksheet.LastRowUsed()?.RowNumber() ?? start;

            var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int r = start; r <= last; r++)
            {
                var lm = worksheet.Cell(r, "L").GetString().Trim();
                if (!string.IsNullOrWhiteSpace(lm))
                    set.Add(lm);
            }
            return set.Count; // jumlah LM unik (GLOBAL, tidak per G)
        }


        private string CheckDONumberConsistency(IXLWorksheet worksheet, List<string> inputLMList)
        {
            var doNumbers = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var inputLMSet = new HashSet<string>(
                inputLMList.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase);

            int row = GetFirstDataRow(worksheet);
            int last = worksheet.LastRowUsed()?.RowNumber() ?? row;

            while (row <= last)
            {
                var lmNumber = worksheet.Cell(row, "L").GetString().Trim();
                if (!string.IsNullOrWhiteSpace(lmNumber) && inputLMSet.Contains(lmNumber))
                {
                    var doNumber = worksheet.Cell(row, "K").GetString().Trim();
                    if (!string.IsNullOrWhiteSpace(doNumber))
                        doNumbers.Add(doNumber);
                }
                row++;
            }

            return (doNumbers.Count > 1) ? "DO NUMBER BERBEDA" : "DATA SESUAI";
        }


        private int CountTotalLMInExcel(IXLWorksheet worksheet)
        {
            int start = GetFirstDataRow(worksheet);
            int last = worksheet.LastRowUsed()?.RowNumber() ?? start;

            int total = 0;
            for (int r = start; r <= last; r++)
            {
                var lm = worksheet.Cell(r, "L").GetString().Trim();
                if (!string.IsNullOrWhiteSpace(lm))
                    total++;
            }
            return total;
        }


        public List<DailyDelivery> ProcessAndFilterDailyDelivery(
           IXLWorksheet worksheet,
           List<string> inputLMList,
           string inputType)
        {
            var result = new List<DailyDelivery>();
            if (worksheet == null || inputLMList == null || inputLMList.Count == 0)
                return result;

            // Set pencarian cepat
            var inputLMSet = new HashSet<string>(
                inputLMList.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()),
                StringComparer.OrdinalIgnoreCase);

            // 1) PRECOMPUTE: jumlah LM unik per Vehicle Type (G & L)
            var lmCountByType = CountAllLMByVehicleType(worksheet);

            // 2) Cek DO Number consistency (tetap sama)
            string message = CheckDONumberConsistency(worksheet, inputLMList);

            // 3) Hitung total TR utk LM match + (opsional) filter type
            int totalTRForMatched = CountTotalTRForMatchedLM(worksheet, inputLMSet, inputType);

            int start = GetFirstDataRow(worksheet);
            int last = worksheet.LastRowUsed()?.RowNumber() ?? start;

            // Agar satu LM keluar 1x saja
            var emittedLM = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int r = start; r <= last; r++)
            {
                var lm = worksheet.Cell(r, "L").GetString().Trim();
                if (string.IsNullOrWhiteSpace(lm)) continue;

                // Cocokkan LM Excel vs seluruh input list
                if (!inputLMSet.Contains(lm)) continue;

                var vtype = worksheet.Cell(r, "G").GetString().Trim();

                // Filter berdasarkan inputType (jika user memilih)
                bool typeOk = string.IsNullOrWhiteSpace(inputType) ||
                              vtype.Equals(inputType, StringComparison.OrdinalIgnoreCase);
                if (!typeOk) continue;

                if (emittedLM.Contains(lm)) continue; // jangan duplikasi LM
                emittedLM.Add(lm);

                var noVehicle = worksheet.Cell(r, "E").GetString().Trim();

                // ✅ PENTING: JumlahLM diambil dari jumlah LM unik untuk Vehicle Type (kolom G) terkait
                var jumlahLMPerType = lmCountByType.TryGetValue(vtype, out var cnt) ? cnt : 0;

                result.Add(new DailyDelivery
                {
                    Destination_Site = worksheet.Cell(r, "C").GetString().Trim(),
                    Destination_Site_Name = worksheet.Cell(r, "D").GetString().Trim(),
                    No_Vehicle = noVehicle,
                    Vehicle_Type_Name = vtype,
                    NoLM = lm,

                    // ⬇️ ini yang direvisi: hitung berdasarkan G juga (per vehicle type)
                    JumlahLM = jumlahLMPerType.ToString(),

                    JumlahTR = totalTRForMatched.ToString(),
                    Message = message
                });
            }

            return result;
        }


        public object ProcessAndFilterDailyDeliveryWithReconcile(
    IXLWorksheet worksheet,
    List<string> inputLMList,
    List<ReturnHasilNya> inputDataList)
        {
            if (worksheet == null || inputLMList == null || !inputLMList.Any() ||
                inputDataList == null || !inputDataList.Any())
                return new { Message = "Data tidak valid" };

            static string Norm(string? s) => (s ?? string.Empty).Trim();

            static decimal ParseQty(string? s)
            {
                if (string.IsNullOrWhiteSpace(s)) return 0m;
                s = s.Trim();
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var d1)) return d1;
                var id = new System.Globalization.CultureInfo("id-ID");
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, id, out var d2)) return d2;
                var cleaned = s.Replace(".", "").Replace(",", ".");
                if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var d3)) return d3;
                return 0m;
            }

            static string FmtQty(decimal d) =>
                d.ToString("0.########", System.Globalization.CultureInfo.InvariantCulture);

            static string NormNoKoliToken(string? s)
            {
                s = (s ?? string.Empty).Trim();
                if (s.Length == 0) return s;
                var noSpaces = new string(s.ToUpperInvariant().Where(ch => !char.IsWhiteSpace(ch)).ToArray());
                if (noSpaces.All(char.IsDigit))
                {
                    noSpaces = noSpaces.TrimStart('0');
                    if (noSpaces == string.Empty) noSpaces = "0";
                }
                return noSpaces;
            }

            static string NormInitialToken(string? s)
            {
                s = (s ?? string.Empty).Trim();
                if (s.Length == 0) return s;
                return Regex.Replace(s.ToUpperInvariant(), @"\s+", " ");
            }

            static IEnumerable<string> ExpandRangeToken(string token)
            {
                var parts = token.Split('-', 2, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2) yield break;
                var aRaw = NormNoKoliToken(parts[0]);
                var bRaw = NormNoKoliToken(parts[1]);
                if (int.TryParse(aRaw, out var a) && int.TryParse(bRaw, out var b))
                {
                    if (a <= b)
                        for (int i = a; i <= b; i++) yield return i.ToString();
                    else
                        for (int i = a; i >= b; i--) yield return i.ToString();
                }
            }

            static List<string> ParseNoKoliTokens(string? raw)
            {
                raw ??= "";
                var rough = Regex.Split(raw, @"[,\;\s/]+")
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(NormNoKoliToken)
                    .ToList();

                var res = new List<string>();
                foreach (var t in rough)
                {
                    if (t.Contains('-'))
                    {
                        var exp = ExpandRangeToken(t).ToList();
                        if (exp.Count > 0)
                        {
                            res.AddRange(exp);
                            continue;
                        }
                    }
                    res.Add(t);
                }
                return res.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            }

            static List<string> ParseInitialTokens(string? raw)
            {
                raw ??= "";
                return Regex.Split(raw, @"[,\;/]+")
                    .Select(NormInitialToken)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }

            static bool DictQtyEqual(Dictionary<string, decimal> a, Dictionary<string, decimal> b)
            {
                if (a.Count != b.Count) return false;
                foreach (var kv in a)
                    if (!b.TryGetValue(kv.Key, out var v) || v != kv.Value) return false;
                return true;
            }

            int headerRow = Enumerable.Range(1, 100)
                .FirstOrDefault(r => worksheet.Cell(r, "A").GetString()
                    .Equals("Departure Site", StringComparison.OrdinalIgnoreCase));
            if (headerRow == 0) headerRow = 4;
            int startDataRow = headerRow + 1;

            int colLM = XLHelper.GetColumnNumberFromLetter("L");
            int colExternalDoc = XLHelper.GetColumnNumberFromLetter("M");
            int colItemNo = XLHelper.GetColumnNumberFromLetter("Q");
            int colQty = XLHelper.GetColumnNumberFromLetter("T");
            int colVehicleType = XLHelper.GetColumnNumberFromLetter("G");
            int colNoVehicle = XLHelper.GetColumnNumberFromLetter("E");
            int colDestSite = XLHelper.GetColumnNumberFromLetter("C");
            int colDestSiteName = XLHelper.GetColumnNumberFromLetter("D");

            var excelRowsFiltered = new List<_ExcelRow>();
            var uniqueExternalDocNoExcel = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int row = startDataRow;
            while (!worksheet.Cell(row, 1).IsEmpty())
            {
                var ext = Norm(worksheet.Cell(row, colExternalDoc).GetString());
                if (!string.IsNullOrWhiteSpace(ext))
                {
                    excelRowsFiltered.Add(new _ExcelRow
                    {
                        LmNumber = Norm(worksheet.Cell(row, colLM).GetString()),
                        ExternalDocNo = ext,
                        ItemNo = Norm(worksheet.Cell(row, colItemNo).GetString()),
                        Qty = ParseQty(worksheet.Cell(row, colQty).GetString()),
                        VehicleType = Norm(worksheet.Cell(row, colVehicleType).GetString()),
                        NoVehicle = Norm(worksheet.Cell(row, colNoVehicle).GetString()),
                        DestSite = Norm(worksheet.Cell(row, colDestSite).GetString()),
                        DestSiteName = Norm(worksheet.Cell(row, colDestSiteName).GetString()),
                        RowNumber = row
                    });
                    uniqueExternalDocNoExcel.Add(ext);
                }
                row++;
            }

            int jumlahShipmentIdExcel = uniqueExternalDocNoExcel.Count;

            var excelItemTotalsByShipment = excelRowsFiltered
                .GroupBy(r => r.ExternalDocNo, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.GroupBy(x => x.ItemNo, StringComparer.OrdinalIgnoreCase)
                          .ToDictionary(gg => gg.Key, gg => gg.Sum(x => x.Qty),
                              StringComparer.OrdinalIgnoreCase),
                    StringComparer.OrdinalIgnoreCase);

            var excelRowsByShipment = excelRowsFiltered
                .GroupBy(r => r.ExternalDocNo, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            var itemTidakClopKeySet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            var modelGrouped = inputDataList
                .GroupBy(x => new
                {
                    ShipmentId = Norm(x.ShipmentId),
                    ItemNo = Norm(x.ItemNo)
                });

            foreach (var grp in modelGrouped)
            {
                var excelQty = excelRowsFiltered
                    .Where(x => x.ExternalDocNo.Equals(grp.Key.ShipmentId, StringComparison.OrdinalIgnoreCase)
                             && x.ItemNo.Equals(grp.Key.ItemNo, StringComparison.OrdinalIgnoreCase))
                    .Sum(x => x.Qty);

                var modelPerKoli = grp
                    .GroupBy(x => NormNoKoliToken(x.NoKoli))
                    .Select(g => new
                    {
                        NoKoli = g.Key,
                        Qty = g.Sum(x => ParseQty(x.TotalQty))
                    })
                    .OrderBy(x => x.NoKoli)
                    .ToList();

                var modelTotal = modelPerKoli.Sum(x => x.Qty);

                if (modelTotal > excelQty)
                {
                    decimal sisaExcel = excelQty;

                    foreach (var mk in modelPerKoli)
                    {
                        if (sisaExcel <= 0)
                        {
                            itemTidakClopKeySet.Add($"{grp.Key.ShipmentId}|{grp.Key.ItemNo}|{mk.NoKoli}");
                            continue;
                        }

                        if (mk.Qty <= sisaExcel)
                        {
                            sisaExcel -= mk.Qty;
                        }
                        else
                        {
                            itemTidakClopKeySet.Add($"{grp.Key.ShipmentId}|{grp.Key.ItemNo}|{mk.NoKoli}");
                            sisaExcel = 0;
                        }
                    }
                }
            }

            var modelRowsByShipment = inputDataList
                .Where(m =>
                {
                    var key = $"{Norm(m.ShipmentId)}|{Norm(m.ItemNo)}|{NormNoKoliToken(m.NoKoli)}";
                    return !itemTidakClopKeySet.Contains(key);
                })
                .GroupBy(m => m.ShipmentId, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(m => new _ModelRow
                    {
                        ItemNo = Norm(m.ItemNo),
                        Qty = ParseQty(m.TotalQty),
                        NoKoli = NormNoKoliToken(m.NoKoli),
                        Initial = NormInitialToken(m.Initial),
                        KoliTokens = ParseNoKoliTokens(m.NoKoli),
                        InitTokens = ParseInitialTokens(m.Initial)
                    }).ToList(),
                    StringComparer.OrdinalIgnoreCase);

            var modelTotalsByShipment = modelRowsByShipment
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value
                        .GroupBy(x => x.ItemNo, StringComparer.OrdinalIgnoreCase)
                        .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty),
                            StringComparer.OrdinalIgnoreCase),
                    StringComparer.OrdinalIgnoreCase);

            decimal jumlahQtyExcel = excelItemTotalsByShipment.Values.SelectMany(x => x.Values).Sum();
            decimal jumlahQtyModel = modelTotalsByShipment.Values.SelectMany(x => x.Values).Sum();
            string matchQtyStatus = (jumlahQtyExcel == jumlahQtyModel) ? "1" : "0";

            var reconciledShipmentIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var ship in excelItemTotalsByShipment.Keys)
                if (modelTotalsByShipment.TryGetValue(ship, out var modelTotals)
                    && DictQtyEqual(excelItemTotalsByShipment[ship], modelTotals))
                    reconciledShipmentIds.Add(ship);

            var supplyKoliPerShipment = new Dictionary<string, Dictionary<string, Dictionary<string, decimal>>>(StringComparer.OrdinalIgnoreCase);
            var supplyInitialPerShipment = new Dictionary<string, Dictionary<string, Dictionary<string, decimal>>>(StringComparer.OrdinalIgnoreCase);

            foreach (var kv in modelRowsByShipment)
            {
                var ship = kv.Key;
                if (!supplyKoliPerShipment.ContainsKey(ship))
                    supplyKoliPerShipment[ship] = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);
                if (!supplyInitialPerShipment.ContainsKey(ship))
                    supplyInitialPerShipment[ship] = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);

                foreach (var mr in kv.Value)
                {
                    var tokens = mr.KoliTokens.Count > 0 ? mr.KoliTokens :
                        (!string.IsNullOrWhiteSpace(mr.NoKoli) ? new List<string> { mr.NoKoli } : new List<string>());

                    foreach (var t in tokens)
                    {
                        if (!supplyKoliPerShipment[ship].TryGetValue(t, out var dict))
                        {
                            dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            supplyKoliPerShipment[ship][t] = dict;
                        }
                        if (!dict.ContainsKey(mr.ItemNo)) dict[mr.ItemNo] = 0m;
                        dict[mr.ItemNo] += mr.Qty;
                    }

                    var inits = mr.InitTokens.Count > 0 ? mr.InitTokens :
                        (!string.IsNullOrWhiteSpace(mr.Initial) ? new List<string> { mr.Initial } : new List<string>());

                    foreach (var it in inits)
                    {
                        if (!supplyInitialPerShipment[ship].TryGetValue(it, out var dict))
                        {
                            dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            supplyInitialPerShipment[ship][it] = dict;
                        }
                        if (!dict.ContainsKey(mr.ItemNo)) dict[mr.ItemNo] = 0m;
                        dict[mr.ItemNo] += mr.Qty;
                    }
                }
            }

            var supplyTotalsPerShipment = supplyKoliPerShipment
                .ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value.ToDictionary(k2 => k2.Key, k2 => k2.Value.Values.Sum(),
                        StringComparer.OrdinalIgnoreCase),
                    StringComparer.OrdinalIgnoreCase);

            var globalQtyPerKoli = supplyTotalsPerShipment
                .SelectMany(kv => kv.Value)
                .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => FmtQty(g.Sum(x => x.Value)),
                    StringComparer.OrdinalIgnoreCase);

            var dataCLOP = new List<ReturnHasilClop>();
            var dataTidakCLOP = new List<ReturnHasilTidakClop>();

            var jumlahTRCLOPStr = reconciledShipmentIds.Count.ToString();
            bool shipmentsMatch = jumlahShipmentIdExcel == reconciledShipmentIds.Count;
            bool qtyMatch = jumlahQtyExcel == jumlahQtyModel;
            string combinedMatch = (shipmentsMatch && qtyMatch) ? "1" : "0";

            foreach (var ship in reconciledShipmentIds)
            {
                if (!excelRowsByShipment.TryGetValue(ship, out var excelRows)) continue;

                supplyKoliPerShipment.TryGetValue(ship, out var koliMap);
                supplyInitialPerShipment.TryGetValue(ship, out var initialMap);

                foreach (var r in excelRows)
                {
                    string noKoliStr = string.Empty;
                    string qtyPerKoliStr = FmtQty(r.Qty);
                    string initialStr = string.Empty;
                    var matchedInitial = new List<string>();

                    if (koliMap != null)
                    {
                        var matchedKoli = koliMap
                            .Where(k => k.Value.ContainsKey(r.ItemNo))
                            .ToList();

                        if (matchedKoli.Count > 0)
                        {
                            noKoliStr = string.Join(", ", matchedKoli.Select(x => x.Key));
                            qtyPerKoliStr = string.Join(", ",
                                matchedKoli.Select(x => FmtQty(x.Value[r.ItemNo])));
                        }
                    }

                    if (initialMap != null)
                    {
                        matchedInitial = initialMap
                            .Where(i => i.Value.ContainsKey(r.ItemNo))
                            .Select(i => i.Key)
                            .Distinct(StringComparer.OrdinalIgnoreCase)
                            .ToList();

                        if (matchedInitial.Count > 0)
                            initialStr = string.Join(", ", matchedInitial);
                    }

                    dataCLOP.Add(new ReturnHasilClop
                    {
                        NoLM = r.LmNumber,
                        ExternalDocumentNo = r.ExternalDocNo,
                        ItemNo = r.ItemNo,
                        Qty = FmtQty(r.Qty),
                        JumlahTR = jumlahTRCLOPStr,
                        match = combinedMatch,
                        JumlahNoki = "0",
                        NoKoli = noKoliStr,
                        QtyPerKoli = qtyPerKoliStr,
                        JumlahInitial = matchedInitial.Count.ToString(),
                        Initial = initialStr,
                        JumlahQTYExcel = FmtQty(jumlahQtyExcel),
                        JumlahQTYKoli = FmtQty(jumlahQtyModel)
                    });
                }
            }

            foreach (var key in itemTidakClopKeySet)
            {
                var parts = key.Split('|');
                var shipmentId = parts[0];
                var itemNo = parts[1];
                var noKoli = parts[2];

                var filteredModel = inputDataList
                    .Where(x =>
                        Norm(x.ShipmentId) == shipmentId &&
                        Norm(x.ItemNo) == itemNo &&
                        NormNoKoliToken(x.NoKoli) == noKoli)
                    .ToList();

                var totalQtyTidakClop = filteredModel.Sum(x => ParseQty(x.TotalQty));

                var initialTidakClop = filteredModel
                    .Select(x => NormInitialToken(x.Initial))
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                dataTidakCLOP.Add(new ReturnHasilTidakClop
                {
                    ShipmentId = shipmentId,
                    ItemNo = itemNo,
                    TotalQty = FmtQty(totalQtyTidakClop),
                    NoKoliTidakClop = noKoli,
                    InitialTidakClop = string.Join(", ", initialTidakClop)
                });
            }

            return new
            {
                DataCLOP = dataCLOP,
                DataTidakCLOP = dataTidakCLOP
            };
        }

        private sealed class _ExcelRow
        {
            public string LmNumber { get; set; } = string.Empty;
            public string ExternalDocNo { get; set; } = string.Empty;
            public string ItemNo { get; set; } = string.Empty;
            public decimal Qty { get; set; }
            public string VehicleType { get; set; } = string.Empty;
            public string NoVehicle { get; set; } = string.Empty;
            public string DestSite { get; set; } = string.Empty;
            public string DestSiteName { get; set; } = string.Empty;
            public int RowNumber { get; set; }
        }

        private sealed class _ModelRow
        {
            public string ItemNo { get; set; } = string.Empty;
            public decimal Qty { get; set; }
            public string NoKoli { get; set; } = string.Empty;
            public string Initial { get; set; } = string.Empty;
            public List<string> KoliTokens { get; set; } = new();
            public List<string> InitTokens { get; set; } = new();
        }




        //Inibuatmultiple


        private static string Clean_V2(string s)
        {
            if (s == null) return string.Empty;
            var t = s.Replace('\u00A0', ' ')
                     .Replace('\u200B', ' ')
                     .Replace('\u200C', ' ')
                     .Replace('\u200D', ' ')
                     .Trim();
            while (t.Contains("  ")) t = t.Replace("  ", " ");
            return t;
        }

        // ========== Deteksi baris pertama data ==========
        private int GetFirstDataRow_V2(IXLWorksheet ws)
        {
            var last = ws.LastRowUsed()?.RowNumber() ?? 1;
            for (int r = 1; r <= last; r++)
            {
                var d = Clean_V2(ws.Cell(r, "D").GetString());
                var l = Clean_V2(ws.Cell(r, "L").GetString());
                if (d.Equals("Destination Site Name", StringComparison.OrdinalIgnoreCase) &&
                    l.Equals("Load Manifest No", StringComparison.OrdinalIgnoreCase))
                    return r + 1;
            }
            return 4; // fallback aman
        }

        // ========== JUMLAH TR dari kolom M (per baris match LM + filter Type/G) ==========
        // Kalau kolom M berisi ANGKA dan kamu mau SUM nilainya:
        private int CountTR_ForSingleLM_V2(IXLWorksheet ws, string lm, string inputType)
        {
            int start = GetFirstDataRow_V2(ws);
            int last = ws.LastRowUsed()?.RowNumber() ?? start;

            int total = 0;
            for (int r = start; r <= last; r++)
            {
                var lmCell = Clean_V2(ws.Cell(r, "L").GetString());
                if (!lmCell.Equals(lm, StringComparison.OrdinalIgnoreCase)) continue;

                var vtype = Clean_V2(ws.Cell(r, "G").GetString());
                if (!string.IsNullOrWhiteSpace(inputType) &&
                    !vtype.Equals(inputType, StringComparison.OrdinalIgnoreCase))
                    continue;

                var mValStr = Clean_V2(ws.Cell(r, "M").GetString());
                if (string.IsNullOrWhiteSpace(mValStr)) continue;

                // coba parse angka; kalau gagal, anggap 1 (fallback seperti hitung baris)
                if (int.TryParse(mValStr, out var mValNum)) total += mValNum;
                else total += 1;
            }
            return total;
        }


        // ========== Proses 1 LM → isi DailyDelivery; JumlahTR dari kolom M ==========
        public DailyDelivery ProcessSingleLMToDailyDelivery_V3(
            IXLWorksheet ws,
            string rawLm,
            string inputType,
            out HashSet<string> doSet,
            out HashSet<string> nopolSet)
        {
            var lm = Clean_V2(rawLm);
            doSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            nopolSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            if (ws == null || string.IsNullOrEmpty(lm))
            {
                return new DailyDelivery
                {
                    Destination_Site = "",
                    Destination_Site_Name = "",
                    No_Vehicle = "",
                    Vehicle_Type_Name = "",
                    NoLM = lm,
                    JumlahLM = "0",
                    JumlahTR = "0",
                    Message = $"LM TIDAK DITEMUKAN: {lm}",
                    Status = "FAILED"
                };
            }

            int start = GetFirstDataRow_V2(ws);
            int last = ws.LastRowUsed()?.RowNumber() ?? start;

            int? firstRow = null;

            for (int r = start; r <= last; r++)
            {
                var lmCell = Clean_V2(ws.Cell(r, "L").GetString());
                if (!lmCell.Equals(lm, StringComparison.OrdinalIgnoreCase)) continue;

                firstRow ??= r;

                var nopol = Clean_V2(ws.Cell(r, "E").GetString());
                var doNo = Clean_V2(ws.Cell(r, "K").GetString());
                if (!string.IsNullOrEmpty(nopol)) nopolSet.Add(nopol);
                if (!string.IsNullOrEmpty(doNo)) doSet.Add(doNo);
            }

            if (firstRow == null)
            {
                return new DailyDelivery
                {
                    Destination_Site = "",
                    Destination_Site_Name = "",
                    No_Vehicle = "",
                    Vehicle_Type_Name = "",
                    NoLM = lm,
                    JumlahLM = "0",
                    JumlahTR = "0",
                    Message = $"LM TIDAK DITEMUKAN: {lm}",
                    Status = "FAILED"
                };
            }

            var row = firstRow.Value;
            var destSite = Clean_V2(ws.Cell(row, "C").GetString());
            var destSiteName = Clean_V2(ws.Cell(row, "D").GetString());
            var vehicleType = Clean_V2(ws.Cell(row, "G").GetString());
            var nopolFirst = nopolSet.FirstOrDefault() ?? "";

            bool typeOk = string.IsNullOrWhiteSpace(inputType) ||
                          vehicleType.Equals(inputType, StringComparison.OrdinalIgnoreCase);
            if (!typeOk)
            {
                return new DailyDelivery
                {
                    Destination_Site = destSite,
                    Destination_Site_Name = destSiteName,
                    No_Vehicle = nopolFirst,
                    Vehicle_Type_Name = vehicleType,
                    NoLM = lm,
                    JumlahLM = "0",
                    JumlahTR = "0",
                    Message = $"TYPE TIDAK COCOK untuk LM {lm}. Ekspektasi: {inputType}.",
                    Status = "FAILED"
                };
            }

            // JumlahTR dari kolom M
            var trCount = CountTR_Distinct_ForSingleLM(ws, lm, inputType);

            // JumlahLM per Vehicle Type — gunakan method yang SUDAH ADA di servicemu
            var perType = CountAllLMByVehicleType(ws);
            var jumlahLMPerType = perType.TryGetValue(vehicleType, out var cnt) ? cnt : 0;

            string message = "DATA CLOP";
            string status = "OK";
            if (doSet.Count == 0 && nopolSet.Count == 0)
            {
                message = $"LM {lm} TIDAK DITEMUKAN DI FILE";
                status = "FAILED";
            }
            else if (doSet.Count > 1)
            {
                message = "DO BERBEDA (dalam LM yang sama)";
                status = "FAILED";
            }
            else if (nopolSet.Count > 1)
            {
                message = "NOPOL BERBEDA (dalam LM yang sama)";
                status = "FAILED";
            }

            return new DailyDelivery
            {
                Destination_Site = destSite,
                Destination_Site_Name = destSiteName,
                No_Vehicle = nopolFirst,
                Vehicle_Type_Name = vehicleType,
                NoLM = lm,
                JumlahLM = jumlahLMPerType.ToString(),
                JumlahTR = trCount.ToString(),   // ← dari kolom M
                Message = message,
                Status = status
            };
        }

        // ========== Combine + Konsolidasi (kembalikan final list) ==========
        public List<DailyDelivery> CombineDailyDeliveryMessageStatus_V2(
     IList<DailyDelivery> items,
     IDictionary<string, HashSet<string>> doByLm,
     IDictionary<string, HashSet<string>> nopolByLm)
        {
            if (items == null || items.Count == 0)
                return new List<DailyDelivery>();

            // Kandidat yang tidak FAILED
            var candidates = items
                .Where(d => !string.Equals(d.Status, "FAILED", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (candidates.Count == 0)
            {
                foreach (var d in items)
                {
                    if (string.IsNullOrWhiteSpace(d.Message))
                        d.Message = "LM TIDAK DITEMUKAN";
                    d.Status = "FAILED";
                }
                return items.ToList();
            }

            // Cek konsistensi DO & NOPOL global
            var globalDO = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var globalNopol = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var d in candidates)
            {
                if (doByLm.TryGetValue(d.NoLM ?? string.Empty, out var dos))
                    foreach (var v in dos) globalDO.Add(v);

                if (nopolByLm.TryGetValue(d.NoLM ?? string.Empty, out var nps))
                    foreach (var v in nps) globalNopol.Add(v);
            }

            string finalMsg, finalStatus;
            if (globalDO.Count > 1)
            {
                finalMsg = "DO BERBEDA";
                finalStatus = "FAILED";
            }
            else if (globalNopol.Count > 1)
            {
                finalMsg = "NOPOL BERBEDA";
                finalStatus = "FAILED";
            }
            else
            {
                finalMsg = "DATA CLOP";
                finalStatus = "OK";
            }

            // Set message/status global dulu
            foreach (var d in candidates)
            {
                if (string.IsNullOrWhiteSpace(d.Message)) d.Message = finalMsg;
                d.Status = finalStatus;
            }

            // === ATURAN KHUSUS:
            // Kelompokkan item yang OK per (NOPOL, TYPE),
            // lalu SUM JumlahTR di dalam grup dan set ke SEMUA item di grup.
            // JumlahLM = "1" untuk SEMUA item di grup (1 kendaraan per grup).
            if (string.Equals(finalStatus, "OK", StringComparison.OrdinalIgnoreCase))
            {
                var okGroups = items
                    .Where(d => string.Equals(d.Status, "OK", StringComparison.OrdinalIgnoreCase))
                    .GroupBy(d => new
                    {
                        Nopol = d.No_Vehicle?.Trim() ?? string.Empty,
                        Type = d.Vehicle_Type_Name?.Trim() ?? string.Empty
                    });

                foreach (var grp in okGroups)
                {
                    var list = grp.OrderBy(d => d.NoLM ?? string.Empty, StringComparer.OrdinalIgnoreCase).ToList();
                    if (list.Count == 0) continue;

                    int sumTR = 0;
                    foreach (var it in list)
                    {
                        if (!int.TryParse((it.JumlahTR ?? "0").Trim(), out var t)) t = 0;
                        sumTR += t;
                    }

                    foreach (var it in list)
                    {
                        it.JumlahTR = sumTR.ToString(); // contoh: 60 + 2 = 62 → diset ke semua
                        it.JumlahLM = "1";              // sesuai rule: 1 per kendaraan/kelompok
                        it.Message = "DATA CLOP";
                        it.Status = "OK";
                    }
                }
            }

            return items.ToList();
        }



        // Hitung JUMLAH TR DISTINCT dari kolom M untuk 1 LM (+ optional filter Type)
        private int CountTR_Distinct_ForSingleLM(IXLWorksheet ws, string lm, string inputType)
        {
            int start = GetFirstDataRow_V2(ws);
            int last = ws.LastRowUsed()?.RowNumber() ?? start;

            var trSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            for (int r = start; r <= last; r++)
            {
                var lmCell = Clean_V2(ws.Cell(r, "L").GetString());
                if (!lmCell.Equals(lm, StringComparison.OrdinalIgnoreCase)) continue;

                var vtype = Clean_V2(ws.Cell(r, "G").GetString());
                if (!string.IsNullOrWhiteSpace(inputType) &&
                    !vtype.Equals(inputType, StringComparison.OrdinalIgnoreCase))
                    continue;

                var mVal = Clean_V2(ws.Cell(r, "M").GetString());
                if (string.IsNullOrWhiteSpace(mVal)) continue;

                // Jika ada format aneh, distandarkan dulu
                // contoh: buang spasi, zero-pad tidak perlu, dsb.
                trSet.Add(mVal);
            }

            return trSet.Count; // DISTINCT count
        }


    }







}