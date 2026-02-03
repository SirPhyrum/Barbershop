using Barber.Application.Extensions;
using Barber.Application.UseCases.Billings.Reports.Pdf.Colors;
using Barber.Application.UseCases.Billings.Reports.Pdf.Fonts;
using Barber.Domain.Entities;
using Barber.Domain.Enums;
using Barber.Domain.Repositories.Billings;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using System.Reflection;

namespace Barber.Application.UseCases.Billings.Reports.Excel
{
    public class ReportBillingsPdfUseCase : IReportBillingsPdfUseCase
    {
        private readonly IBillingsReadOnlyRepository _repository;

        private const int HEIGHT_ROW_BILLING_TABLE = 20;//altura padrão da celula
        private const string CURRENCY_SYMBOL = "R$";

        public ReportBillingsPdfUseCase(IBillingsReadOnlyRepository repository)
        {
            _repository = repository;

            GlobalFontSettings.FontResolver = new ExpensesReportFontResolver();
        }

        public async Task<byte[]> Excecute(int week, int year)
        {
            var billings = await _repository.FilterByWeek(week, year);//pega o que vai ser passado pro PDF

            if (billings.Count == 0)
                return [];

            var document = CreateDocument(week, year);

            var page = CreatePage(document);

            CreateHeaderWithProfilePhotoAndName(page);
            var totalBillings = billings.Where(billing => billing.Status == Status.Paid).Sum(billing => billing.Amount);
            CreateTotalSpentSection(page, week, year, totalBillings);

            foreach (var billing in billings)
            {
                var table = CreateBillingTable(page);

                var row = table.AddRow();
                row.Height = HEIGHT_ROW_BILLING_TABLE;//diferente do addCollumn("") que se passa o tamanho direto na declaração, o row tem seu tamanho configurado por row.Height

                AddBillingTitle(row.Cells[0], billing.ServiceName);
                AddBillingClient(row.Cells[1], billing.ClientName);
                AddHeaderForAmount(row.Cells[3]);

                row = table.AddRow();
                row.Height = HEIGHT_ROW_BILLING_TABLE;

                row.Cells[0].AddParagraph(billing.Date.ToString("dddd, dd/MM/yyyy"));
                row.Cells[0].Format.LeftIndent = 15;
                SetStyleBaseForBillingInformation(row.Cells[0]);

                row.Cells[1].AddParagraph(billing.Date.ToString("t"));
                SetStyleBaseForBillingInformation(row.Cells[1]);

                AddPaymentMethod(row.Cells[2], billing);

                AddAmountForBilling(row.Cells[3], billing.Amount, billing.Status);

                var row2 = table.AddRow();
                row2.Height = HEIGHT_ROW_BILLING_TABLE;

                row2.Cells[0].AddParagraph($"{ResourceReportMessages.BARBER_NAME}: {billing.BarberName}");
                SetStyleBaseForBillingInformation(row2.Cells[0]);
                row2.Cells[0].Format.LeftIndent = 15;

                row2.Cells[1].AddParagraph($"{ResourceReportMessages.CREATED_AT}: {billing.CreatedAt.ToString("dd/MM/yyyy")}");
                SetStyleBaseForBillingInformation(row2.Cells[1]);
                row2.Cells[1].MergeRight = 1;

                row.Cells[3].MergeDown = 1;

                if (string.IsNullOrWhiteSpace(billing.Notes) == false)
                {
                    row = table.AddRow();
                    row.Height = HEIGHT_ROW_BILLING_TABLE;

                    AddNotesForBilling(row.Cells[0], billing);
                    row.Cells[3].Shading.Color = ColorsHelper.WHITE;
                }

                AddWhiteSpace(table);
            }

            return RenderDocument(document);
        }

        private Document CreateDocument(int week, int year)
        {
            var document = new Document();
            document.Info.Title = $"{ResourceReportMessages.BILLINGS_FOR} {ResourceReportMessages.WEEK} {week} - {year}";
            document.Info.Author = "Thiago Fernandes";

            var style = document.Styles["Normal"];
            style!.Font.Name = FontHelper.DEFAULT_FONT;

            return document;
        }

        private Section CreatePage(Document document)
        {
            var section = document.AddSection();//cria a página
            section.PageSetup = document.DefaultPageSetup.Clone();

            section.PageSetup.PageFormat = PageFormat.A4;

            section.PageSetup.LeftMargin = 40;
            section.PageSetup.RightMargin = 40;
            section.PageSetup.TopMargin = 80;
            section.PageSetup.BottomMargin = 80;

            return section;
        }

        private byte[] RenderDocument(Document document)
        {
            var renderer = new PdfDocumentRenderer
            {
                Document = document
            };

            renderer.RenderDocument();

            using var file = new MemoryStream();
            renderer.PdfDocument.Save(file);

            return file.ToArray();
        }

