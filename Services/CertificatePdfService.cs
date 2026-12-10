
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace EduHub.Services
{
    public class CertificatePdfService
    {
        public byte[] GenerateCertificate(
            string studentName,
            string courseName,
            string instructorName,
            DateTime issuedAt)
        {
            QuestPDF.Settings.License =
                LicenseType.Community;

            var englishDate = issuedAt.ToString(
                "dd MMMM yyyy",
                CultureInfo.InvariantCulture
            );

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(40);
                    page.PageColor(Colors.White);

                    page.DefaultTextStyle(style =>
                        style.FontFamily("Lato")
                    );

                    page.Content()
                        .Border(5)
                        .BorderColor(Colors.Blue.Darken2)
                        .Padding(30)
                        .Column(column =>
                        {
                            column.Spacing(20);

                            column.Item()
                                .AlignCenter()
                                .Text("EDUHUB")
                                .FontSize(22)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item()
                                .AlignCenter()
                                .Text("Certificate of Completion")
                                .FontSize(32)
                                .Bold();

                            column.Item()
                                .AlignCenter()
                                .Text("This certificate is proudly presented to")
                                .FontSize(16);

                            column.Item()
                                .AlignCenter()
                                .Text(studentName)
                                .FontSize(28)
                                .Bold()
                                .FontColor(Colors.Blue.Darken2);

                            column.Item()
                                .AlignCenter()
                                .Text("For successfully completing the course")
                                .FontSize(16);

                            column.Item()
                                .AlignCenter()
                                .Text(courseName)
                                .FontSize(23)
                                .Bold();

                            column.Item()
                                .AlignCenter()
                                .Text($"Instructor: {instructorName}")
                                .FontSize(16);

                            column.Item()
                                .AlignCenter()
                                .Text($"Issued on: {englishDate}")
                                .FontSize(14);
                        });
                });
            });

            return pdf.GeneratePdf();
        }
    }
}
