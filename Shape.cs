using System.Collections.Generic;
using System.Globalization;
using HarmonyLib;
using UnityEngine;

namespace RandomCharacter
{
    // The body-shape sliders. Each scales bones of the player skeleton (bone length runs along local Y, girth is X/Z,
    // as exported from the game files), except Height, which stretches the whole model on Y. Ranges are the ones that
    // looked sensible in the offline viewer.
    public static class Shape
    {
        public enum Mode { Height, Girth, Length, Uniform }
        public class Def
        {
            public string Name; public string[] Bones; public Mode Mode; public float Lo, Hi; public bool InPanel;
            public float Neutral => (1 - Lo) / (Hi - Lo);
            public float Factor(float t) => Mathf.Lerp(Lo, Hi, t);
        }
        static readonly string[] Arms = { "LeftArm", "LeftForeArm", "RightArm", "RightForeArm" };
        static readonly string[] Legs = { "LeftUpLeg", "LeftLeg", "RightUpLeg", "RightLeg" };

        public static readonly Def[] Defs = {
            new Def { Name = "Height", Mode = Mode.Height, Lo = 0.92f, Hi = 1.08f, InPanel = true },
            new Def { Name = "Build", Bones = new[] { "Spine", "Spine1", "Spine2", "LeftArm", "RightArm", "LeftUpLeg", "RightUpLeg" }, Mode = Mode.Girth, Lo = 0.88f, Hi = 1.15f, InPanel = true },
            new Def { Name = "Belly", Bones = new[] { "Spine" }, Mode = Mode.Girth, Lo = 0.85f, Hi = 1.35f, InPanel = true },
            new Def { Name = "Chest", Bones = new[] { "Spine2" }, Mode = Mode.Girth, Lo = 0.88f, Hi = 1.2f },
            new Def { Name = "Shoulders", Bones = new[] { "LeftShoulder", "RightShoulder" }, Mode = Mode.Length, Lo = 0.85f, Hi = 1.3f, InPanel = true },
            new Def { Name = "Legs", Bones = Legs, Mode = Mode.Length, Lo = 0.75f, Hi = 1.12f, InPanel = true },
            new Def { Name = "Arms", Bones = Arms, Mode = Mode.Length, Lo = 0.85f, Hi = 1.12f },
            new Def { Name = "Arm girth", Bones = Arms, Mode = Mode.Girth, Lo = 0.85f, Hi = 1.3f },
            new Def { Name = "Leg girth", Bones = Legs, Mode = Mode.Girth, Lo = 0.85f, Hi = 1.3f },
            new Def { Name = "Neck", Bones = new[] { "Neck" }, Mode = Mode.Length, Lo = 0.8f, Hi = 1.25f },
            new Def { Name = "Head", Bones = new[] { "Head" }, Mode = Mode.Uniform, Lo = 0.9f, Hi = 1.12f, InPanel = true },
        };
        public static int Index(string name) { for (int i = 0; i < Defs.Length; i++) if (Defs[i].Name == name) return i; return -1; }

        public const string Key = "RandomCharacter.shape";
        public static readonly int ZKey = Key.GetStableHashCode();

        // factors, "Name=1.000;..." (by name, so the list can grow without breaking saved characters)
        public static string Pack(float[] f)
        {
            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < Defs.Length; i++) sb.Append(Defs[i].Name).Append('=').Append(f[i].ToString("0.000", CultureInfo.InvariantCulture)).Append(';');
            return sb.ToString();
        }

        public static float[] Unpack(string s)
        {
            var f = new float[Defs.Length]; for (int i = 0; i < f.Length; i++) f[i] = 1;
            if (string.IsNullOrEmpty(s)) return f;
            foreach (var part in s.Split(';'))
            {
                int e = part.IndexOf('='); if (e < 0) continue;
                int i = Index(part.Substring(0, e));
                if (i >= 0 && float.TryParse(part.Substring(e + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var v))
                    f[i] = Mathf.Clamp(v, Defs[i].Lo, Defs[i].Hi);
            }
            return f;
        }
    }

