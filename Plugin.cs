using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RandomCharacter
{
    // Adds body-shape sliders and a "Randomize" button inside the new-character customization panel. Randomize rolls
    // body type, hair, beard, skin tone, hair tone and brightness through the panel's own controls (so preview and
    // saved character agree), every body-shape slider (Shape.Defs, shown or not) and an Old Norse name.
    // Body shape is visual only: bones of the model are scaled, never the collider, camera or movement.
    [BepInPlugin("com.ctogle.randomcharacter", "RandomCharacter", "0.3.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static readonly System.Random rng = new System.Random();
        static Button button;
        // slider positions 0..1 for every shape def (the panel shows some; Randomize rolls all), and the panel's sliders
        internal static readonly float[] shapeT = new float[Shape.Defs.Length];
        internal static readonly Slider[] shapeSliders = new Slider[Shape.Defs.Length];

        void Awake() => new Harmony("com.ctogle.randomcharacter").PatchAll();

        [HarmonyPatch(typeof(FejdStartup), nameof(FejdStartup.OnCharacterNew))]
        static class OnNew
        {
            static void Postfix(FejdStartup __instance)
            {
                try
                {
                    EnsureStrip(__instance);
                    for (int i = 0; i < Shape.Defs.Length; i++) { shapeT[i] = Shape.Defs[i].Neutral; if (shapeSliders[i] != null) shapeSliders[i].value = shapeT[i]; }
                }
                catch (Exception e) { Debug.LogError("[RandomCharacter] " + e); }
            }
        }

        // every player (local, preview or remote) gets the shape component
        [HarmonyPatch(typeof(Player), "Awake")]
        static class PlayerAwake
        {
            static void Postfix(Player __instance) { if (__instance.GetComponent<BodyShape>() == null) __instance.gameObject.AddComponent<BodyShape>(); }
        }

        static void EnsureStrip(FejdStartup fs)
        {
            if (button != null) return;
            var src = fs.m_csNewCharacterCancel;
            var pc = fs.m_newCharacterPanel.GetComponentInChildren<PlayerCustomizaton>(true);
            var bg = Background(fs);
            if (bg == null || pc == null || pc.m_hairLevel == null)
            {
                // never fall back to sitting by the name field: no button rather than a misplaced one
                Debug.LogWarning("[RandomCharacter] customization box not found; layout:\n" + Dump(fs.m_newCharacterPanel.transform, 0));
                return;
            }
            // the vanilla "level" caption, copied for the slider captions so they match the box
            var cap = Find(bg.transform.parent, "level");
            if (cap != null && cap.GetComponent<TMP_Text>() != null) caption = cap.GetComponent<TMP_Text>();

            var go = Instantiate(src.gameObject, src.transform.parent);
            go.name = "RandomizeButton";
            // the clone must not inherit the cancel button's gamepad binding or hint ("MISSING BUTTON DEF" once the
            // binding is gone), nor its localizer, which would put "Cancel" back
            Scrub(go);
            button = go.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => { try { Roll(fs); } catch (Exception e) { Debug.LogError("[RandomCharacter] " + e); } });
            TMP_Text font = null;
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) { t.text = "Randomize"; font = t; }

            var rt = (RectTransform)go.transform; var srt = (RectTransform)src.transform;
            float bw = srt.rect.width, bh = srt.rect.height;
            // inside the box: grow its background downward and lay out the shape rows (caption left, slider right)
            // and the button under the box's last row, which ends about 25 px above the box's bottom
            const float pad = 10, row = 26, gap = 4, top = 4;
            int nRows = 0; foreach (var d in Shape.Defs) if (d.InPanel) nRows++;
            float rows = nRows * (row + gap) + 6 + bh;
            var holder = new GameObject("RandomizeRows", typeof(RectTransform), typeof(StripDriver));
            var trt = (RectTransform)holder.transform; trt.SetParent(bg.transform.parent, false);
            holder.GetComponent<StripDriver>().fs = fs;
            trt.anchorMin = new Vector2(0, 0); trt.anchorMax = new Vector2(1, 0); trt.pivot = new Vector2(0.5f, 1);
            trt.sizeDelta = new Vector2(0, rows); trt.anchoredPosition = new Vector2(0, top);
            float extra = rows - top + pad;
            bg.rectTransform.offsetMin -= new Vector2(0, extra);      // bottom edge down; top edge stays

            float y = 0;
            for (int i = 0; i < Shape.Defs.Length; i++)
                if (Shape.Defs[i].InPanel) { shapeSliders[i] = SliderRow(trt, pc.m_hairLevel, font, Shape.Defs[i].Name, y, row); y -= row + gap; }
            y -= 6;

            rt.SetParent(trt, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1); rt.pivot = new Vector2(0.5f, 1);
            rt.sizeDelta = new Vector2(bw, bh); rt.anchoredPosition = new Vector2(0, y);
            Debug.Log($"[RandomCharacter] rows in {Path(trt.parent)}; background {Path(bg.transform)} now {bg.rectTransform.rect.width:0}x{bg.rectTransform.rect.height:0} (+{extra:0})");
        }

        static TMP_Text caption;

        // one row: a copy of the box's caption on the left, a copy of its slider on the right
        static Slider SliderRow(RectTransform parent, Slider template, TMP_Text font, string name, float y, float row)
        {
            if (template == null) return null;
            GameObject lab;
            if (caption != null) { lab = Instantiate(caption.gameObject); Scrub(lab); }
            else
            {
                lab = new GameObject("x", typeof(RectTransform), typeof(TextMeshProUGUI));
                var t0 = lab.GetComponent<TextMeshProUGUI>();
                if (font != null) { t0.font = font.font; t0.color = font.color; }
            }
            lab.name = name + "Label";
            var lrt = (RectTransform)lab.transform; lrt.SetParent(parent, false);
            lrt.anchorMin = lrt.anchorMax = new Vector2(0.5f, 1); lrt.pivot = new Vector2(0, 1);
            lrt.sizeDelta = new Vector2(92, row); lrt.anchoredPosition = new Vector2(-122, y);
            var tx = lab.GetComponent<TMP_Text>();
            tx.text = name; tx.alignment = TextAlignmentOptions.MidlineLeft; tx.enableAutoSizing = false; tx.fontSize = Mathf.Min(tx.fontSize, 17);

            var sgo = Instantiate(template.gameObject);
            sgo.name = name + "Slider"; Scrub(sgo);
            var s = sgo.GetComponent<Slider>();
            s.onValueChanged = new Slider.SliderEvent(); s.minValue = 0; s.maxValue = 1; s.wholeNumbers = false; s.value = 0.5f;
            var srt = (RectTransform)sgo.transform; srt.SetParent(parent, false);
            srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 1); srt.pivot = new Vector2(0, 0.5f);
            srt.sizeDelta = new Vector2(142, 20); srt.anchoredPosition = new Vector2(-26, y - row / 2);
            return s;
        }

        static void Scrub(GameObject go)
        {
            foreach (var gp in go.GetComponentsInChildren<UIGamePad>(true)) { if (gp.m_hint != null) DestroyImmediate(gp.m_hint); DestroyImmediate(gp); }
            foreach (var c in go.GetComponentsInChildren<Component>(true))
                if (c != null && c.GetType().Name == "Localize") DestroyImmediate(c);
        }

        static void Roll(FejdStartup fs)
        {
            var pc = fs.m_newCharacterPanel.GetComponentInChildren<PlayerCustomizaton>(true);
            if (pc == null) { Debug.LogWarning("[RandomCharacter] no customization panel"); return; }
            var t = Traverse.Create(pc);
            t.Method("LoadHair").GetValue();

            bool female = rng.Next(2) == 1;
            if (pc.m_maleToggle != null) pc.m_maleToggle.isOn = !female;
            if (pc.m_femaleToggle != null) pc.m_femaleToggle.isOn = female;
            pc.SetPlayerModel(female ? 1 : 0);

            int tier = pc.m_hairToolTier;
            var hairs = t.Field("m_hairs").GetValue<List<ItemDrop>>();
            var beards = t.Field("m_beards").GetValue<List<ItemDrop>>();
            int hi = Pick(hairs, tier); if (hi >= 0) t.Method("SetHair", new[] { typeof(int) }).GetValue(hi);
            if (!female) { int bi = Pick(beards, tier); if (bi >= 0) t.Method("SetBeard", new[] { typeof(int) }).GetValue(bi); }

            RollSlider(pc.m_skinHue); RollSlider(pc.m_hairTone); RollSlider(pc.m_hairLevel);
            // body: every shape def, centre-weighted around its neutral (factor 1), so the extremes are rare
            for (int i = 0; i < Shape.Defs.Length; i++)
            {
                float u = Bell(), n = Shape.Defs[i].Neutral;
                shapeT[i] = u < 0.5f ? Mathf.Lerp(0, n, u * 2) : Mathf.Lerp(n, 1, (u - 0.5f) * 2);
                if (shapeSliders[i] != null) shapeSliders[i].value = shapeT[i];
            }

            fs.m_csNewCharacterName.text = Names.Make(rng, female);
            if (fs.m_newCharacterError != null) fs.m_newCharacterError.SetActive(false);
        }

        static float Bell() => (float)((rng.NextDouble() + rng.NextDouble() + rng.NextDouble()) / 3);

        static int Pick(List<ItemDrop> items, int tier)
        {
            if (items == null || items.Count == 0) return -1;
            var ok = new List<int>();
            for (int i = 0; i < items.Count; i++) if (items[i].m_itemData.m_shared.m_toolTier <= tier) ok.Add(i);
            return ok.Count == 0 ? -1 : ok[rng.Next(ok.Count)];
        }

        static void RollSlider(Slider s)
        {
            if (s == null) return;
            s.value = s.minValue + (float)rng.NextDouble() * (s.maxValue - s.minValue);
        }

        // the customization box's background. PlayerCustomizaton sits on the whole-screen NewCharacterPanel; the box
        // is its child "CusomizationPanel" (sic), with the background image on "bkg"
        static Image Background(FejdStartup fs)
        {
            var box = Find(fs.m_newCharacterPanel.transform, "CusomizationPanel");
            var bg = box != null ? box.Find("bkg") : null;
            return bg != null ? bg.GetComponent<Image>() : null;
        }

        static Transform Find(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform c in t) { var f = Find(c, name); if (f != null) return f; }
            return null;
        }

        static string Dump(Transform t, int d)
        {
            if (d > 4) return "";
            var r = t as RectTransform;
            var s = new string(' ', 2 * d) + t.name + (r != null ? $" rect {r.rect.width:0}x{r.rect.height:0} anchored {r.anchoredPosition}" : "") +
                    (t.GetComponent<Image>() != null ? " [Image]" : "") + (t.GetComponent<PlayerCustomizaton>() != null ? " [PlayerCustomizaton]" : "") + "\n";
            foreach (Transform c in t) s += Dump(c, d + 1);
            return s;
        }

        static string Path(Transform t) => t.parent == null ? t.name : Path(t.parent) + "/" + t.name;
    }

    // While the new-character panel is open, the sliders write the preview player's custom data; it is saved with the
    // character (Player.Save writes m_customData) when the player clicks Done.
    public class StripDriver : MonoBehaviour
    {
        public FejdStartup fs;
        static bool dumped;

        // one-off: the player model's bone hierarchy (local position/rotation/scale) and its Animator setup
        static void Skeleton(Player p)
        {
            var an = p.GetComponentInChildren<Animator>();
            var sb = new System.Text.StringBuilder("[RandomCharacter] skeleton: animator " + (an != null ? $"{an.name} human {an.isHuman} avatar {(an.avatar != null ? an.avatar.name : "none")} rootMotion {an.applyRootMotion}" : "none") + "\n");
            foreach (var smr in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                sb.Append($"  smr {smr.name} root {(smr.rootBone != null ? smr.rootBone.name : "-")} bones {smr.bones.Length} verts {(smr.sharedMesh != null ? smr.sharedMesh.vertexCount : 0)}\n");
            void Walk(Transform t, int d)
            {
                if (d > 14) return;
                sb.Append(new string(' ', 2 * d)).Append(t.name).Append($" p{t.localPosition.ToString("F3")} r{t.localEulerAngles.ToString("F0")} s{t.localScale.ToString("F2")}\n");
                foreach (Transform c in t) Walk(c, d + 1);
            }
            Walk(p.transform, 0);
            Debug.Log(sb.ToString());
        }
        void Update()
        {
            if (fs == null || !fs.m_newCharacterPanel.activeInHierarchy) return;
            var p = fs.GetPreviewPlayer(); if (p == null) return;
            if (!dumped) { dumped = true; Skeleton(p); }
            var f = new float[Shape.Defs.Length];
            for (int i = 0; i < f.Length; i++)
            {
                if (Plugin.shapeSliders[i] != null) Plugin.shapeT[i] = Plugin.shapeSliders[i].value;
                f[i] = Shape.Defs[i].Factor(Plugin.shapeT[i]);
            }
            p.m_customData[Shape.Key] = Shape.Pack(f);
        }
    }
}
