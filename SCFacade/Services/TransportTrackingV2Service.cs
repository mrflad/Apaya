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
            if (worksheet == null || inputLMList == null || !inputLMList.Any() || inputDataList == null || !inputDataList.Any())
                return new { Message = "Data tidak valid" };

            // ---------- Helpers ----------
            static string Norm(string? s) => (s ?? string.Empty).Trim();

            static decimal ParseQty(string? s)
            {
                if (string.IsNullOrWhiteSpace(s)) return 0m;
                s = s.Trim();
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d1)) return d1;
                var id = new System.Globalization.CultureInfo("id-ID");
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Any, id, out var d2)) return d2;
                var cleaned = s.Replace(".", "").Replace(",", ".");
                if (decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var d3)) return d3;
                return 0m;
            }
            static string FmtQty(decimal d) => d.ToString("0.########", System.Globalization.CultureInfo.InvariantCulture);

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
                var up = s.ToUpperInvariant();
                up = Regex.Replace(up, @"\s+", " ");
                return up;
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
                raw = raw ?? string.Empty;
                var rough = Regex
                    .Split(raw, @"[,\;\s/]+", RegexOptions.Compiled)
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .Select(NormNoKoliToken)
                    .ToList();

                var res = new List<string>();
                foreach (var t in rough)
                {
                    if (t.Contains('-'))
                    {
                        var exp = ExpandRangeToken(t).ToList();
                        if (exp.Count > 0) { res.AddRange(exp); continue; }
                    }
                    res.Add(t);
                }
                return res.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            }
            static List<string> ParseInitialTokens(string? raw)
            {
                raw = raw ?? string.Empty;
                return Regex
                    .Split(raw, @"[,\;/]+", RegexOptions.Compiled)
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

            // ---------- DETEKSI HEADER ----------
            int headerRow = Enumerable.Range(1, 100)
                .FirstOrDefault(r => worksheet.Cell(r, "A").GetString().Trim()
                    .Equals("Departure Site", StringComparison.OrdinalIgnoreCase));
            if (headerRow == 0) headerRow = 4;
            int startDataRow = headerRow + 1;

            // Kolom template (pakai XLHelper sesuai struktur Anda)
            int colLM = XLHelper.GetColumnNumberFromLetter("L");
            int colExternalDoc = XLHelper.GetColumnNumberFromLetter("M");
            int colItemNo = XLHelper.GetColumnNumberFromLetter("Q");
            int colQty = XLHelper.GetColumnNumberFromLetter("T"); // kolom T sesuai permintaan
            int colVehicleType = XLHelper.GetColumnNumberFromLetter("G");
            int colNoVehicle = XLHelper.GetColumnNumberFromLetter("E");
            int colDestSite = XLHelper.GetColumnNumberFromLetter("C");
            int colDestSiteName = XLHelper.GetColumnNumberFromLetter("D");

            // ---------- 1) Baca Excel ----------
            var excelRowsFiltered = new List<_ExcelRow>();
            var uniqueExternalDocNoExcel = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int row = startDataRow;
            while (!worksheet.Cell(row, 1).IsEmpty())
            {
                var lmNumber = Norm(worksheet.Cell(row, colLM).GetString());
                var externalDocNo = Norm(worksheet.Cell(row, colExternalDoc).GetString());
                var itemNo = Norm(worksheet.Cell(row, colItemNo).GetString());
                var qty = ParseQty(worksheet.Cell(row, colQty).GetString());

                if (!string.IsNullOrWhiteSpace(externalDocNo))
                    uniqueExternalDocNoExcel.Add(externalDocNo);

                if (!string.IsNullOrWhiteSpace(externalDocNo))
                {
                    excelRowsFiltered.Add(new _ExcelRow
                    {
                        LmNumber = lmNumber,
                        ExternalDocNo = externalDocNo,
                        ItemNo = itemNo,
                        Qty = qty,
                        VehicleType = Norm(worksheet.Cell(row, colVehicleType).GetString()),
                        NoVehicle = Norm(worksheet.Cell(row, colNoVehicle).GetString()),
                        DestSite = Norm(worksheet.Cell(row, colDestSite).GetString()),
                        DestSiteName = Norm(worksheet.Cell(row, colDestSiteName).GetString()),
                        RowNumber = row
                    });
                }

                row++;
            }
            int jumlahShipmentIdExcel = uniqueExternalDocNoExcel.Count;

            var excelItemTotalsByShipment = excelRowsFiltered
                .Where(r => !string.IsNullOrWhiteSpace(r.ExternalDocNo))
                .GroupBy(r => r.ExternalDocNo, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(
                    g => g.Key,
                    g => g.GroupBy(x => x.ItemNo, StringComparer.OrdinalIgnoreCase)
                          .ToDictionary(gg => gg.Key, gg => gg.Sum(x => x.Qty), StringComparer.OrdinalIgnoreCase),
                    StringComparer.OrdinalIgnoreCase);

            var excelRowsByShipment = excelRowsFiltered
                .GroupBy(r => r.ExternalDocNo, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.ToList(), StringComparer.OrdinalIgnoreCase);

            // ---------- 2) Model: kumpulkan baris (+ NoKoli & Initial) ----------
            var modelRowsByShipment = inputDataList
                .Where(m => !string.IsNullOrWhiteSpace(m.ShipmentId))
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
                    kv => kv.Value.GroupBy(x => x.ItemNo, StringComparer.OrdinalIgnoreCase)
                                  .ToDictionary(gg => gg.Key, gg => gg.Sum(x => x.Qty), StringComparer.OrdinalIgnoreCase),
                    StringComparer.OrdinalIgnoreCase);

            // -------- ADDED: Hitung total QTY Excel vs total QTY Model (global) --------
            decimal jumlahQtyExcel = excelItemTotalsByShipment
                .Values
                .SelectMany(dict => dict.Values)
                .Sum();

            decimal jumlahQtyModel = modelTotalsByShipment
                .Values
                .SelectMany(dict => dict.Values)
                .Sum();

            string matchQtyStatus = (jumlahQtyExcel == jumlahQtyModel) ? "1" : "0";

            // ---------- 4) Tentukan CLOP (total qty per ItemNo) ----------
            var reconciledShipmentIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var ship in excelItemTotalsByShipment.Keys)
            {
                if (!modelTotalsByShipment.TryGetValue(ship, out var modelTotals)) continue;
                if (DictQtyEqual(excelItemTotalsByShipment[ship], modelTotals))
                    reconciledShipmentIds.Add(ship);
            }

            // ---------- 5) Build supply per NoKoli & Initial (EXPAND tokens & SUM) ----------
            var supplyKoliPerShipment = new Dictionary<string, Dictionary<string, Dictionary<string, decimal>>>(StringComparer.OrdinalIgnoreCase);
            var supplyInitialPerShipment = new Dictionary<string, Dictionary<string, Dictionary<string, decimal>>>(StringComparer.OrdinalIgnoreCase);

            foreach (var kv in modelRowsByShipment)
            {
                var ship = kv.Key;
                if (!supplyKoliPerShipment.TryGetValue(ship, out var perShipKoli))
                {
                    perShipKoli = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);
                    supplyKoliPerShipment[ship] = perShipKoli;
                }
                if (!supplyInitialPerShipment.TryGetValue(ship, out var perShipInit))
                {
                    perShipInit = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);
                    supplyInitialPerShipment[ship] = perShipInit;
                }

                foreach (var mr in kv.Value)
                {
                    var tokens = (mr.KoliTokens != null && mr.KoliTokens.Count > 0)
                        ? mr.KoliTokens
                        : (!string.IsNullOrWhiteSpace(mr.NoKoli) ? new List<string> { mr.NoKoli } : new List<string>());

                    foreach (var t in tokens)
                    {
                        if (!perShipKoli.TryGetValue(t, out var itemDict))
                        {
                            itemDict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            perShipKoli[t] = itemDict;
                        }
                        if (!itemDict.TryGetValue(mr.ItemNo, out var cur)) cur = 0m;
                        itemDict[mr.ItemNo] = cur + mr.Qty;
                    }

                    var inits = (mr.InitTokens != null && mr.InitTokens.Count > 0)
                        ? mr.InitTokens
                        : (!string.IsNullOrWhiteSpace(mr.Initial) ? new List<string> { mr.Initial } : new List<string>());

                    foreach (var it in inits)
                    {
                        if (!perShipInit.TryGetValue(it, out var itemDict2))
                        {
                            itemDict2 = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            perShipInit[it] = itemDict2;
                        }
                        if (!itemDict2.TryGetValue(mr.ItemNo, out var cur2)) cur2 = 0m;
                        itemDict2[mr.ItemNo] = cur2 + mr.Qty;
                    }
                }
            }

            // ---------- 5b) Build supplyTotalsPerShipment (sum across item dict) ----------
            var supplyTotalsPerShipment = new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);
            foreach (var kv in supplyKoliPerShipment)
            {
                var ship = kv.Key;
                var dict = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                foreach (var noKoli in kv.Value.Keys)
                {
                    var itemDict = kv.Value[noKoli];
                    dict[noKoli] = itemDict.Values.Sum();
                }
                supplyTotalsPerShipment[ship] = dict;
            }

            // ---------- BUILD globalQtyPerKoli (decimal + formatted) ----------
            var globalQtyPerKoliDecimal = supplyTotalsPerShipment
                .SelectMany(kv => kv.Value.Select(k2 => new { NoKoli = k2.Key, Qty = k2.Value }))
                .GroupBy(x => x.NoKoli, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.Qty), StringComparer.OrdinalIgnoreCase);

            var globalQtyPerKoliFormatted = globalQtyPerKoliDecimal
                .ToDictionary(kv => kv.Key, kv => FmtQty(kv.Value), StringComparer.OrdinalIgnoreCase);

            // ---------- 6) Greedy pilih NoKoli & Initial that used (same as before) ----------
            var usedKoliPerShipment = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            var unusedKoliPerShipment = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            var usedInitPerShipment = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            var unusedInitPerShipment = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (var ship in modelRowsByShipment.Keys)
            {
                var demandKoli = excelItemTotalsByShipment.TryGetValue(ship, out var dK) ?
                                 dK.ToDictionary(k => k.Key, v => v.Value, StringComparer.OrdinalIgnoreCase) :
                                 new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                var demandInit = excelItemTotalsByShipment.TryGetValue(ship, out var dI) ?
                                 dI.ToDictionary(k => k.Key, v => v.Value, StringComparer.OrdinalIgnoreCase) :
                                 new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

                var supKoli = supplyKoliPerShipment.TryGetValue(ship, out var sK) ? sK : new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);
                var supInit = supplyInitialPerShipment.TryGetValue(ship, out var sI) ? sI : new Dictionary<string, Dictionary<string, decimal>>(StringComparer.OrdinalIgnoreCase);

                var selKoli = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var remainKoli = new HashSet<string>(supKoli.Keys, StringComparer.OrdinalIgnoreCase);

                if (reconciledShipmentIds.Contains(ship))
                {
                    while (demandKoli.Any(x => x.Value > 0))
                    {
                        string? best = null;
                        decimal coverBest = 0m;
                        foreach (var k in remainKoli)
                        {
                            var cover = 0m;
                            foreach (var it in supKoli[k])
                                if (demandKoli.TryGetValue(it.Key, out var need) && need > 0)
                                    cover += Math.Min(need, it.Value);
                            if (cover > coverBest) { coverBest = cover; best = k; }
                        }
                        if (best == null || coverBest == 0m) break;

                        selKoli.Add(best);
                        remainKoli.Remove(best);
                        foreach (var it in supKoli[best])
                            if (demandKoli.TryGetValue(it.Key, out var need) && need > 0)
                                demandKoli[it.Key] = Math.Max(0m, need - it.Value);
                    }
                    usedKoliPerShipment[ship] = selKoli;
                    unusedKoliPerShipment[ship] = new HashSet<string>(supKoli.Keys.Where(k => !selKoli.Contains(k)), StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    usedKoliPerShipment[ship] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    unusedKoliPerShipment[ship] = new HashSet<string>(supKoli.Keys, StringComparer.OrdinalIgnoreCase);
                }

                var selInit = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                var remainInit = new HashSet<string>(supInit.Keys, StringComparer.OrdinalIgnoreCase);

                if (reconciledShipmentIds.Contains(ship))
                {
                    while (demandInit.Any(x => x.Value > 0))
                    {
                        string? best = null;
                        decimal coverBest = 0m;
                        foreach (var k in remainInit)
                        {
                            var cover = 0m;
                            foreach (var it in supInit[k])
                                if (demandInit.TryGetValue(it.Key, out var need) && need > 0)
                                    cover += Math.Min(need, it.Value);
                            if (cover > coverBest) { coverBest = cover; best = k; }
                        }
                        if (best == null || coverBest == 0m) break;

                        selInit.Add(best);
                        remainInit.Remove(best);
                        foreach (var it in supInit[best])
                            if (demandInit.TryGetValue(it.Key, out var need) && need > 0)
                                demandInit[it.Key] = Math.Max(0m, need - it.Value);
                    }
                    usedInitPerShipment[ship] = selInit;
                    unusedInitPerShipment[ship] = new HashSet<string>(supInit.Keys.Where(k => !selInit.Contains(k)), StringComparer.OrdinalIgnoreCase);
                }
                else
                {
                    usedInitPerShipment[ship] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    unusedInitPerShipment[ship] = new HashSet<string>(supInit.Keys, StringComparer.OrdinalIgnoreCase);
                }
            }

            // ---------- 7) Ringkasan GLOBAL NoKoli & Initial ----------
            var noKoliCLOPSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var noKoliTidakCLOPSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var initialCLOPSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var initialTidakCLOPSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            int jumlahNoKoliCLOP = 0; // sesuai permintaan: tetap 0
            int jumlahNoKoliTidakCLOP = noKoliTidakCLOPSet.Count;
            int jumlahInitialCLOP = initialCLOPSet.Count;
            int jumlahInitialTidakCLOP = initialTidakCLOPSet.Count;

            // ---------- 8) Susun output detail ----------
            var dataCLOP = new List<ReturnHasilClop>();
            var itemClopStatus = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var jumlahTRCLOPStr = reconciledShipmentIds.Count.ToString();

            bool shipmentsMatch = (jumlahShipmentIdExcel == reconciledShipmentIds.Count);
            bool qtyMatch = (jumlahQtyExcel == jumlahQtyModel);
            string combinedMatch = (shipmentsMatch && qtyMatch) ? "1" : "0";

            foreach (var ship in reconciledShipmentIds)
            {
                if (!excelRowsByShipment.TryGetValue(ship, out var excelRows)) continue;
                foreach (var r in excelRows)
                {
                    List<_ModelRow> matched = new();
                    if (modelRowsByShipment.TryGetValue(ship, out var modelList))
                    {
                        matched = modelList
                            .Where(m => string.Equals(m.ItemNo, r.ItemNo, StringComparison.OrdinalIgnoreCase)
                                        && m.Qty == r.Qty)
                            .ToList();

                        if (!matched.Any())
                        {
                            matched = modelList
                                .Where(m => string.Equals(m.ItemNo, r.ItemNo, StringComparison.OrdinalIgnoreCase))
                                .ToList();
                        }
                    }

                    var koliTokens = new List<string>();
                    foreach (var mm in matched)
                    {
                        if (mm.KoliTokens != null && mm.KoliTokens.Count > 0)
                            koliTokens.AddRange(mm.KoliTokens);
                        else if (!string.IsNullOrWhiteSpace(mm.NoKoli))
                            koliTokens.Add(mm.NoKoli);
                    }
                    koliTokens = koliTokens
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Distinct(StringComparer.OrdinalIgnoreCase)
                        .OrderBy(x => x, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                    var initTokens = new List<string>();
                    foreach (var mm in matched)
                    {
                        if (mm.InitTokens != null && mm.InitTokens.Count > 0)
                            initTokens.AddRange(mm.InitTokens);
                        else if (!string.IsNullOrWhiteSpace(mm.Initial))
                            initTokens.Add(mm.Initial);
                    }
                    var initialForRow = initTokens.Any()
                        ? string.Join(",", initTokens.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase))
                        : string.Empty;

                    string key = $"{r.ExternalDocNo}|{r.ItemNo}";
                    string isClopForThisRow = (matched.Any(m => m.ItemNo.Equals(r.ItemNo, StringComparison.OrdinalIgnoreCase) && m.Qty == r.Qty)) ? "1" : "0";
                    itemClopStatus[key] = isClopForThisRow;

                    // ===== NEW: jika ada multiple NoKoli -> buat 1 baris per NoKoli (NoKoli satu-satu)
                    if (koliTokens.Any())
                    {
                        supplyTotalsPerShipment.TryGetValue(ship, out var totalsForShip);
                        supplyKoliPerShipment.TryGetValue(ship, out var supKoliDict);

                        foreach (var singleKoli in koliTokens)
                        {
                            string qtyPerKoliStr;

                            // 1) prefer globalQtyPerKoliDecimal if has entry
                            if (globalQtyPerKoliDecimal.TryGetValue(singleKoli, out var gVal))
                            {
                                qtyPerKoliStr = FmtQty(gVal);
                            }
                            // 2) else prefer totalsForShip[noKoli]
                            else if (totalsForShip != null && totalsForShip.TryGetValue(singleKoli, out var val))
                            {
                                qtyPerKoliStr = FmtQty(val);
                            }
                            // 3) else fallback to itemDict sum
                            else if (supKoliDict != null && supKoliDict.TryGetValue(singleKoli, out var itemDict))
                            {
                                qtyPerKoliStr = FmtQty(itemDict.Values.Sum());
                            }
                            else
                            {
                                // final fallback: 0
                                qtyPerKoliStr = FmtQty(0m);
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
                                NoKoli = singleKoli,
                                QtyPerKoli = qtyPerKoliStr,

                                JumlahInitial = jumlahInitialCLOP.ToString(),
                                Initial = initialForRow,

                                JumlahQTYExcel = FmtQty(jumlahQtyExcel),
                                JumlahQTYKoli = FmtQty(jumlahQtyModel)
                            });
                        }
                    }
                    else if (supplyTotalsPerShipment.TryGetValue(ship, out var totalsForShip) && totalsForShip.Any())
                    {
                        // Jika matched item tidak punya koliTokens, tapi supply memiliki daftar NoKoli untuk shipment ini:
                        // buat satu baris per NoKoli dari supplyTotalsPerShipment
                        foreach (var kvKoli in totalsForShip.OrderBy(k => k.Key, StringComparer.OrdinalIgnoreCase))
                        {
                            // prefer global if present
                            string qtyPerKoliStr = globalQtyPerKoliFormatted.TryGetValue(kvKoli.Key, out var gFmt) ? gFmt : FmtQty(kvKoli.Value);

                            dataCLOP.Add(new ReturnHasilClop
                            {
                                NoLM = r.LmNumber,
                                ExternalDocumentNo = r.ExternalDocNo,
                                ItemNo = r.ItemNo,
                                Qty = FmtQty(r.Qty),

                                JumlahTR = jumlahTRCLOPStr,
                                match = combinedMatch,

                                JumlahNoki = "0",
                                NoKoli = kvKoli.Key,
                                QtyPerKoli = qtyPerKoliStr,

                                JumlahInitial = jumlahInitialCLOP.ToString(),
                                Initial = initialForRow,

                                JumlahQTYExcel = FmtQty(jumlahQtyExcel),
                                JumlahQTYKoli = FmtQty(jumlahQtyModel)
                            });
                        }
                    }
                    else
                    {
                        // tidak ada NoKoli sama sekali → isi QtyPerKoli dengan sum of supplyTotalsPerShipment[ship] jika ada,
                        // else fallback ke jumlahQtyModel (agar tidak kosong)
                        string qtyPerKoliStr;
                        if (supplyTotalsPerShipment.TryGetValue(ship, out var sumsForShip) && sumsForShip != null && sumsForShip.Any())
                        {
                            var sumShip = sumsForShip.Values.Sum();
                            qtyPerKoliStr = FmtQty(sumShip);
                        }
                        else if (globalQtyPerKoliDecimal.Any())
                        {
                            // fallback: total global (sum across all noKoli) — last resort
                            var globalSum = globalQtyPerKoliDecimal.Values.Sum();
                            qtyPerKoliStr = FmtQty(globalSum);
                        }
                        else
                        {
                            qtyPerKoliStr = FmtQty(jumlahQtyModel);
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
                            NoKoli = string.Empty,
                            QtyPerKoli = qtyPerKoliStr,

                            JumlahInitial = jumlahInitialCLOP.ToString(),
                            Initial = initialForRow,

                            JumlahQTYExcel = FmtQty(jumlahQtyExcel),
                            JumlahQTYKoli = FmtQty(jumlahQtyModel)
                        });
                    }
                }
            }

            var dataTidakCLOP = new List<ReturnHasilTidakClop>();
            foreach (var kv in modelRowsByShipment)
            {
                var ship = kv.Key;
                if (reconciledShipmentIds.Contains(ship)) continue;

                var notUsedKoli = unusedKoliPerShipment.TryGetValue(ship, out var setK) ? setK.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList() : new List<string>();
                var notUsedInit = unusedInitPerShipment.TryGetValue(ship, out var setI) ? setI.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList() : new List<string>();

                foreach (var mr in kv.Value)
                {
                    dataTidakCLOP.Add(new ReturnHasilTidakClop
                    {
                        ShipmentId = ship,
                        ItemNo = mr.ItemNo,
                        TotalQty = FmtQty(mr.Qty),

                        JumlahKoliTidakClop = notUsedKoli.Count.ToString(),
                        NoKoliTidakClop = string.Join(",", notUsedKoli),

                        JumlahInitialTidakClop = notUsedInit.Count.ToString(),
                        InitialTidakClop = string.Join(",", notUsedInit)
                    });
                }
            }

            // ---------- 9) Ringkasan ----------
            int uniqueShipmentIdsModel = inputDataList
                .Select(x => x.ShipmentId)
                .Where(x => !string.IsNullOrWhiteSpace(x))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            int jumlahShipmentIdCLOP = reconciledShipmentIds.Count;
            string matchStatus = combinedMatch;

            foreach (var item in dataCLOP)
            {
                item.match = matchStatus;
                item.JumlahTR = jumlahShipmentIdCLOP.ToString();
            }

            var itemClopStatusList = itemClopStatus
                .OrderBy(kv => kv.Key, StringComparer.OrdinalIgnoreCase)
                .Select(kv => new { Key = kv.Key, IsClop = kv.Value })
                .ToList();

            // --- siapkan struktur QtyPerKoli untuk dikembalikan ke client
            var supplyQtyPerKoliForReturn = supplyTotalsPerShipment
                .ToDictionary(
                    kv => kv.Key, // ShipmentId
                    kv => kv.Value
                            .OrderBy(k2 => k2.Key, StringComparer.OrdinalIgnoreCase)
                            .Select(k2 => new
                            {
                                NoKoli = k2.Key,
                                QtyPerKoli = FmtQty(k2.Value)
                            })
                            .ToList(),
                    StringComparer.OrdinalIgnoreCase
                );

            var globalQtyPerKoli = globalQtyPerKoliFormatted; // already formatted mapping

            return new
            {
                StartDataRow = startDataRow,
                JumlahShipmentIdExcel = jumlahShipmentIdExcel,
                JumlahShipmentIdModel = uniqueShipmentIdsModel,
                JumlahShipmentIdCLOP = jumlahShipmentIdCLOP,
                JumlahTRCLOP = jumlahShipmentIdCLOP,
                Match = matchStatus, // combined match: shipmentIds CLOP && qty match

                // --- tambahan qty-check global
                JumlahQtyExcel = FmtQty(jumlahQtyExcel),
                JumlahQtyModel = FmtQty(jumlahQtyModel),
                MatchQty = matchQtyStatus,

                JumlahDataCLOP = dataCLOP.Count,
                JumlahDataTidakCLOP = dataTidakCLOP.Count,
                DataCLOP = dataCLOP,
                DataTidakCLOP = dataTidakCLOP,

                ReconciledShipmentIds = reconciledShipmentIds.ToList(),

                // === Ringkasan GLOBAL NoKoli & Initial
                JumlahNoKoliCLOP = jumlahNoKoliCLOP,
                NoKoliCLOP = noKoliCLOPSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
                JumlahNoKoliTidakCLOP = jumlahNoKoliTidakCLOP,
                NoKoliTidakCLOP = noKoliTidakCLOPSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),

                JumlahInitialCLOP = jumlahInitialCLOP,
                InitialCLOP = initialCLOPSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),
                JumlahInitialTidakCLOP = jumlahInitialTidakCLOP,
                InitialTidakCLOP = initialTidakCLOPSet.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList(),

                // ADDED: status CLOP per item (ExternalDocumentNo|ItemNo => "1"/"0")
                ItemClopStatus = itemClopStatusList,

                // Per shipment: list of { NoKoli, QtyPerKoli }
                QtyPerKoliPerShipment = supplyQtyPerKoliForReturn,

                // Global agregasi per NoKoli (NoKoli -> totalQty across all shipments), Qty already formatted
                GlobalQtyPerKoli = globalQtyPerKoli
            };
        }



        // ------- kelas internal (taruh di file yang sama jika belum ada) -------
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
            public string NoKoli { get; set; } = string.Empty;      // primary key per koli (untuk grouping supply)
            public string Initial { get; set; } = string.Empty;     // primary key per initial (untuk grouping supply)
            public List<string> KoliTokens { get; set; } = new();   // kalau NoKoli berupa list/range (untuk display/debug)
            public List<string> InitTokens { get; set; } = new();   // jika Initial berisi multi token (untuk display/debug)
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