    // Applies the shape every frame after the Animator: each shaped bone gets its own scale; the bones under it get the
    // inverse in their own axes (approximate for a rotated child), so a broad chest doesn't mean huge hands. Shorter
    // or longer legs move the model down or up by the change in leg length, so the feet stay on the ground. Only the
    // model changes: the collider, camera and movement don't. The owner's values come from its saved custom data and
    // are published on its ZDO; everyone else reads them from the ZDO (all 1 if absent).
    public class BodyShape : MonoBehaviour
    {
        static readonly AccessTools.FieldRef<Character, GameObject> VisualRef = AccessTools.FieldRefAccess<Character, GameObject>("m_visual");

        Player player; ZNetView nview; Transform vis;
        Vector3 baseScale, basePos; float legLen;            // the model's own scale/position and its leg length (model space), at rest
        readonly Dictionary<string, Transform> bones = new Dictionary<string, Transform>();
        readonly Dictionary<Transform, Vector3> rest = new Dictionary<Transform, Vector3>();
        readonly Dictionary<Transform, Vector3> own = new Dictionary<Transform, Vector3>();
        readonly List<Transform> touched = new List<Transform>();
        string lastPacked; float[] f; bool shaped;

        void Awake() { player = GetComponent<Player>(); nview = GetComponent<ZNetView>(); }

        bool Setup()
        {
            if (vis != null) return true;
            var v = player != null ? VisualRef(player) : null; if (v == null) return false;
            vis = v.transform; baseScale = vis.localScale; basePos = vis.localPosition;
            foreach (var t in vis.GetComponentsInChildren<Transform>(true)) if (!bones.ContainsKey(t.name)) bones[t.name] = t;
            if (bones.TryGetValue("LeftUpLeg", out var a) && bones.TryGetValue("LeftLeg", out var b) && bones.TryGetValue("LeftFoot", out var c))
            {
                Vector3 pa = transform.InverseTransformPoint(a.position), pb = transform.InverseTransformPoint(b.position), pc = transform.InverseTransformPoint(c.position);
                legLen = (Vector3.Distance(pa, pb) + Vector3.Distance(pb, pc)) / Mathf.Max(1e-4f, vis.localScale.y);
            }
            return true;
        }

        // the shape as loaded from the save: put back if something clears m_customData afterwards (ServerCharacters'
        // first-join template does m_customData.Clear(), which would reset the body to default)
        internal string loaded;

        [HarmonyPatch(typeof(Player), nameof(Player.Load))]
        static class PlayerLoad
        {
            static void Postfix(Player __instance)
            {
                if (__instance.m_customData.TryGetValue(Shape.Key, out var s) && !string.IsNullOrEmpty(s))
                {
                    var bs = __instance.GetComponent<BodyShape>() ?? __instance.gameObject.AddComponent<BodyShape>();
                    bs.loaded = s;
                }
            }
        }

        string Packed()
        {
            bool valid = nview != null && nview.IsValid();
            if (!valid || nview.IsOwner())
            {
                if (!player.m_customData.ContainsKey(Shape.Key) && !string.IsNullOrEmpty(loaded))
                {
                    player.m_customData[Shape.Key] = loaded;
                    Debug.Log("[RandomCharacter] body shape was cleared from the character data (server template?); restored");
                }
                player.m_customData.TryGetValue(Shape.Key, out var s);
                if (valid && s != null && nview.GetZDO().GetString(Shape.ZKey, "") != s) nview.GetZDO().Set(Shape.ZKey, s);
                return s;
            }
            return nview.GetZDO().GetString(Shape.ZKey, "");
        }

