using System.Collections.Generic;

namespace RandomCharacter
{
    // Attested Old Norse names (sagas, rune stones) in normalized Old Norse spelling (þ, ð, á, ö, æ; nominative -r).
    // "|" marks where a compound name splits into its two elements. A roll is usually a real name; sometimes it joins
    // the first element of one real compound to the second element of another of the same set. About 30% also get a
    // patronymic from a real man's name (Ketilsson, Ulfsdottir) when it fits.
    static partial class Names
    {
        static readonly string[] Male = {
            "Úlfr", "Björn", "Leifr", "Ormr", "Kolr", "Grímr", "Oddr", "Geirr", "Arnr", "Sveinn", "Hrafn", "Brandr", "Álfr", "Dagr", "Ketill",
            "Hákon", "Ragnarr", "Gunn|arr", "Haraldr", "Hálfdan", "Eiríkr", "Óláfr", "Knútr", "Sigurðr", "Ívarr", "Egill", "Njáll", "Skeggi", "Snorri",
            "Hrólfr", "Óttarr", "Þórir", "Bárðr", "Atli", "Haki", "Högni", "Höskuldr", "Kári", "Kjartan", "Bolli", "Flosi", "Gísli", "Grettir",
            "Hjalti", "Hörðr", "Ljótr", "Mörðr", "Özurr", "Starkaðr", "Styrr", "Tosti", "Vagn", "Ósvífr", "Torfi", "Alrekr", "Hárekr", "Þor|steinn",
            "Þor|valdr", "Þor|geirr", "Þor|kell", "Þor|björn", "Þor|finnr", "Þor|móðr", "Þor|grímr", "Þor|ólfr", "Þor|brandr", "Stein|arr",
            "Arn|björn", "Arn|grímr", "Arn|kell", "Arn|ólfr", "Ás|björn", "Ás|geirr", "Ás|grímr", "Ás|mundr", "Ás|valdr", "Ás|ólfr", "Gunn|björn",
            "Gunn|laugr", "Gunn|steinn", "Hall|björn", "Hall|steinn", "Hall|dórr", "Hall|varðr", "Hall|kell", "Hall|grímr", "Ing|varr", "Ing|ólfr",
            "Ketil|björn", "Sig|mundr", "Sig|valdi", "Sig|tryggr", "Sig|hvatr", "Víg|fúss", "Ey|steinn", "Ey|ólfr", "Ey|vindr", "Grím|kell",
            "Kol|beinn", "Kol|skeggr", "Rand|verr", "Rögn|valdr", "Sól|mundr", "Stein|þórr", "Þrándr", "Úlf|ljótr", "Úlf|kell", "Val|garðr",
            "Bjarn|ólfr", "Hjör|leifr", "Hrafn|kell", "Geir|mundr", "Geir|steinn", "Odd|björn", "Svein|björn", "Þórðr", "Her|jólfr", "Frey|steinn",
            "Guð|mundr", "Guð|brandr", "Guð|leifr", "Jör|undr", "Hró|aldr", "Einarr", "Helgi", "Bjarni", "Finnr", "Ari", "Áki", "Erlingr", "Magnús",
            "Sverrir", "Tryggvi", "Fróði", "Bragi", "Kormákr", "Héðinn", "Gizurr", "Ingjaldr", "Ás|kell", "Önundr", "Hreiðarr", "Ey|mundr", "Þór|oddr",
            "Aghi", "Agmundr", "Agnarr", "Álfarr", "Álfríkr", "Álfvin", "Algautr", "Anundr", "Arn|finnr", "Arn|steinn", "Arnviðr", "Arnórr", "Arn|þórr",
            "Auðun", "Aðalsteinn", "Birgir", "Bjartr", "Brynjarr", "Búi", "Dagfinnr", "Eileifr", "Eindriði", "Erlendr", "Fastúlfr", "Friðþjófr",
            "Fólki", "Gauti", "Gautstafr", "Gulbrandr", "Gunni", "Gunn|valdr", "Guðini", "Guðormr", "Guðþormr", "Halli", "Hallr", "Hall|þórr",
            "Harðaknútr", "Haukr", "Hemingr", "Her|leifr", "Hildingr", "Hjálmarr", "Hró|arr", "Hróðgeirr", "Hróðulfr", "Hróðvaldr", "Hugleikr",
            "Hámundr", "Hávarðr", "Hólmgeirr", "Ingi", "Ingimárr", "Jóarr", "Jósteinn", "Karl", "Kálfr", "Kóri", "Magni", "Mundi", "Odd|geirr",
            "Odd|varr", "Ragnvaldr", "Randúlfr", "Ráðúlfr", "Rúni", "Sig|steinn", "Sindri", "Stein|grímr", "Steinn", "Stigr", "Sturla", "Styrmir",
            "Stáli", "Stígandr", "Sumarliði", "Sundri", "Suni", "Sveinungr", "Sölvi", "Tófi", "Tóki", "Uni", "Valdimárr", "Valþjófr", "Vetrliði",
            "Vébjörn", "Végarðr", "Vémundr", "Vígi", "Víkingr", "Yngvarr", "Áleifr", "Árni", "Ásketill", "Ölvir", "Þróndr", "Þórarinn", "Þorfastr",
            "Þorgnýr", "Þorgísl", "Þorketill", "Þor|leifr", "Þorleikr" };
        static readonly string[] Female = {
            "Ása", "Tófa", "Yrsa", "Helga", "Þóra", "Hlíf", "Eir", "Gyða", "Hildr", "Unnr", "Auðr", "Bera", "Dalla", "Edda", "Gróa", "Katla", "Sæunn",
            "Þuríðr", "Gerðr", "Halla", "Gunn|hildr", "Ragn|hildr", "Álf|hildr", "Svan|hildr", "Bryn|hildr", "Úlf|hildr", "Hall|gerðr", "Þor|gerðr",
            "Val|gerðr", "Ás|gerðr", "Hall|veig", "Rann|veig", "Sól|veig", "Vig|dís", "Ás|dís", "Her|dís", "Þór|dís", "Frey|dís", "Guð|rún",
            "Sig|rún", "Jór|unn", "Ing|unn", "Stein|unn", "Þór|unn", "Berg|ljót", "Berg|þóra", "Ingi|björg", "Ragn|fríðr", "Gunn|vör", "Her|vör",
            "Odd|ný", "Dag|ný", "Sig|ný", "Ás|laug", "Kol|finna", "Þjóð|hildr", "Arn|óra", "Ást|ríðr", "Sig|ríðr", "Ingi|ríðr", "Est|ríðr", "Guð|ný",
            "Hall|dóra", "Þor|katla", "Þor|laug", "Guð|laug", "Úlf|rún", "Yngvildr", "Inga", "Álöf", "Borg|hildr", "Hjör|dís", "Ás|hildr",
            "Þor|björg", "Hróð|ný", "Þor|ný",
            "Arn|björg", "Birna", "Björg", "Borg|ný", "Brynja", "Bóthildr", "Dagmær", "Dag|rún", "Eydís", "Eyvör", "Fríða", "Grímhildr", "Gulla",
            "Gunna", "Gunn|björg", "Guð|björg", "Guðleif", "Guð|ríðr", "Hall|björg", "Hall|þóra", "Herleif", "Hildigunnr", "Hrafnhildr", "Hrefna",
            "Hreiðunn", "Hólmfríðr", "Ingi|gerðr", "Ingvildr", "Iðunn", "Ketillaug", "Ketilríðr", "Kolbrún", "Magnhildr", "Málmfríðr", "Odd|björg",
            "Odd|rún", "Ragna", "Ragn|björg", "Ragnheiðr", "Rúna", "Salbjörg", "Saldís", "Val|dís", "Ás|ný", "Ásta", "Ólaug", "Þor|fríðr", "Þorgunnr",
            "Þór|hildr", "Þor|veig", "Þorví", "Þýri" };

