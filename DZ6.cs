using System;

interface IDocument
{
    void Open();
    string GetTypeName();
}

class PdfDocument : IDocument
{
    public void Open()
    {
        Console.WriteLine(">> PDF документ відкрито.");
    }

    public string GetTypeName() => "PDF документ";
}

class WordDocument : IDocument
{
    public void Open()
    {
        Console.WriteLine(">> Word документ відкрито.");
    }

    public string GetTypeName() => "Word документ";
}

abstract class Creator
{
    public abstract IDocument CreateDocument();

    public void ShowCreationInfo()
    {
        var doc = CreateDocument();
        Console.WriteLine("Створено: " + doc.GetTypeName());
        doc.Open();
        Console.WriteLine(new string('-', 40));
    }
}

class PdfCreator : Creator
{
    public override IDocument CreateDocument() => new PdfDocument();
}

class WordCreator : Creator
{
    public override IDocument CreateDocument() => new WordDocument();
}

class ProgramFM
{
    static void Main()
    {
        Console.WriteLine("=== Демонстрація шаблону Factory Method ===\n");

        Creator pdfFactory = new PdfCreator();
        Console.WriteLine("Фабрика: PdfCreator");
        pdfFactory.ShowCreationInfo();

        Creator wordFactory = new WordCreator();
        Console.WriteLine("Фабрика: WordCreator");
        wordFactory.ShowCreationInfo();

        Console.WriteLine("Натисніть Enter...");
        Console.ReadLine();
    }
}
