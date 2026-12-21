using System.IO.Compression;
using System.Security;
using System.Text;
using Microsoft.Extensions.Localization;
using MYAcademy_AirBnB.Dtos.ReservationDtos;
using MYAcademy_AirBnB.Localization;
using MYAcademy_AirBnB.Services.Abstract;

namespace MYAcademy_AirBnB.Services.Concrete
{
    // Bonus: rezervasyonları Excel (.xlsx) olarak dışa aktarır.
    // Harici paket kullanılmadan, .xlsx dosyasının iç yapısı (Office Open XML) elle üretilir:
    // .xlsx aslında birkaç XML dosyası içeren bir zip arşividir.
    public class ReportService : IReportService
    {
        private readonly IStringLocalizer<SharedResource> _l;

        public ReportService(IStringLocalizer<SharedResource> localizer)
        {
            _l = localizer;
        }

        public byte[] CreateReservationExcel(List<ResultReservationDto> reservations, string title)
        {
            var headers = new[]
            {
                _l["Rezervasyon No"].Value, _l["Müşteri"].Value, _l["E-posta"].Value, _l["Konaklama"].Value, _l["Bölge"].Value,
                _l["Giriş"].Value, _l["Çıkış"].Value, _l["Gece"].Value, _l["Kişi"].Value, _l["Gecelik fiyat"].Value,
                _l["Toplam tutar"].Value, _l["Durum"].Value, _l["Ödeme"].Value, _l["Oluşturulma"].Value
            };

            var sheet = new StringBuilder();
            sheet.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            sheet.Append("<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            sheet.Append("<cols><col min=\"1\" max=\"1\" width=\"14\" customWidth=\"1\"/><col min=\"2\" max=\"5\" width=\"26\" customWidth=\"1\"/><col min=\"6\" max=\"14\" width=\"15\" customWidth=\"1\"/></cols>");
            sheet.Append("<sheetData>");

            int row = 1;
            sheet.Append($"<row r=\"{row}\">{Text(1, row, title, 2)}</row>");
            row += 2;
            sheet.Append($"<row r=\"{row}\">");
            for (int c = 0; c < headers.Length; c++) sheet.Append(Text(c + 1, row, headers[c], 1));
            sheet.Append("</row>");

            foreach (var r in reservations)
            {
                row++;
                sheet.Append($"<row r=\"{row}\">");
                sheet.Append(Text(1, row, "#" + (r.ReservationId.Length > 6 ? r.ReservationId[^6..].ToUpperInvariant() : r.ReservationId)));
                sheet.Append(Text(2, row, r.CustomerName));
                sheet.Append(Text(3, row, r.CustomerEmail ?? ""));
                sheet.Append(Text(4, row, r.HouseTitle));
                sheet.Append(Text(5, row, r.DistrictName));
                sheet.Append(Text(6, row, r.CheckInDate.ToString("dd.MM.yyyy")));
                sheet.Append(Text(7, row, r.CheckOutDate.ToString("dd.MM.yyyy")));
                sheet.Append(Number(8, row, r.NightCount));
                sheet.Append(Number(9, row, r.GuestCount));
                sheet.Append(Number(10, row, r.PricePerNight, 3));
                sheet.Append(Number(11, row, r.TotalPrice, 3));
                sheet.Append(Text(12, row, _l[Helpers.UiHelper.EnumText(r.Status)]));
                sheet.Append(Text(13, row, _l[Helpers.UiHelper.EnumText(r.PaymentStatus)]));
                sheet.Append(Text(14, row, r.CreatedDate.ToLocalTime().ToString("dd.MM.yyyy HH:mm")));
                sheet.Append("</row>");
            }

            // Toplam satırı
            row += 2;
            sheet.Append($"<row r=\"{row}\">{Text(10, row, _l["Toplam"], 1)}{Number(11, row, reservations.Where(x => x.Status != Enums.ReservationStatus.Canceled).Sum(x => x.TotalPrice), 4)}</row>");
            sheet.Append("</sheetData></worksheet>");

            using var ms = new MemoryStream();
            using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
            {
                Add(zip, "[Content_Types].xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/xl/workbook.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml\"/><Override PartName=\"/xl/worksheets/sheet1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml\"/><Override PartName=\"/xl/styles.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml\"/></Types>");
                Add(zip, "_rels/.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"xl/workbook.xml\"/></Relationships>");
                Add(zip, "xl/workbook.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"Rezervasyonlar\" sheetId=\"1\" r:id=\"rId1\"/></sheets></workbook>");
                Add(zip, "xl/_rels/workbook.xml.rels",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet\" Target=\"worksheets/sheet1.xml\"/><Relationship Id=\"rId2\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles\" Target=\"styles.xml\"/></Relationships>");
                // Stiller: 0 normal, 1 kalın başlık, 2 büyük başlık, 3 para (#,##0), 4 kalın para
                Add(zip, "xl/styles.xml",
                    "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><numFmts count=\"1\"><numFmt numFmtId=\"164\" formatCode=\"#,##0 &quot;₺&quot;\"/></numFmts><fonts count=\"3\"><font><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/></font><font><b/><sz val=\"14\"/><name val=\"Calibri\"/></font></fonts><fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFFBF3E6\"/></patternFill></fill></fills><borders count=\"1\"><border/></borders><cellStyleXfs count=\"1\"><xf/></cellStyleXfs><cellXfs count=\"5\"><xf/><xf fontId=\"1\" fillId=\"2\" applyFont=\"1\" applyFill=\"1\"/><xf fontId=\"2\" applyFont=\"1\"/><xf numFmtId=\"164\" applyNumberFormat=\"1\"/><xf numFmtId=\"164\" fontId=\"1\" applyNumberFormat=\"1\" applyFont=\"1\"/></cellXfs></styleSheet>");
                Add(zip, "xl/worksheets/sheet1.xml", sheet.ToString());
            }
            return ms.ToArray();
        }

        private static string Col(int index)
        {
            var name = "";
            while (index > 0) { var m = (index - 1) % 26; name = (char)('A' + m) + name; index = (index - m) / 26; }
            return name;
        }

        private static string Text(int col, int row, string value, int style = 0)
            => $"<c r=\"{Col(col)}{row}\" t=\"inlineStr\"{(style > 0 ? $" s=\"{style}\"" : "")}><is><t>{SecurityElement.Escape(value ?? "")}</t></is></c>";

        private static string Number(int col, int row, decimal value, int style = 0)
            => $"<c r=\"{Col(col)}{row}\"{(style > 0 ? $" s=\"{style}\"" : "")}><v>{value.ToString(System.Globalization.CultureInfo.InvariantCulture)}</v></c>";

        private static void Add(ZipArchive zip, string path, string content)
        {
            var entry = zip.CreateEntry(path, CompressionLevel.Optimal);
            using var writer = new StreamWriter(entry.Open(), new UTF8Encoding(false));
            writer.Write(content);
        }
    }
}
