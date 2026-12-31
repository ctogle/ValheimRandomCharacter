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
    [BepInPlugin("com.ctogle.randomcharacter", "RandomCharacter", "1.0.0")]
    public class Plugin : BaseUnityPlugin
    {
        internal static readonly System.Random rng = new System.Random();
        static Button button;
        // slider positions 0..1 for every shape def (the panel shows some; Randomize rolls all), and the panel's sliders
        internal static readonly float[] shapeT = new float[Shape.Defs.Length];
        internal static readonly Slider[] shapeSliders = new Slider[Shape.Defs.Length];

        // the panel's "Body shape" checkbox: off = a vanilla character (no shape saved, Randomize leaves the body alone)
        internal static BepInEx.Configuration.ConfigEntry<bool> ShapeOn;
        static Toggle shapeToggle;
        internal static readonly List<CanvasGroup> shapeDim = new List<CanvasGroup>();   // each shape row (caption + slider), faded when Body shape is off
        static Button back, fwd;

        void Awake()
        {
            ShapeOn = Config.Bind("General", "BodyShape", true, "The new-character panel's Body shape checkbox: off makes a vanilla character (no shape sliders, no shape saved).");
            new Harmony("com.ctogle.randomcharacter").PatchAll();
        }

        [HarmonyPatch(typeof(FejdStartup), nameof(FejdStartup.OnCharacterNew))]
        static class OnNew
        {
            static void Postfix(FejdStartup __instance)
            {
                try
                {
                    EnsureStrip(__instance); ClearHistory();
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
            // inside the box, under the vanilla rows and in their style (a caption above each slider): the Body shape
            // checkbox, the panel's shape sliders in two columns, then Back | Randomize across the content width. The
            // box's background grows down by our height, and the box moves up by half of it to stay centred.
            var holder = new GameObject("RandomizeRows", typeof(RectTransform), typeof(StripDriver));
            var trt = (RectTransform)holder.transform; trt.SetParent(bg.transform.parent, false);
            holder.GetComponent<StripDriver>().fs = fs;
            trt.anchorMin = new Vector2(0, 0); trt.anchorMax = new Vector2(1, 0); trt.pivot = new Vector2(0.5f, 1);
            // the vanilla geometry, in our frame: the content's left edge and width (the caption's), the slider's height,
            // the toggle's size
            Rect M(Component c)
            {
                var w = new Vector3[4]; ((RectTransform)c.transform).GetWorldCorners(w);
                Vector3 a0 = trt.InverseTransformPoint(w[0]), b0 = trt.InverseTransformPoint(w[2]);
                return Rect.MinMaxRect(a0.x, a0.y, b0.x, b0.y);
            }
            var hs = M(pc.m_hairLevel); float sh = hs.height;
            float left = -120, width = 240;
            if (caption != null) { var hc = M(caption); left = hc.xMin; width = hc.width; }
            float tw = 101, th = 20;
            if (pc.m_maleToggle != null) { var ht = M(pc.m_maleToggle); tw = ht.width; th = ht.height; }

            const float sliderGap = 10, pad = 14, colGap = 16, capH = 24, rowGap = 12, btnGap = 10;
            float colW = (width - colGap) / 2, cell = capH + sh + rowGap;
            var shown = new List<int>(); for (int i = 0; i < Shape.Defs.Length; i++) if (Shape.Defs[i].InPanel) shown.Add(i);
            int gridRows = (shown.Count + 1) / 2;
            float rows = pad + th + pad + gridRows * cell + btnGap + sliderGap + bh + 4;
            // our top at the box's bottom (the vanilla rows end ~25px above it); the background grows by our height + a margin
            trt.sizeDelta = new Vector2(0, rows); trt.anchoredPosition = Vector2.zero;
            bg.rectTransform.offsetMin -= new Vector2(0, rows + pad);   // bottom edge down; top edge stays
            ((RectTransform)bg.transform.parent).anchoredPosition += new Vector2(0, (rows + pad) / 2);

            float y = -pad;
            shapeToggle = ToggleRow(trt, pc.m_maleToggle, "Body shape", -tw / 2, y, tw, th);
            y -= th + pad;
            for (int k = 0; k < shown.Count; k++)
            {
                int i = shown[k]; float x = left + (k % 2) * (colW + colGap), yy = y - (k / 2) * cell;
                shapeSliders[i] = SliderRow(trt, pc.m_hairLevel, font, Shape.Defs[i].Name, x, yy, colW, capH, sh);
            }
            y -= gridRows * cell + btnGap + sliderGap - rowGap;

            // [<] Randomize [>]: the arrows step through the rolled characters; Randomize drops any ahead of the current one
            float aw = bh, randW = width - 2 * (aw + btnGap);
            rt.SetParent(trt, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1); rt.pivot = new Vector2(0, 1);
            rt.sizeDelta = new Vector2(randW, bh); rt.anchoredPosition = new Vector2(left + aw + btnGap, y);
            back = Arrow(src, trt, fs, "RandomizeBackButton", "<", -1, left, y, aw, bh);
            fwd = Arrow(src, trt, fs, "RandomizeForwardButton", ">", 1, left + width - aw, y, aw, bh);
            Refresh();
        }

        static Button Arrow(Button src, Transform parent, FejdStartup fs, string name, string label, int dir, float x, float y, float w, float h)
        {
            var go = Instantiate(src.gameObject, parent); go.name = name; Scrub(go);
            var b = go.GetComponent<Button>();
            b.onClick = new Button.ButtonClickedEvent();
            b.onClick.AddListener(() => { try { Step(fs, dir); } catch (Exception e) { Debug.LogError("[RandomCharacter] " + e); } });
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) t.text = label;
            var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 1); r.pivot = new Vector2(0, 1);
            r.sizeDelta = new Vector2(w, h); r.anchoredPosition = new Vector2(x, y);
            return b;
        }

        static TMP_Text caption;

        // one cell of the grid: a copy of the box's caption, a copy of its slider under it, both the column's width
        static Slider SliderRow(RectTransform parent, Slider template, TMP_Text font, string name, float x, float y, float w, float capH, float sh)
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
            lrt.sizeDelta = new Vector2(w, capH); lrt.anchoredPosition = new Vector2(x, y);
            var tx = lab.GetComponent<TMP_Text>();
            tx.text = name; tx.alignment = TextAlignmentOptions.BottomLeft;
            shapeDim.Add(lab.AddComponent<CanvasGroup>());

            var sgo = Instantiate(template.gameObject);
            sgo.name = name + "Slider"; Scrub(sgo);
            var s = sgo.GetComponent<Slider>();
            s.onValueChanged = new Slider.SliderEvent(); s.minValue = 0; s.maxValue = 1; s.wholeNumbers = false; s.value = 0.5f;
            var srt = (RectTransform)sgo.transform; srt.SetParent(parent, false);
            srt.anchorMin = srt.anchorMax = new Vector2(0.5f, 1); srt.pivot = new Vector2(0, 1);
            srt.sizeDelta = new Vector2(w, sh); srt.anchoredPosition = new Vector2(x, y - capH - 2);
            shapeDim.Add(sgo.AddComponent<CanvasGroup>());
            return s;
        }

        // the Body shape checkbox: a copy of the panel's own toggle (out of its male / female group), its own label
        static Toggle ToggleRow(RectTransform parent, Toggle template, string name, float x, float y, float w, float h)
        {
            if (template == null) return null;
            var go = Instantiate(template.gameObject); go.name = "BodyShapeToggle"; Scrub(go);
            var tg = go.GetComponent<Toggle>();
            tg.group = null; tg.onValueChanged = new Toggle.ToggleEvent(); tg.isOn = ShapeOn.Value;
            tg.onValueChanged.AddListener(v => ShapeOn.Value = v);
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) t.text = name;
            var grt = (RectTransform)go.transform; grt.SetParent(parent, false);
            grt.anchorMin = grt.anchorMax = new Vector2(0.5f, 1); grt.pivot = new Vector2(0, 1);
            grt.sizeDelta = new Vector2(w, h); grt.anchoredPosition = new Vector2(x, y);
            return tg;
        }

        static void Scrub(GameObject go)
        {
            foreach (var gp in go.GetComponentsInChildren<UIGamePad>(true)) { if (gp.m_hint != null) DestroyImmediate(gp.m_hint); DestroyImmediate(gp); }
            foreach (var c in go.GetComponentsInChildren<Component>(true))
                if (c != null && c.GetType().Name == "Localize") DestroyImmediate(c);
        }

        // what Randomize changes: the starting character, then each rolled one; cur = the one shown
        sealed class Snap { public bool Female; public string Hair, Beard, Name; public float Skin, Tone, Level; public float[] Shape; }
        static readonly List<Snap> history = new List<Snap>();
        static int cur = -1;
        internal static void ClearHistory() { history.Clear(); cur = -1; Refresh(); }
        static void Refresh()
        {
            if (back != null) back.interactable = cur > 0;
            if (fwd != null) fwd.interactable = cur < history.Count - 1;
        }

        static Snap Take(FejdStartup fs, PlayerCustomizaton pc)
        {
            var p = fs.GetPreviewPlayer();
            return new Snap { Female = pc.m_femaleToggle != null && pc.m_femaleToggle.isOn, Hair = p?.GetHair(), Beard = p?.GetBeard(), Name = fs.m_csNewCharacterName.text,
                              Skin = pc.m_skinHue != null ? pc.m_skinHue.value : 0, Tone = pc.m_hairTone != null ? pc.m_hairTone.value : 0, Level = pc.m_hairLevel != null ? pc.m_hairLevel.value : 0,
                              Shape = (float[])shapeT.Clone() };
        }

        static void Step(FejdStartup fs, int dir)
        {
            var pc = fs.m_newCharacterPanel.GetComponentInChildren<PlayerCustomizaton>(true);
            int to = cur + dir;
            if (pc == null || to < 0 || to >= history.Count) return;
            history[cur] = Take(fs, pc);   // keep any edits made to the character we're leaving
            cur = to; var s = history[cur];
            if (pc.m_maleToggle != null) pc.m_maleToggle.isOn = !s.Female;
            if (pc.m_femaleToggle != null) pc.m_femaleToggle.isOn = s.Female;
            pc.SetPlayerModel(s.Female ? 1 : 0);
            var p = fs.GetPreviewPlayer();
            if (p != null) { if (s.Hair != null) p.SetHair(s.Hair); if (s.Beard != null) p.SetBeard(s.Beard); }
            if (pc.m_skinHue != null) pc.m_skinHue.value = s.Skin;
            if (pc.m_hairTone != null) pc.m_hairTone.value = s.Tone;
            if (pc.m_hairLevel != null) pc.m_hairLevel.value = s.Level;
            for (int i = 0; i < shapeT.Length; i++) { shapeT[i] = s.Shape[i]; if (shapeSliders[i] != null) shapeSliders[i].value = s.Shape[i]; }
            fs.m_csNewCharacterName.text = s.Name;
            Refresh();
        }

        static void Roll(FejdStartup fs)
        {
            var pc = fs.m_newCharacterPanel.GetComponentInChildren<PlayerCustomizaton>(true);
            if (pc == null) { Debug.LogWarning("[RandomCharacter] no customization panel"); return; }
            if (history.Count == 0) { history.Add(Take(fs, pc)); cur = 0; }
            else { history[cur] = Take(fs, pc); if (cur < history.Count - 1) history.RemoveRange(cur + 1, history.Count - cur - 1); }
            RollRaw(fs, pc);
            history.Add(Take(fs, pc)); cur = history.Count - 1; Refresh();
        }

        static void RollRaw(FejdStartup fs, PlayerCustomizaton pc)
        {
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
            if (ShapeOn.Value)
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

        void Update()
        {
            if (fs == null || !fs.m_newCharacterPanel.activeInHierarchy) return;
            var p = fs.GetPreviewPlayer(); if (p == null) return;
            bool on = Plugin.ShapeOn.Value;
            for (int i = 0; i < Shape.Defs.Length; i++)
                if (Plugin.shapeSliders[i] != null)
                    Plugin.shapeSliders[i].interactable = on;
            // off: the rows faded and locked, their values kept (on brings them back), nothing saved (a vanilla character)
            foreach (var cg in Plugin.shapeDim) if (cg != null) cg.alpha = on ? 1f : 0.25f;
            if (!on) { p.m_customData.Remove(Shape.Key); return; }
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
