
using LiteDB;
using System.ComponentModel;
using System.Reflection.PortableExecutable;

namespace LucidBlocksDataExporter
{
    internal class DataManager
    {
        public List<Ingredient> Ingredients => IngredientDB.FindAll().ToList();

        private LiteDatabase database;
        private ILiteCollection<Ingredient> IngredientDB;

        public DataManager()
        {

            database = new LiteDatabase("ingredients.db");
            IngredientDB = database.GetCollection<Ingredient>("Ingredients");

            bool needLoadData = false;

            if (IngredientDB.Count() < 1) needLoadData = true;
            else
            {
                Console.WriteLine("Existing data found, delete old data and reaquire? (y/N)");
                var k = Console.ReadLine();
                if (k.ToLower() == "y") { needLoadData = true; }
                else { Console.WriteLine("Skipping Loading Data..."); }
            }

            if (needLoadData)
            {
                Console.WriteLine($"Clearing DB...");
                Console.WriteLine($"{IngredientDB.DeleteAll()} records deleted...");

                string dataDir = PromptDataDir();
                List<string> dataFiles = GetIngredientFiles(dataDir);
                Console.WriteLine($"Found {dataFiles.Count} Files...");

                foreach (string file in dataFiles)
                {
                    string filenameNoExtension = Path.GetFileNameWithoutExtension(file);
                    Console.WriteLine($"Parsing {filenameNoExtension}");

                    Ingredient i = Ingredient.FromDataFile(file);
                    IngredientDB.Upsert(i);
                }
            }

            Console.WriteLine("Cleaning up database...");
            Clean();
        }

        private void Clean()
        {
            IngredientDB.DeleteMany(x => string.IsNullOrEmpty(x.InternalName));
        }

        private string PromptDataDir()
        {

            Console.WriteLine("Please provide a path to a decompiled folder of lucid blocks.");
            string str = Console.ReadLine();
            string path = SanitizeFolderPath(str);
            if (!Directory.Exists(path)) { Console.WriteLine("Directory does not exist"); throw new DirectoryNotFoundException(path); }

            return path;
        }

        private static string SanitizeFolderPath(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentException("Path is empty.");

            // Trim whitespace
            input = input.Trim();

            // Remove surrounding quotes if present
            if (input.StartsWith("\"") && input.EndsWith("\""))
                input = input.Substring(1, input.Length - 2);

            // Normalize path
            string fullPath = Path.GetFullPath(input);

            // Check invalid characters
            if (fullPath.IndexOfAny(Path.GetInvalidPathChars()) >= 0)
                throw new ArgumentException("Path contains invalid characters.");

            return fullPath;
        }

        private List<string> GetIngredientFiles(string rootDir)
        {
            Console.WriteLine("Locating data files...");
            string dataDir = Path.Combine(rootDir, "main", "items", "data");
            return Directory.EnumerateFiles(dataDir, "*.tres", SearchOption.AllDirectories).ToList();
        }

        internal string ToCsvString()
        {
            var docs = IngredientDB.FindAll().ToList();
            if (docs.Count == 0) return "";

            var sb = new System.Text.StringBuilder();

            // 1. Grab the properties exactly once using Reflection. 
            // This locks in our order so columns and data never shuffle.
            var properties = docs[0].GetType().GetProperties();

            // 2. Build the Header using the fixed property names
            var headers = properties.Select(p => p.Name);
            sb.AppendLine(string.Join(",", headers));

            // 3. Build the rows
            foreach (var item in docs)
            {
                var rowValues = new System.Collections.Generic.List<string>();

                // Loop through our locked-in properties
                foreach (var prop in properties)
                {
                    var val = prop.GetValue(item);

                    if (val == null)
                    {
                        rowValues.Add("");
                    }
                    // Handle your List<string> Tags (or any list/array)
                    else if (val is System.Collections.IEnumerable enumerable && !(val is string))
                    {
                        var items = enumerable.Cast<object>().Select(x => x.ToString());
                        var arrayString = string.Join(", ", items);
                        rowValues.Add($"\"{arrayString}\"");
                    }
                    // Handle regular strings (and escape any quotes inside them so the CSV doesn't break)
                    else if (val is string str)
                    {
                        rowValues.Add($"\"{str.Replace("\"", "\"\"")}\"");
                    }
                    // Numbers, Booleans, and other types
                    else
                    {
                        rowValues.Add(val.ToString());
                    }
                }

                sb.AppendLine(string.Join(",", rowValues));
            }

            return sb.ToString();
        }

    }
}