        private void CreateHeaderWithProfilePhotoAndName(Section page)
        {
            var table = page.AddTable();//o cabeçalho vai ter a foto e um texto ao lado, então vai ser usado como uma tabela, com a foto em uma celula e o texto na outra
            table.AddColumn();//coluna 1
            table.AddColumn("300");//coluna 2 com tamanho configurado em pixels

            var row = table.AddRow();//linha 1

            var assembly = Assembly.GetExecutingAssembly();//pega o endereço do projeto, no caso o de application
            var directoryName = Path.GetDirectoryName(assembly.Location);//passa o endereço para string
            var pathFile = Path.Combine(directoryName!, "Logo", "logo.png");//Path.Combine ajusta o formato do diretório corretamente independente da syntaxe aceita pelo OS. concatena o endereço do projeto + endereço da pasta dentro do projeto + nome do arquivo
            row.Cells[0].AddImage(pathFile);//para funcionar precisa ir na propriedade da imagem no projeto e secionar a opção de "Copiar para o diretório de saída: sempre copiar"

            row.Cells[1].AddParagraph("Hey, Thiago Fernandes!");
            row.Cells[1].Format.Font = new Font { Name = FontHelper.RALEWAY_BLACK, Size = 16 };
            row.Cells[1].VerticalAlignment = MigraDoc.DocumentObjectModel.Tables.VerticalAlignment.Center;
        }

        private void CreateTotalSpentSection(Section page, int week, int year, Decimal totalExpenses)
        {
            var paragraph = page.AddParagraph();
            paragraph.Format.SpaceAfter = "40";
            paragraph.Format.SpaceBefore = "40";

            var title = string.Format(ResourceReportMessages.TOTAL_BILLED_IN_WEEK, week, year);//string.Format pega o ResourceReportMessages.TOTAL_BILLED_IN_WEEK e coloca os valores dos parâmetros no lugar dos índices {0} e {1}

            paragraph.AddFormattedText(title, new Font { Name = FontHelper.RALEWAY_REGULAR, Size = 15 });
            paragraph.AddLineBreak();

            paragraph.AddFormattedText($"{totalExpenses} {CURRENCY_SYMBOL}", new Font { Name = FontHelper.WORKSANS_BLACK, Size = 50 });

        }

        private Table CreateBillingTable(Section page)
        {
            var table = page.AddTable();

            table.AddColumn("195").Format.Alignment = ParagraphAlignment.Left;
            table.AddColumn("80").Format.Alignment = ParagraphAlignment.Center;
            table.AddColumn("120").Format.Alignment = ParagraphAlignment.Center;
            table.AddColumn("120").Format.Alignment = ParagraphAlignment.Right;

            return table;
        }

        private void AddBillingTitle(Cell cell, string billingTitle)
        {
            cell.AddParagraph(billingTitle);
            cell.Format.Font = new Font { Name = FontHelper.RALEWAY_BLACK, Size = 12, Color = ColorsHelper.BLACK };
            cell.Shading.Color = ColorsHelper.RED_LIGHT;
            cell.VerticalAlignment = VerticalAlignment.Center;
            cell.Format.LeftIndent = 15;
        }
        private void AddBillingClient(Cell cell, string billingClient)
        {
            cell.AddParagraph(billingClient);
            cell.Format.Font = new Font { Name = FontHelper.RALEWAY_REGULAR, Size = 11, Color = ColorsHelper.BLACK };
            cell.Shading.Color = ColorsHelper.RED_LIGHT;
            cell.VerticalAlignment = VerticalAlignment.Center;
            cell.MergeRight = 1;
        }

        private void AddHeaderForAmount(Cell cell)
        {
            cell.AddParagraph(ResourceReportMessages.AMOUNT);
            cell.Format.Font = new Font { Name = FontHelper.RALEWAY_BLACK, Size = 12, Color = ColorsHelper.WHITE };
            cell.Shading.Color = ColorsHelper.RED_DARK;
            cell.VerticalAlignment = VerticalAlignment.Center;
        }

        private void SetStyleBaseForBillingInformation(Cell cell)
        {
            cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 11, Color = ColorsHelper.BLACK };
            cell.Shading.Color = ColorsHelper.GREEN_DARK;
            cell.VerticalAlignment = VerticalAlignment.Center;
        }

        private void AddPaymentMethod(Cell cell, Billing billing)
        {
            if (billing.Status == Status.Canceled)
            {
                cell.AddParagraph(billing.Status.StatusString());
                cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 11, Color = ColorsHelper.RED_DARK };
            }
            else
            {
                cell.AddParagraph(billing.PaymentMethod.PaymentMethodString());
                cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 11, Color = ColorsHelper.BLACK };
            }
            cell.Shading.Color = ColorsHelper.GREEN_DARK;
            cell.VerticalAlignment = VerticalAlignment.Center;
        }
        private void AddAmountForBilling(Cell cell, decimal amount, Status status)
        {
            if (status == Status.Canceled)
            {
                cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 14, Color = ColorsHelper.RED_DARK };
            }
            else
            {
                cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 14, Color = ColorsHelper.BLACK };
            }
            cell.AddParagraph($"{amount} {CURRENCY_SYMBOL}");
            cell.Shading.Color = ColorsHelper.WHITE;
            cell.VerticalAlignment = VerticalAlignment.Center;
        }

        private void AddNotesForBilling(Cell cell, Billing billing)
        {
            cell.AddParagraph(billing.Notes!);
            cell.Format.Font = new Font { Name = FontHelper.WORKSANS_REGULAR, Size = 9, Color = ColorsHelper.BLACK };
            cell.Shading.Color = ColorsHelper.GREEN_LIGHT;
            cell.VerticalAlignment = VerticalAlignment.Center;
            cell.MergeRight = 2;
            cell.Format.LeftIndent = 15;
        }

        private void AddWhiteSpace(Table table)
        {
            var row = table.AddRow();
            row.Height = 30;
            row.Borders.Visible = false;
        }

    }
}