        // two pools: [0] the list above, [1] it plus NamesExtended. Each roll uses one, half and half.
        sealed class Pool { public string[] Names; public List<string> Heads = new List<string>(), Tails = new List<string>(); }
        static Pool[] male, female;

        static Pool MakePool(string[] names) { var p = new Pool { Names = names }; Split(names, p.Heads, p.Tails); return p; }

        static void Init()
        {
            if (male != null) return;
            male = new[] { MakePool(Male), MakePool(Concat(Male, MaleExt)) };
            female = new[] { MakePool(Female), MakePool(Concat(Female, FemaleExt)) };
        }

        static string[] Concat(string[] a, string[] b) { var c = new string[a.Length + b.Length]; a.CopyTo(c, 0); b.CopyTo(c, a.Length); return c; }
        static Pool Pick(System.Random r, bool fem) { Init(); return (fem ? female : male)[r.Next(2)]; }

        static void Split(string[] names, List<string> heads, List<string> tails)
        {
            foreach (var n in names)
            {
                int i = n.IndexOf('|'); if (i < 0) continue;
                heads.Add(n.Substring(0, i)); tails.Add(n.Substring(i + 1));
            }
        }

        static string Plain(string n) => n.Replace("|", "");
        static bool Vowel(char c) => "aeiouyáéíóúýöæøAEIOUYÁÉÍÓÚÝÖÆØ".IndexOf(c) >= 0;

