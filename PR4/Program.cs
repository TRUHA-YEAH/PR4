#nullable disable
using System;

namespace DocumentManagement
{
    public abstract class Document
    {
        public abstract void Open();
    }

    public class Report : Document
    {
        public override void Open()
        {
            Console.WriteLine("Opening Report document...");
        }
    }

    public class Resume : Document
    {
        public override void Open()
        {
            Console.WriteLine("Opening Resume document...");
        }
    }

    public class Letter : Document
    {
        public override void Open()
        {
            Console.WriteLine("Opening Letter document...");
        }
    }

    public class Invoice : Document
    {
        public override void Open()
        {
            Console.WriteLine("Opening Invoice document...");
        }
    }

    public abstract class DocumentCreator
    {
        public abstract Document CreateDocument();
    }

    public class ReportCreator : DocumentCreator
    {
        public override Document CreateDocument()
        {
            return new Report();
        }
    }

    public class ResumeCreator : DocumentCreator
    {
        public override Document CreateDocument()
        {
            return new Resume();
        }
    }

    public class LetterCreator : DocumentCreator
    {
        public override Document CreateDocument()
        {
            return new Letter();
        }
    }

    public class InvoiceCreator : DocumentCreator
    {
        public override Document CreateDocument()
        {
            return new Invoice();
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Select document type to create:");
            Console.WriteLine("1. Report");
            Console.WriteLine("2. Resume");
            Console.WriteLine("3. Letter");
            Console.WriteLine("4. Invoice");

            string choice = Console.ReadLine();
            DocumentCreator creator = null;

            switch (choice)
            {
                case "1":
                    creator = new ReportCreator();
                    break;
                case "2":
                    creator = new ResumeCreator();
                    break;
                case "3":
                    creator = new LetterCreator();
                    break;
                case "4":
                    creator = new InvoiceCreator();
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            if (creator != null)
            {
                Document doc = creator.CreateDocument();
                doc.Open();
            }

            Console.ReadKey();
        }
    }
}