        void LateUpdate()
        {
            if (!Setup()) return;
            var s = Packed();
            if (s != lastPacked) { lastPacked = s; f = Shape.Unpack(s); }
            if (f == null) return;
            bool any = false; foreach (var x in f) if (Mathf.Abs(x - 1) > 1e-4f) { any = true; break; }
            if (!any && !shaped) return;

            // each bone's own scale: the product of every slider that names it
            own.Clear();
            for (int i = 0; i < Shape.Defs.Length; i++)
            {
                var d = Shape.Defs[i]; if (d.Bones == null) continue;
                float k = f[i];
                Vector3 sc = d.Mode == Shape.Mode.Length ? new Vector3(1, k, 1) : d.Mode == Shape.Mode.Girth ? new Vector3(k, 1, k) : new Vector3(k, k, k);
                foreach (var n in d.Bones)
                    if (bones.TryGetValue(n, out var t)) own[t] = own.TryGetValue(t, out var cur) ? Vector3.Scale(cur, sc) : sc;
            }
            // shaped bones and their children, each set absolutely from its rest scale (no drift frame to frame)
            touched.Clear();
            foreach (var t in own.Keys) { if (!touched.Contains(t)) touched.Add(t); foreach (Transform c in t) if (!touched.Contains(c)) touched.Add(c); }
            foreach (var t in touched)
            {
                if (!rest.TryGetValue(t, out var r)) { r = t.localScale; rest[t] = r; }
                var sc = own.TryGetValue(t, out var o) ? o : Vector3.one;
                if (t.parent != null && own.TryGetValue(t.parent, out var po)) sc = Vector3.Scale(sc, Compensate(t.localRotation, po));
                t.localScale = Vector3.Scale(r, sc);
            }

            float h = f[Shape.Index("Height")], legs = f[Shape.Index("Legs")];
            vis.localScale = Vector3.Scale(baseScale, new Vector3(1, h, 1));
            vis.localPosition = basePos - new Vector3(0, (1 - legs) * legLen * vis.localScale.y, 0);
            shaped = any;
        }

        // the scale that undoes a parent's (non-uniform) scale s for a child rotated by q: diag of (R^T S R)^-1, approx
        static Vector3 Compensate(Quaternion q, Vector3 s)
        {
            var m = Matrix4x4.Rotate(q); var o = Vector3.one;
            for (int j = 0; j < 3; j++)
            {
                float d = 0; for (int i = 0; i < 3; i++) d += m[i, j] * m[i, j] * s[i];
                o[j] = 1 / Mathf.Max(1e-3f, d);
            }
            return o;
        }
    }
}

namespace RandomCharacter
{
    // rc_shape: show or set the body shape of the character you're playing. Not a cheat (visual only), so it works on
    // servers without devcommands.
    //   rc_shape                      print the current shape (the string can be pasted back)
    //   rc_shape Height=0.96;Legs=0.85;...   set the named values (others keep theirs), clamped to their ranges
    //   rc_shape reset                all back to normal proportions
    [HarmonyLib.HarmonyPatch(typeof(Terminal), "InitTerminal")]
    static class ShapeCommand
    {
        static void Postfix()
        {
            new Terminal.ConsoleCommand("rc_shape", "rc_shape [Name=value;... | reset] — show or set your character's body shape (visual only)", args =>
            {
                var p = Player.m_localPlayer;
                if (p == null) { args.Context?.AddString("rc_shape: no local player"); return; }
                p.m_customData.TryGetValue(Shape.Key, out var cur);
                string arg = args.FullLine.Length > "rc_shape".Length ? args.FullLine.Substring("rc_shape".Length).Trim() : "";
                if (arg.Length > 0)
                {
                    float[] f;
                    if (arg.Equals("reset", System.StringComparison.OrdinalIgnoreCase)) f = Shape.Unpack(null);
                    else
                    {
                        // merge: start from the current values, override the named ones
                        f = Shape.Unpack(cur);
                        var given = Shape.Unpack(arg);
                        foreach (var part in arg.Split(';'))
                        {
                            int e = part.IndexOf('='); if (e < 0) continue;
                            int i = Shape.Index(part.Substring(0, e).Trim());
                            if (i < 0) { args.Context?.AddString($"rc_shape: unknown name '{part.Substring(0, e).Trim()}'"); continue; }
                            f[i] = given[i];
                        }
                    }
                    cur = Shape.Pack(f);
                    p.m_customData[Shape.Key] = cur;
                    var bs = p.GetComponent<BodyShape>(); if (bs != null) bs.loaded = cur;
                }
                args.Context?.AddString("rc_shape " + (cur ?? Shape.Pack(Shape.Unpack(null))));
            });
        }
    }
}
