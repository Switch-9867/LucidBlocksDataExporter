
using LiteDB;
using System.Security.AccessControl;
using System.Text.RegularExpressions;

namespace LucidBlocksDataExporter
{
    public class Ingredient
    {

        public IngredientType Type { get; set; }

        [BsonId] 
        public int Id { get; set; }

        public string InternalName { get; set; }
        public string DisplayName { get; set; }
        public List<string> Tags { get; set; } = new List<string>();
        public int StackSize { get; set; }
        public int MaxDurability { get; set; }

        public float Energy { get; set; }
        public float Clay { get; set; }
        public float Phlegm { get; set; }
        public float Mercury { get; set; }
        public float Aqua { get; set; }
        public float Utility { get; set; }
        public float Danger { get; set; }
        public float Wearability { get; set; }
        public float Rank { get; set; }
        public float Bias { get; set; }
        public float Faith { get; set; }

        internal static Ingredient FromDataFile(string file)
        {

            Ingredient ingredient = new Ingredient();

            string[] lines = File.ReadAllLines(file);
            foreach (string line in lines) 
            {
                if(string.IsNullOrEmpty(line)) continue;

                if(line.StartsWith("[gd_resource type=\""))
                {
                    var match = Regex.Match(line, @"type=""([^""]+)""");
                    string typeString = match.Groups[1].Value;

                    IngredientType ingredientType;
                    Enum.TryParse<IngredientType>(typeString, true, out ingredientType);

                    ingredient.Type = ingredientType;
                    continue;
                }

                if (line.Contains('='))
                {
                    var segs = line.Split('=');
                    if(segs.Length == 2)
                    {
                        string key = segs[0].Trim();
                        string value = segs[1].Trim();

                        switch (key)
                        {
                            case "energy":
                                ingredient.Energy = ParseFloat(value);
                                break;
                            case "tags":
                                ingredient.Tags = ParseTags(value);
                                break;
                            case "clay":
                                ingredient.Clay = ParseFloat(value);
                                break;
                            case "phlegm":
                                ingredient.Phlegm = ParseFloat(value);
                                break;
                            case "mercury":
                                ingredient.Mercury = ParseFloat(value);
                                break;
                            case "aqua":
                                ingredient.Aqua = ParseFloat(value);
                                break;
                            case "utility":
                                ingredient.Utility = ParseFloat(value);
                                break;
                            case "danger":
                                ingredient.Danger = ParseFloat(value);
                                break;
                            case "wearability":
                                ingredient.Wearability = ParseFloat(value);
                                break;
                            case "rank":
                                ingredient.Rank = ParseFloat(value);
                                break;
                            case "bias":
                                ingredient.Bias = ParseFloat(value);
                                break;
                            case "faith":
                                ingredient.Faith = ParseFloat(value);
                                break;
                            case "id":
                                ingredient.Id = ParseInt(value);
                                break;
                            case "display_name":
                                ingredient.DisplayName = ParseString(value);
                                break;
                            case "internal_name":
                                ingredient.InternalName = ParseString(value);
                                break;
                            case "stack_size":
                                ingredient.StackSize = ParseInt(value);
                                break;
                            case "max_durability":
                                ingredient.MaxDurability = ParseInt(value);
                                break;
                        }
                        
                        continue;
                    }
                    //Console.WriteLine($"Ignoring line due to exessive segments: {line}");
                    continue;
                }
                //Console.WriteLine($"Ignoring line due to missing '=': {line}");
                continue;
            }

            return ingredient;
        }

        // internal_name = "blaster glove"
        private static string ParseString(string value)
        {
            return value.Trim('"');
        }

        //eg: ["cold", "fluff"]
        private static List<string> ParseTags(string value)
        {
            var tags = new List<string>();

            var rawTags = value.Trim('[', ']').Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var tag in rawTags)
            {
                tags.Add(tag.Trim('"'));
            }

            return tags;
        }

        private static float ParseFloat(string value)
        {
            float outFloat;
            float.TryParse(value, out outFloat);
            return outFloat;
        }
        private static int ParseInt(string value)
        {
            int outInt;
            int.TryParse(value, out outInt);
            return outInt;
        }
    }

    public enum IngredientType
    {
        Item,
        Block,
    }
}