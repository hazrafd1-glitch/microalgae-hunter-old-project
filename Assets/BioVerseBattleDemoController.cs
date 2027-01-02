using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Local 3v3 BioVerse battle prototype with an actual player team-selection screen.
/// Add to an active scene object and assign the creature collection.
/// </summary>
public class BioVerseBattleDemoController : MonoBehaviour
{
    public BioVerseCreatureCollection collection;
    public BioVersePlayerProgression progression;
    public string playerId = "Player";
    public string opponentId = "BioVerse AI";

    private BioVerseBattleEngine.BattleState battle;
    private readonly List<string> selectedCreatureIds = new List<string>();
    private string message = "Choose three creatures for your Bio-Duel team.";
    private bool rewardGranted;
    private Vector2 rosterScroll;

    private void Awake()
    {
        if (collection == null) collection = FindFirstObjectByType<BioVerseCreatureCollection>();
        if (progression == null) progression = FindFirstObjectByType<BioVersePlayerProgression>();
    }

    private void OnGUI()
    {
        BioVerseVisualTheme.Apply();
        BioVerseVisualTheme.DrawBackdrop();
        if (collection == null)
        {
            DrawPanel("BIOVERSE BIO-DUEL", "Creature collection not found. Assign the scene's BioVerseCreatureCollection in the Inspector.");
            return;
        }

        if (battle == null)
        {
            DrawTeamSelection();
            return;
        }

        if (battle.status != BioVerseBattleEngine.BattleStatus.InProgress)
        {
            DrawPanel("BIOVERSE BIO-DUEL — " + battle.status,
                "YOUR TEAM\n" + TeamText(battle.playerOne) +
                "\nAI TEAM\n" + TeamText(battle.playerTwo) +
                "\n" + message + ProgressText());
            if (GUI.Button(new Rect(24, 270, 240, 42), "BACK TO TEAM SELECT"))
            {
                battle = null;
                selectedCreatureIds.Clear();
            }
            return;
        }

        DrawPanel("BIOVERSE BIO-DUEL  |  TURN " + battle.turn,
            "YOUR ACTIVE CREATURE\n" + FighterText(battle.playerOne.Active) +
            "\n\nAI ACTIVE CREATURE\n" + FighterText(battle.playerTwo.Active) +
            "\n\n" + message);

        float y = 270;
        GUI.Label(new Rect(24, y, 600, 26), "CHOOSE YOUR ACTION");
        y += 32;
        string[] names = { "Basic Pulse (0)", "Toxin Burst • Poison (1)", "Photon Lance • Slow (2)", "Bloom Overdrive • Burn (3)" };
        for (int i = 0; i < 4; i++)
        {
            int ability = i;
            if (GUI.Button(new Rect(24 + (i % 2) * 190, y + (i / 2) * 48, 180, 40), names[i]))
                Submit(new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Ability, abilityIndex = ability });
        }

