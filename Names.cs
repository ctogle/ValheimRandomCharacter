using System.Collections.Generic;

namespace RandomCharacter
{
    // Attested Old Norse names (sagas, rune stones) in normalized Old Norse spelling (þ, ð, á, ö, æ; nominative -r).
    // "|" marks where a compound name splits into its two elements. A roll is usually a real name; sometimes it joins
    // the first element of one real compound to the second element of another of the same set. About 30% also get a
    // patronymic from a real man's name (Ketilsson, Ulfsdottir) when it fits.
    static class Names
    {
        static readonly string[] Male = {
            "Úlfr", "Björn", "Leifr", "Ormr", "Kolr", "Grímr", "Oddr", "Geirr", "Arnr", "Sveinn", "Hrafn", "Brandr", "Álfr", "Dagr", "Ketill", "Hákon",
            "Ragnarr", "Gunnarr", "Haraldr", "Hálfdan", "Eiríkr", "Óláfr", "Knútr", "Sigurðr", "Ívarr", "Egill", "Njáll", "Skeggi", "Snorri", "Hrólfr",
            "Eyvindr", "Óttarr", "Þórir", "Bárðr", "Atli", "Haki", "Högni", "Höskuldr", "Kári", "Kjartan", "Bolli", "Flosi", "Gísli", "Grettir",
            "Hjalti", "Hörðr", "Ljótr", "Mörðr", "Özurr", "Starkaðr", "Styrr", "Tosti", "Vagn", "Ósvífr", "Torfi", "Alrekr", "Hárekr",
            "Þor|steinn", "Þor|valdr", "Þor|geirr", "Þor|kell", "Þor|björn", "Þor|finnr", "Þor|móðr", "Þor|grímr", "Þor|ólfr", "Þor|brandr",
            "Stein|arr", "Arn|björn", "Arn|grímr", "Arn|kell", "Arn|ólfr", "Ás|björn", "Ás|geirr", "Ás|grímr", "Ás|mundr", "Ás|valdr", "Ás|ólfr",
            "Gunn|björn", "Gunn|laugr", "Gunn|steinn", "Hall|björn", "Hall|steinn", "Hall|dórr", "Hall|varðr", "Hall|kell", "Hall|grímr", "Ing|varr", "Ing|ólfr",
            "Ketil|björn", "Sig|mundr", "Sig|valdi", "Sig|tryggr", "Sig|hvatr", "Víga|lundr", "Víg|fúss", "Ey|steinn", "Ey|ólfr", "Ey|vindr", "Grím|kell",
            "Kol|beinn", "Kol|skeggr", "Rand|verr", "Rögn|valdr", "Sól|mundr", "Stein|þórr", "Þránd|arr", "Úlf|ljótr", "Úlf|kell", "Val|garðr",
            "Bjarn|ólfr", "Hjör|leifr", "Hrafn|kell", "Geir|mundr", "Geir|steinn", "Odd|björn", "Orm|steinn", "Svein|björn", "Þórð|arr", "Her|jólfr",
            "Frey|steinn", "Guð|mundr", "Guð|brandr", "Guð|leifr", "Jör|undr", "Ás|mundr", "Hró|aldr" };
        static readonly string[] Female = {
            "Ása", "Tófa", "Sigríðr", "Ingiríðr", "Yrsa", "Helga", "Þóra", "Hlíf", "Ragna", "Ástríðr", "Eir", "Gyða", "Hildr", "Unnr", "Auðr",
            "Bera", "Dalla", "Edda", "Freydís", "Gróa", "Guðrún", "Gunnhildr", "Hallgerðr", "Hallveig", "Jórunn", "Katla", "Ljúfa", "Ragnhildr",
            "Rannveig", "Signý", "Sæunn", "Þuríðr", "Þorgerðr", "Valgerðr", "Vigdís", "Álfhildr", "Arnóra", "Ásdís", "Ásgerðr", "Áslaug",
            "Bergljót", "Bergþóra", "Brynhildr", "Dagný", "Estríðr", "Gerðr", "Gunnvör", "Halla", "Herdís", "Hervör", "Ingibjörg",
            "Ingunn", "Kolfinna", "Oddný", "Ragnfríðr", "Sigrún", "Sólveig", "Steinunn", "Svanhildr", "Þórdís", "Þórunn", "Þjóðhildr", "Úlfhildr",
            "Gunn|hildr", "Ragn|hildr", "Álf|hildr", "Svan|hildr", "Bryn|hildr", "Úlf|hildr", "Hall|gerðr", "Þor|gerðr", "Val|gerðr", "Ás|gerðr",
            "Hall|veig", "Rann|veig", "Sól|veig", "Víg|dís", "Ás|dís", "Her|dís", "Þór|dís", "Frey|dís", "Guð|rún", "Sig|rún", "Jór|unn",
            "Ing|unn", "Stein|unn", "Þór|unn", "Berg|ljót", "Berg|þóra", "Ingi|björg", "Ragn|fríðr", "Gunn|vör", "Her|vör", "Odd|ný", "Dag|ný",
            "Sig|ný", "Ás|laug", "Kol|finna", "Þjóð|hildr", "Arn|óra", "Ást|ríðr", "Sig|ríðr", "Ingi|ríðr", "Est|ríðr", "Guð|ný", "Hall|dóra",
            "Þór|katla", "Þór|laug", "Guð|laug", "Úlf|rún", "Hall|ný" };

        static List<string> mHead, mTail, fHead, fTail, plain;

        static void Init()
        {
            if (mHead != null) return;
            mHead = new List<string>(); mTail = new List<string>(); fHead = new List<string>(); fTail = new List<string>();
            Split(Male, mHead, mTail); Split(Female, fHead, fTail);
        }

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
            Init();
            var real = female ? Female : Male;
            if (r.NextDouble() < 0.75) return Plain(real[r.Next(real.Length)]);
            var heads = female ? fHead : mHead; var tails = female ? fTail : mTail;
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
            return Genitive(Plain(Male[r.Next(Male.Length)])) + (female ? "dóttir" : "son");
        }

        // the father's name in the genitive, simplified: Snorri -> Snorra, Sigurðr -> Sigurðar, Gunnarr -> Gunnars,
        // Sveinn -> Sveins, Ketill -> Ketils, Úlfr -> Úlfs, Hrafn -> Hrafns
        static string Genitive(string f)
        {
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