        static string Given(System.Random r, bool female)
        {
            var pool = Pick(r, female); var real = pool.Names;
            if (r.NextDouble() < 0.75) return Plain(real[r.Next(real.Length)]);
            var heads = pool.Heads; var tails = pool.Tails;
            for (int tries = 0; tries < 40; tries++)
            {
                string h = heads[r.Next(heads.Count)], t = tails[r.Next(tails.Count)];
                if (string.Equals(h, t, System.StringComparison.OrdinalIgnoreCase)) continue;
                if (Vowel(h[h.Length - 1]) && Vowel(t[0])) continue;
                string n = h + t;
                if (n.Length > 10) continue;
                return n;
            }
            return Plain(real[r.Next(real.Length)]);
        }

        static string Patronym(System.Random r, bool female)
        {
            var fathers = Pick(r, false).Names;
            return Genitive(Plain(fathers[r.Next(fathers.Length)])) + (female ? "dóttir" : "son");
        }

        // the father's name in the genitive, simplified: Snorri -> Snorra, Sigurðr -> Sigurðar, Gunnarr -> Gunnars,
        // Sveinn -> Sveins, Ketill -> Ketils, Úlfr -> Úlfs, Hrafn -> Hrafns
        static readonly Dictionary<string, string> Irregular = new Dictionary<string, string> {
            { "Björn", "Bjarnar" }, { "Arnr", "Arnar" }, { "Hákon", "Hákonar" }, { "Hálfdan", "Hálfdanar" }, { "Mörðr", "Marðar" },
            { "Hörðr", "Harðar" }, { "Þórðr", "Þórðar" }, { "Þrándr", "Þrándar" } };

        static string Genitive(string f)
        {
            if (Irregular.TryGetValue(f, out var g)) return g;
            string Cut(int k) => f.Substring(0, f.Length - k);
            if (f.EndsWith("i")) return Cut(1) + "a";
            if (f.EndsWith("ðr")) return Cut(1) + "ar";
            if (f.EndsWith("rr") || f.EndsWith("nn") || f.EndsWith("ll")) return Cut(1) + "s";
            if (f.EndsWith("r") && !Vowel(f[f.Length - 2])) return Cut(1) + "s";
            if (f.EndsWith("ir")) return Cut(1) + "s";
            return f.EndsWith("s") ? f : f + "s";
        }

        public static string Make(System.Random r, bool female)
        {
            for (int tries = 0; tries < 40; tries++)
            {
                string n = Given(r, female);
                if (r.NextDouble() < 0.3) { string full = n + " " + Patronym(r, female); if (full.Length <= 15) n = full; }
                if (n.Length < 3 || n.Length > 15) continue;
                if (!PlayerProfile.HaveProfile(n.ToLower())) return n;
            }
            return "Wanderer" + r.Next(100, 999);
        }
    }
}
