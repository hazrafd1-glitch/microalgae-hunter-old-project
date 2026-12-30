using System;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Lightweight reference catalogue for real microalgae research examples.
/// Unlocks are learning milestones, not claims that a collected field specimen
/// has been taxonomically identified.
/// </summary>
public class MicroalgaeSpeciesCodex : MonoBehaviour
{
    [Serializable]
    private class SpeciesProfile
    {
        public string scientificName;
        public string group;
        public string habitat;
        public string appearance;
        public string value;
        public string caution;
        public string reference;
        public string referenceUrl;
        public int analysesRequired;
    }

    private const string UnlockSavePrefix = "MicroalgaeHunter.SpeciesCodex.v1.";

    private static readonly SpeciesProfile[] Profiles =
    {
        new SpeciesProfile
        {
            scientificName = "Chlorella vulgaris",
            group = "Green microalga | Chlorophyta",
            habitat = "Freshwater; also cultivated in controlled systems.",
            appearance = "Usually single-celled and spherical, with a green chloroplast. Details require microscopy.",
            value = "Studied as a protein-rich biomass for food and feed research, and for nutrient recovery in wastewater treatment studies.",
            caution = "Potential applications depend on strain identity, cultivation conditions, processing, quality control and regulatory approval. Not every culture is safe to consume.",
            reference = "Chlorella vulgaris as a food substitute: Applications and benefits in the food industry (2024), DOI: 10.1111/1750-3841.17529.",
            referenceUrl = "https://doi.org/10.1111/1750-3841.17529",
            analysesRequired = 0
        },
        new SpeciesProfile
        {
            scientificName = "Arthrospira platensis (Spirulina)",
            group = "Filamentous cyanobacterium | Cyanophyceae (photosynthetic prokaryote)",
            habitat = "Commonly cultivated in controlled saline and alkaline systems; natural occurrence depends on local conditions.",
            appearance = "Filamentous trichomes with a helical appearance in many cultures. Shape can vary, so appearance alone is not enough for identification.",
            value = "Studied for protein-rich biomass and the blue phycobiliprotein C-phycocyanin, which is researched as a natural pigment and food ingredient.",
            caution = "Spirulina is a common name used for Arthrospira products. Culture identity and quality must be verified; contamination and strain differences matter. Do not collect or consume an unknown wild bloom.",
            reference = "Application of Arthrospira platensis for Medicinal Purposes and the Food Industry: A Review of the Literature (2023), DOI: 10.3390/life13030845.",
            referenceUrl = "https://doi.org/10.3390/life13030845",
            analysesRequired = 1
        },
        new SpeciesProfile
        {
            scientificName = "Dunaliella salina",
            group = "Green microalga | Chlorophyta",
            habitat = "Saline and hypersaline waters; salt ponds are well-known cultivation settings.",
            appearance = "Motile, typically oval cells with two flagella; it lacks a rigid cell wall.",
            value = "A major natural research and commercial source of beta-carotene pigments.",
            caution = "Pigment content varies with strain and cultivation stress. A red-orange water colour alone does not identify this species.",
            reference = "Dunaliella biotechnology: methods and applications (2009), DOI: 10.1111/j.1365-2672.2009.04153.x.",
            referenceUrl = "https://doi.org/10.1111/j.1365-2672.2009.04153.x",
            analysesRequired = 1
        },
        new SpeciesProfile
        {
            scientificName = "Haematococcus pluvialis",
            group = "Green microalga | Chlorophyta",
            habitat = "Freshwater; often studied in controlled two-stage cultivation.",
            appearance = "Cells can change form during their life cycle; stressed cells may accumulate red astaxanthin.",
            value = "An important natural source studied for astaxanthin production, including applications in aquaculture and nutraceutical ingredients.",
            caution = "Red colour is not sufficient for identification. Astaxanthin yield and commercial feasibility depend on cultivation and processing.",
            reference = "Advancements of astaxanthin production in Haematococcus pluvialis: Update insight and way forward (2025), DOI: 10.1016/j.biotechadv.2025.108519.",
            referenceUrl = "https://doi.org/10.1016/j.biotechadv.2025.108519",
            analysesRequired = 2
        },
        new SpeciesProfile
        {
            scientificName = "Nannochloropsis oceanica",
            group = "Eustigmatophyte | Microalga",
            habitat = "Marine and brackish cultivation systems, depending on strain and conditions.",
            appearance = "Small, non-motile cells; detailed identification needs microscopy and appropriate taxonomic methods.",
            value = "Studied as a source of eicosapentaenoic acid (EPA), an omega-3 fatty acid, and as an aquaculture feed ingredient.",
            caution = "Nutritional composition varies by strain and growth conditions; do not infer EPA content from appearance.",
            reference = "EPA and DHA in microalgae: Health benefits, biosynthesis, and metabolic engineering advances. DOI: 10.1002/aocs.12718.",
            referenceUrl = "https://doi.org/10.1002/aocs.12718",
            analysesRequired = 3
        },
        new SpeciesProfile
        {
            scientificName = "Phaeodactylum tricornutum",
            group = "Diatom | Ochrophyta",
            habitat = "Marine; a model diatom used widely in laboratory research.",
            appearance = "Can occur in different cell shapes, including fusiform, triradiate and oval forms.",
            value = "Studied for EPA and the brown-gold pigment fucoxanthin, with potential biotechnology and aquaculture applications.",
            caution = "Cell shape can vary with culture conditions. Confirm identity using suitable microscopy and molecular or culture references.",
            reference = "A Review of Fucoxanthin Biomanufacturing from Phaeodactylum tricornutum (2024), PubMed PMID: 38884655.",
            referenceUrl = "https://pubmed.ncbi.nlm.nih.gov/38884655/",
            analysesRequired = 4
        }
    };

