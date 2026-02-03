using PdfSharp.Fonts;
using System.Reflection;

namespace Barber.Application.UseCases.Billings.Reports.Pdf.Fonts
{
    public class ExpensesReportFontResolver : IFontResolver
    {
        public byte[]? GetFont(string faceName)
        {
            var stream = ReadFontFile(faceName);//pega o endereço da fonte

            if (stream is null)
                stream = ReadFontFile(FontHelper.DEFAULT_FONT);//caso a fonte selecionada anteriormente seja nula, pega a fonte padrão configurada no FontHelper

            var length = (int)stream!.Length;//pega a quantidade de bytes da stream

            var data = new byte[length];//instancia um array de bytes do tamanho exato da stream

            stream.Read(buffer: data, offset: 0, count: length);//buffer é o array de bytes onde será guardada a stream, offset é em qual posição do array vai ser iniciado a contar, count é quantos bytes vão ser gravados

            return data;

        }

        public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
        {
            return new FontResolverInfo(familyName);//se ignora a função e devolve só a fonte padrão, as fontes são baixadas e a especificação da fonte é feita pelo método ReadFontFile
        }

        private Stream? ReadFontFile(string fontName)//retorna o endereço da fonte
        {
            var assembly = Assembly.GetExecutingAssembly();

            return assembly.GetManifestResourceStream($"Barber.Application.UseCases.Billings.Reports.Pdf.Fonts.{fontName}.ttf");
        }
    }
}
