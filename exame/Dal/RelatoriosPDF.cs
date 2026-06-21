using exame.Dal;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Data;

namespace exame
{
    public static class RelatorioPdf
    {
        static RelatorioPdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;
        }

        public static void GerarRelatorioBilhetes(string caminhoArquivo)
        {
            DataTable dados = BilheteDal.TodosBilhetesRelatorio();
            GerarRelatorio(caminhoArquivo, "Relatório de Bilhetes", dados);
        }

        public static void GerarRelatorioSessoes(string caminhoArquivo)
        {
            DataTable dados = SessaoDal.TodosSessao();
            GerarRelatorio(caminhoArquivo, "Relatório de Sessões", dados);
        }

        private static void GerarRelatorio(string caminhoArquivo, string titulo, DataTable dados)
        {
            var corPrimaria = "#2C3E50";
            var corSecundaria = "#ECF0F1";
            var corBranco = Colors.White;
            var corBorda = "#BDC3C7";

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(9).FontFamily("Arial"));

                    page.Header().Column(col =>
                    {
                        col.Item().Background(corPrimaria).Padding(15).Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text("Instituto Politécnico").FontSize(10).FontColor(corBranco);
                                c.Item().Text(titulo).FontSize(18).Bold().FontColor(corBranco);
                            });

                            row.ConstantItem(150).AlignRight().Column(c =>
                            {
                                c.Item().Text($"Data: {DateTime.Now:dd/MM/yyyy}").FontSize(9).FontColor(corBranco);
                                c.Item().Text($"Hora: {DateTime.Now:HH:mm}").FontSize(9).FontColor(corBranco);
                            });
                        });

                        col.Item().PaddingTop(10);
                    });

                    page.Content().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            foreach (DataColumn dc in dados.Columns)
                                columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            foreach (DataColumn dc in dados.Columns)
                            {
                                header.Cell()
                                    .Background(corPrimaria)
                                    .Padding(8)
                                    .Text(dc.ColumnName)
                                    .FontColor(corBranco)
                                    .Bold()
                                    .FontSize(9);
                            }
                        });

                        int linhaIndex = 0;
                        foreach (DataRow row in dados.Rows)
                        {
                            string corFundo = linhaIndex % 2 == 0 ? corBranco : corSecundaria;

                            foreach (var item in row.ItemArray)
                            {
                                table.Cell()
                                    .Background(corFundo)
                                    .BorderBottom(1).BorderColor(corBorda)
                                    .Padding(6)
                                    .Text(item?.ToString() ?? "-")
                                    .FontSize(8.5f);
                            }
                            linhaIndex++;
                        }
                    });

                    page.Footer().Column(col =>
                    {
                        col.Item().PaddingTop(10).LineHorizontal(1).LineColor(corBorda);
                        col.Item().PaddingTop(5).Row(row =>
                        {
                            row.RelativeItem().Text($"Total de registos: {dados.Rows.Count}").FontSize(8);

                            row.RelativeItem().AlignRight().Text(x =>
                            {
                                x.Span("Página ").FontSize(8);
                                x.CurrentPageNumber().FontSize(8);
                                x.Span(" de ").FontSize(8);
                                x.TotalPages().FontSize(8);
                            });
                        });
                    });
                });
            })
            .GeneratePdf(caminhoArquivo);
        }
    }
}