    private bool isOpen;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private int selectedIndex;
    private int lastObservedAnalysisCount = -1;
    private Vector2 listScroll;
    private Vector2 detailScroll;
    private GUIStyle titleStyle;
    private GUIStyle bodyStyle;
    private GUIStyle smallStyle;
    private GUIStyle selectedButtonStyle;

    private void Update()
    {
        // Persist newly earned reference unlocks immediately, even if the player
        // does not open the Codex before starting a new expedition.
        int currentAnalysisCount = MicroscopeStation.AnalysedSampleCount;
        if (currentAnalysisCount != lastObservedAnalysisCount)
        {
            lastObservedAnalysisCount = currentAnalysisCount;
            RefreshPermanentUnlocks();
        }

        if (Time.timeScale <= 0f) return;
#if ENABLE_INPUT_SYSTEM
        bool pressed = Keyboard.current != null && Keyboard.current.kKey.wasPressedThisFrame;
#else
        bool pressed = Input.GetKeyDown(KeyCode.K);
#endif
        if (pressed)
        {
            if (isOpen)
                CloseCodex();
            else
            {
                previousCursorLock = Cursor.lockState;
                previousCursorVisible = Cursor.visible;
                isOpen = true;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
            }
        }
        if (isOpen)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseCodex();
#else
            if (Input.GetKeyDown(KeyCode.Escape)) CloseCodex();
#endif
        }
    }

    private void CloseCodex()
    {
        isOpen = false;
        Cursor.visible = previousCursorVisible;
        Cursor.lockState = previousCursorLock;
    }

    private void OnDisable()
    {
        if (isOpen) CloseCodex();
    }

    private void OnEnable()
    {
        RefreshPermanentUnlocks();
    }

    private string GetUnlockKey(int index)
    {
        return UnlockSavePrefix + Profiles[index].scientificName.Replace(" ", "_").Replace(".", "_");
    }

    private bool IsProfileUnlocked(int index)
    {
        return PlayerPrefs.GetInt(GetUnlockKey(index), index == 0 ? 1 : 0) == 1;
    }

    private void RefreshPermanentUnlocks()
    {
        int analyses = MicroscopeStation.AnalysedSampleCount;
        bool changed = false;
        for (int i = 0; i < Profiles.Length; i++)
        {
            if (analyses < Profiles[i].analysesRequired || IsProfileUnlocked(i)) continue;
            PlayerPrefs.SetInt(GetUnlockKey(i), 1);
            changed = true;
        }
        if (changed) PlayerPrefs.Save();
    }

    private int GetUnlockedCount()
    {
        RefreshPermanentUnlocks();
        int count = 0;
        for (int i = 0; i < Profiles.Length; i++)
            if (IsProfileUnlocked(i)) count++;
        return count;
    }

    private void EnsureStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold, wordWrap = true };
        titleStyle.normal.textColor = new Color(0.65f, 1f, 0.86f);
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 14, wordWrap = true };
        bodyStyle.normal.textColor = Color.white;
        smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
        smallStyle.normal.textColor = new Color(0.72f, 0.84f, 0.83f);
        selectedButtonStyle = new GUIStyle(GUI.skin.button) { fontSize = 13, alignment = TextAnchor.MiddleLeft, wordWrap = true };
        selectedButtonStyle.normal.textColor = Color.white;
    }

    private void OnGUI()
    {
        if (!isOpen) return;
        EnsureStyles();
        float width = Mathf.Min(900f, Screen.width - 32f);
        float height = Mathf.Min(620f, Screen.height - 32f);
        Rect panel = new Rect((Screen.width - width) * 0.5f, (Screen.height - height) * 0.5f, width, height);
        GUI.color = new Color(0.012f, 0.045f, 0.05f, 0.98f);
        GUI.Box(panel, GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(panel.x + 22f, panel.y + 14f, width - 44f, 34f), "MICROALGAE DISCOVERY CODEX", titleStyle);
        int unlocked = GetUnlockedCount();
        GUI.Label(new Rect(panel.x + 24f, panel.y + 50f, width - 48f, 24f),
            "REFERENCE PROFILES UNLOCKED  " + unlocked + "/" + Profiles.Length +
            "    |    LAB SLIDES REVIEWED  " + MicroscopeStation.AnalysedSampleCount,
            smallStyle);

        float listWidth = Mathf.Clamp(width * 0.34f, 205f, 280f);
        Rect listArea = new Rect(panel.x + 18f, panel.y + 82f, listWidth, height - 144f);
        Rect listContent = new Rect(0f, 0f, listArea.width - 18f, Profiles.Length * 66f);
        listScroll = GUI.BeginScrollView(listArea, listScroll, listContent);
        for (int i = 0; i < Profiles.Length; i++)
        {
            bool available = IsProfileUnlocked(i);
            string label = available ? Profiles[i].scientificName : "LOCKED RESEARCH PROFILE";
            if (GUI.Button(new Rect(0f, i * 66f, listContent.width, 58f), label, selectedButtonStyle) && available)
                selectedIndex = i;
        }
        GUI.EndScrollView();

        float detailX = panel.x + listWidth + 38f;
        Rect detailArea = new Rect(detailX, panel.y + 82f, width - listWidth - 56f, height - 144f);
        SpeciesProfile profile = Profiles[Mathf.Clamp(selectedIndex, 0, Profiles.Length - 1)];
        if (!IsProfileUnlocked(selectedIndex))
        {
            GUI.Label(new Rect(detailArea.x + 12f, detailArea.y + 16f, detailArea.width - 24f, 120f),
                "PROFILE LOCKED\n\nReview " + profile.analysesRequired +
                " specimen slide(s) in GREEN LAB to unlock this permanent research reference. Once unlocked, it remains in your Codex across new expeditions. This does not identify a collected specimen.",
                bodyStyle);
        }
        else
        {
            detailScroll = GUI.BeginScrollView(detailArea, detailScroll,
                new Rect(0f, 0f, detailArea.width - 18f, 590f));
            float y = 8f;
            GUI.Label(new Rect(10f, y, detailArea.width - 38f, 54f), profile.scientificName, titleStyle); y += 58f;
            GUI.Label(new Rect(10f, y, detailArea.width - 38f, 30f), profile.group, smallStyle); y += 38f;
            y = DrawSection(detailArea.width, y, "HABITAT", profile.habitat);
            y = DrawSection(detailArea.width, y, "WHAT IT MAY LOOK LIKE", profile.appearance);
            y = DrawSection(detailArea.width, y, "WHY RESEARCHERS STUDY IT", profile.value);
            y = DrawSection(detailArea.width, y, "IDENTIFICATION CAUTION", profile.caution);
            y = DrawSection(detailArea.width, y, "SCIENTIFIC REFERENCE", profile.reference);
            GUI.Label(new Rect(10f, y + 6f, detailArea.width - 38f, 24f), profile.referenceUrl, smallStyle);
            GUI.EndScrollView();
        }

        GUI.Label(new Rect(panel.x + 22f, panel.y + height - 54f, width - 44f, 24f),
            "Knowledge unlocked here remains in your Codex across expeditions; specimen identity still requires evidence.", smallStyle);
        if (GUI.Button(new Rect(panel.x + width - 164f, panel.y + height - 40f, 142f, 28f), "CLOSE  [K / ESC]"))
            CloseCodex();
    }

    private float DrawSection(float width, float y, string heading, string content)
    {
        GUI.Label(new Rect(10f, y, width - 38f, 24f), heading, selectedButtonStyle);
        y += 25f;
        float contentHeight = bodyStyle.CalcHeight(new GUIContent(content), width - 52f);
        GUI.Label(new Rect(12f, y, width - 42f, contentHeight), content, bodyStyle);
        return y + contentHeight + 15f;
    }
}
