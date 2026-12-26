using System;
using System.Collections.Generic;
using BepInEx;
using HarmonyLib;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace RandomCharacter
{
    // Adds a "Randomize" button to the new-character panel: rolls body type, hair, beard, skin tone, hair tone and
    // brightness through the panel's own controls (so preview and saved character agree), and fills in a Norse name.
    [BepInPlugin("com.ctogle.randomcharacter", "RandomCharacter", "0.1.0")]
    public class Plugin : BaseUnityPlugin
    {
        static readonly System.Random rng = new System.Random();
        static Button button;

        void Awake() => new Harmony("com.ctogle.randomcharacter").PatchAll();

        [HarmonyPatch(typeof(FejdStartup), nameof(FejdStartup.OnCharacterNew))]
        static class OnNew
        {
            static void Postfix(FejdStartup __instance)
            {
                try { EnsureButton(__instance); }
                catch (Exception e) { Debug.LogError("[RandomCharacter] " + e); }
            }
        }

        static void EnsureButton(FejdStartup fs)
        {
            if (button != null) return;
            var src = fs.m_csNewCharacterCancel;
            var pc = fs.m_newCharacterPanel.GetComponentInChildren<PlayerCustomizaton>(true);
            var bg = Background(pc);
            Debug.Log("[RandomCharacter] layout:\n" + Dump(fs.m_newCharacterPanel.transform, 0) + "background: " + (bg != null ? Path(bg.transform) : "none"));

            var go = Instantiate(src.gameObject, src.transform.parent);
            go.name = "RandomizeButton";
            // the clone must not inherit the cancel button's gamepad binding or hint ("MISSING BUTTON DEF" once the
            // binding is gone), nor its localizer, which would put "Cancel" back
            foreach (var gp in go.GetComponentsInChildren<UIGamePad>(true)) { if (gp.m_hint != null) DestroyImmediate(gp.m_hint); DestroyImmediate(gp); }
            foreach (var c in go.GetComponentsInChildren<Component>(true))
                if (c != null && c.GetType().Name == "Localize") DestroyImmediate(c);
            button = go.GetComponent<Button>();
            button.onClick = new Button.ButtonClickedEvent();
            button.onClick.AddListener(() => { try { Roll(fs); } catch (Exception e) { Debug.LogError("[RandomCharacter] " + e); } });
            foreach (var t in go.GetComponentsInChildren<TMP_Text>(true)) t.text = "Randomize";

            var rt = (RectTransform)go.transform; var srt = (RectTransform)src.transform;
            float bw = srt.rect.width, bh = srt.rect.height;
            if (bg == null) { rt.anchoredPosition = srt.anchoredPosition + new Vector2(0, bh + 10); return; }
            // a strip of the panel's own background hung under its bottom edge, overlapping it a little to cover
            // the border, with the button centred in it
            const float pad = 10, overlap = 8;
            var tab = new GameObject("RandomizeStrip", typeof(RectTransform), typeof(Image));
            var trt = (RectTransform)tab.transform; trt.SetParent(bg.transform, false);
            var img = tab.GetComponent<Image>();
            img.sprite = bg.sprite; img.type = bg.type; img.color = bg.color; img.material = bg.material; img.pixelsPerUnitMultiplier = bg.pixelsPerUnitMultiplier;
            trt.anchorMin = new Vector2(0, 0); trt.anchorMax = new Vector2(1, 0); trt.pivot = new Vector2(0.5f, 1);
            trt.sizeDelta = new Vector2(0, bh + 2 * pad + overlap); trt.anchoredPosition = new Vector2(0, overlap);
            rt.SetParent(trt, false);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f); rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(bw, bh); rt.anchoredPosition = new Vector2(0, -overlap / 2);
        }

        // the customization panel's background: an Image on it or its nearest ancestor (within the new-character panel)
        static Image Background(PlayerCustomizaton pc)
        {
            if (pc == null) return null;
            for (var t = pc.transform; t != null; t = t.parent)
            {
                var i = t.GetComponent<Image>(); if (i != null && i.sprite != null) return i;
                foreach (Transform ch in t) { var ci = ch.GetComponent<Image>(); if (ci != null && ci.sprite != null && ch.name.ToLower().Contains("bkg")) return ci; }
                if (t.GetComponent<FejdStartup>() != null) break;
            }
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

            fs.m_csNewCharacterName.text = Names.Make(rng, female);
            if (fs.m_newCharacterError != null) fs.m_newCharacterError.SetActive(false);
        }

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
    }

    static class Names
    {
        static readonly string[] Pre = { "Thor", "Bjor", "Ulf", "Sig", "Ragn", "Hal", "Ein", "Gunn", "Ast", "Ing", "Arn", "Hroth", "Sven", "Eir", "Frey", "Kol", "Grim", "Sol", "Vig", "Tor", "Har", "Sto", "Dag", "Alf", "Hild", "Rand", "Ketil", "Orm", "Brand", "Skar" };
        static readonly string[] MaleEnd = { "vald", "ulf", "geir", "mund", "ar", "bjorn", "stein", "ric", "grim", "ald", "leif", "ir", "rik", "ketil", "brand", "orm", "fast" };
        static readonly string[] FemEnd = { "hild", "run", "dis", "veig", "frid", "gerd", "laug", "a", "unn", "borg", "thora", "lif", "ny", "dis", "ey" };

        public static string Make(System.Random r, bool female)
        {
            for (int tries = 0; tries < 40; tries++)
            {
                var ends = female ? FemEnd : MaleEnd;
                string n = Pre[r.Next(Pre.Length)] + ends[r.Next(ends.Length)];
                n = Squash(n);
                if (n.Length < 3 || n.Length > 15) continue;
                n = char.ToUpper(n[0]) + n.Substring(1);
                if (!PlayerProfile.HaveProfile(n.ToLower())) return n;
            }
            return "Wanderer" + r.Next(100, 999);
        }

        // collapse a tripled letter at the join (e.g. "Ulf"+"ulf" stays, "Thorr"+"rik" -> "Thorrik" not "Thorrrik")
        static string Squash(string s)
        {
            var b = new System.Text.StringBuilder();
            foreach (var c in s)
            {
                int n = b.Length;
                if (n >= 2 && char.ToLower(b[n - 1]) == c && char.ToLower(b[n - 2]) == c) continue;
                b.Append(c);
            }
            return b.ToString().ToLower();
        }
    }
}