        if (GUI.Button(new Rect(24, y + 104, 180, 40), "GUARD + ENERGY"))
            Submit(new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Guard });

        float switchY = y + 158;
        GUI.Label(new Rect(24, switchY, 500, 24), "SWITCH CREATURE");
        for (int i = 0; i < battle.playerOne.fighters.Count; i++)
        {
            int index = i;
            BioVerseBattleEngine.Fighter fighter = battle.playerOne.fighters[i];
            GUI.enabled = fighter != null && !fighter.knockedOut && i != battle.playerOne.activeIndex;
            if (GUI.Button(new Rect(24 + i * 190, switchY + 28, 180, 38),
                "Switch to " + (fighter != null ? fighter.displayName : "Unavailable")))
                Submit(new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Switch, switchToIndex = index });
        }
        GUI.enabled = true;
    }

    private void DrawTeamSelection()
    {
        BioVerseVisualTheme.DrawPanel(new Rect(12, 12, 650, 520));
        GUI.Label(new Rect(28, 24, 610, 32), "<size=20><b>BIOVERSE BIO-DUEL — TEAM SELECT</b></size>");
        GUI.Label(new Rect(28, 62, 610, 28), "Select exactly 3 different owned creatures. Selected: " +
            selectedCreatureIds.Count + "/3");

        var owned = collection.OwnedCreatures;
        if (owned == null || owned.Count == 0)
        {
            GUI.Label(new Rect(28, 104, 600, 40), "Your collection is empty. Collect creatures before entering Bio-Duel.");
        }
        else
        {
            rosterScroll = GUI.BeginScrollView(new Rect(28, 100, 610, 330), rosterScroll,
                new Rect(0, 0, 570, Mathf.Max(330, owned.Count * 58)));
            for (int i = 0; i < owned.Count; i++)
            {
                BioVerseOwnedCreature creature = owned[i];
                if (creature == null || string.IsNullOrEmpty(creature.instanceId)) continue;
                BioVerseCreatureDefinition definition;
                string displayName = collection.TryGetDefinition(creature.speciesId, out definition)
                    ? definition.displayName : creature.speciesId;
                if (string.IsNullOrEmpty(displayName)) displayName = creature.speciesId;

                bool selected = selectedCreatureIds.Contains(creature.instanceId);
                string label = (selected ? "[SELECTED]  " : "[  SELECT  ]  ") +
                    displayName + "  | Lv." + creature.level + " | " + creature.speciesId;
                if (GUI.Button(new Rect(0, i * 58, 550, 48), label))
                {
                    if (selected) selectedCreatureIds.Remove(creature.instanceId);
                    else if (selectedCreatureIds.Count < BioVerseBattleEngine.TeamSize)
                        selectedCreatureIds.Add(creature.instanceId);
                    else message = "Your team already has three creatures. Deselect one first.";
                }
            }
            GUI.EndScrollView();
        }

        GUI.Label(new Rect(28, 440, 610, 28), message);
        GUI.enabled = selectedCreatureIds.Count == BioVerseBattleEngine.TeamSize;
        if (GUI.Button(new Rect(28, 476, 220, 38), "START 3v3 VS AI")) StartBattle();
        GUI.enabled = true;
        if (GUI.Button(new Rect(266, 476, 170, 38), "CLEAR TEAM")) selectedCreatureIds.Clear();
        GUI.Label(new Rect(28, 570, 620, 35), ProgressText());
    }

    private void StartBattle()
    {
        BioVerseBattleEngine.Team playerTeam;
        string error;
        if (!BioVerseBattleTeamBuilder.TryBuildTeam(collection, playerId, selectedCreatureIds, out playerTeam, out error))
        {
            message = error;
            return;
        }

        if (collection.catalog == null || collection.catalog.creatures == null)
        {
            message = "Assign a BioVerse creature catalogue before starting.";
            return;
        }

        BioVerseBattleEngine.Team aiTeam = new BioVerseBattleEngine.Team { playerId = opponentId };
        int added = 0;
        for (int i = 0; i < collection.catalog.creatures.Count && added < BioVerseBattleEngine.TeamSize; i++)
        {
            BioVerseCreatureDefinition definition = collection.catalog.creatures[i];
            if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
            BioVerseOwnedCreature dummy = new BioVerseOwnedCreature
            {
                instanceId = "AI-" + definition.id,
                speciesId = definition.id,
                level = 2 + added,
                vitality = 85,
                nutrition = 85,
                cultureCondition = 85
            };
            aiTeam.fighters.Add(BioVerseBattleEngine.CreateFighter(dummy, definition));
            added++;
        }

        if (added != BioVerseBattleEngine.TeamSize)
        {
            message = "The catalogue needs at least three valid creature definitions for the AI team.";
            return;
        }

        rewardGranted = false;
        if (!BioVerseBattleEngine.TryStart(playerTeam, aiTeam, 12345, out battle, out error))
        {
            message = error;
            return;
        }
        message = "Battle started. Choose an action.";
    }

    private void Submit(BioVerseBattleEngine.BattleAction playerAction)
    {
        BioVerseBattleEngine.BattleAction aiAction = BioVerseBattleAI.ChooseAction(battle, true);
        BioVerseBattleEngine.TurnResult result = BioVerseBattleEngine.ResolveTurn(battle, playerAction, aiAction);
        message = result.log;
        if (result.status != BioVerseBattleEngine.BattleStatus.InProgress && !rewardGranted)
        {
            bool won = result.status == BioVerseBattleEngine.BattleStatus.PlayerOneWon;
            bool draw = result.status == BioVerseBattleEngine.BattleStatus.Draw;
            int xp = won ? 100 : draw ? 50 : 35;
            int credits = won ? 50 : draw ? 20 : 15;
            int creatureXp = won ? 60 : 25;

            if (progression != null) progression.Award(xp, credits);
            if (won)
            {
                BioVerseMissionSystem missions = FindFirstObjectByType<BioVerseMissionSystem>();
                if (missions != null) missions.Record(BioVerseMissionObjective.WinBattle);
            }
            if (collection != null && battle.playerOne != null && battle.playerOne.fighters != null)
            {
                for (int i = 0; i < battle.playerOne.fighters.Count; i++)
                {
                    BioVerseBattleEngine.Fighter fighter = battle.playerOne.fighters[i];
                    if (fighter != null && !string.IsNullOrEmpty(fighter.instanceId))
                        collection.AddExperience(fighter.instanceId, creatureXp);
                }
            }

            message = "Battle finished: " + result.status + " | +" + xp +
                " Research XP | +" + credits + " BioCredits | +" + creatureXp + " Creature XP each";
            rewardGranted = true;
        }
    }

    private string ProgressText()
    {
        return progression != null
            ? "RESEARCH RANK " + progression.researchRank + "   XP " + progression.researchXP +
              "/" + progression.XPToNextRank + "   BIOCREDITS " + progression.bioCredits
            : "Progression component not assigned.";
    }

    private static string TeamText(BioVerseBattleEngine.Team team)
    {
        if (team == null || team.fighters == null) return "No team";
        string output = "";
        for (int i = 0; i < team.fighters.Count; i++)
        {
            BioVerseBattleEngine.Fighter fighter = team.fighters[i];
            if (fighter == null) continue;
            output += (i + 1) + ". " + fighter.displayName + " — " +
                (fighter.knockedOut ? "KNOCKED OUT" : "HP " + fighter.health + "/" + fighter.maxHealth) + "\n";
        }
        return output;
    }

    private static string FighterText(BioVerseBattleEngine.Fighter fighter)
    {
        if (fighter == null) return "No active creature";
        string effect = fighter.activeEffect == BioVerseBattleEngine.EffectType.None
            ? "No status" : fighter.activeEffect + " (" + fighter.effectTurnsRemaining + " turns)";
        return fighter.displayName + "  Lv." + fighter.level +
            "\nHP " + fighter.health + "/" + fighter.maxHealth +
            "   Energy " + fighter.energy + "/" + BioVerseBattleEngine.MaxEnergy +
            "\nATK " + fighter.attack + "  DEF " + fighter.defence + "  SPD " + fighter.speed +
            "\nSTATUS: " + effect;
    }

    private static void DrawPanel(string heading, string body)
    {
        BioVerseVisualTheme.DrawPanel(new Rect(12, 12, 650, 235));
        GUI.Label(new Rect(24, 24, 620, 32), "<size=20><b>" + heading + "</b></size>");
        GUI.Label(new Rect(24, 62, 610, 175), "<size=13>" + body + "</size>");
    }
}