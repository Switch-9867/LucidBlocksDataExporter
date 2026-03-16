using System.Data;

namespace LucidBlocksDataExporter
{
    internal class Program
    {
        private static DataManager data;
        private static readonly string CSV_OUTPUT_PATH = Path.GetFullPath("ingredients.csv");

        static void Main(string[] args)
        {
            data = new DataManager();

            string csv = data.ToCsvString();
            File.WriteAllText(CSV_OUTPUT_PATH, csv);
            Console.WriteLine("========== BEGIN CSV ==========");
            Console.Write(csv);
            Console.WriteLine("========== END CSV ==========");
            Console.WriteLine($"CSV written to: {CSV_OUTPUT_PATH}");
        }
    }
}
