using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Drop-in prototype UI for testing a local 3v3 BioVerse battle.
/// Add this component to an active scene object and assign the player's collection.
/// The opponent team is generated from the first three catalogue entries for prototype testing.
/// </summary>
public class BioVerseBattleDemoController : MonoBehaviour
{
    public BioVerseCreatureCollection collection;
    public BioVersePlayerProgression progression;
    public string playerId = "Player";
    public string opponentId = "BioVerse AI";
    private BioVerseBattleEngine.BattleState battle;
    private string message = "Prepare a team of three creatures to begin.";
    private bool rewardGranted;

    private void Awake()
    {
        if (collection == null) collection = FindFirstObjectByType<BioVerseCreatureCollection>();
        if (progression == null) progression = FindFirstObjectByType<BioVersePlayerProgression>();
    }

    private void OnGUI()
    {
        if (collection == null)
        {
            DrawPanel("BIOVERSE BIO-DUEL", "Creature collection not found. Assign the scene's BioVerseCreatureCollection in the Inspector.");
            return;
        }

        if (battle == null)
        {
            DrawPanel("BIOVERSE BIO-DUEL", "3 vs 3  |  Turn-based tactical creature battle\n\n" + message +
                (progression != null ? "\n\nRESEARCH RANK " + progression.researchRank +
                "   XP " + progression.researchXP + "   BIOCREDITS " + progression.bioCredits : ""));
            if (GUI.Button(new Rect(24, 112, 240, 42), "START 3v3 VS AI")) StartBattle();
            return;
        }

        if (battle.status != BioVerseBattleEngine.BattleStatus.InProgress)
        {
            DrawPanel("BIOVERSE BIO-DUEL — " + battle.status,
                "YOUR TEAM\n" + TeamText(battle.playerOne) +
                "\n\nAI TEAM\n" + TeamText(battle.playerTwo) +
                "\n\n" + message +
                (progression != null ? "\n\nRESEARCH RANK " + progression.researchRank +
                "   XP " + progression.researchXP + "   BIOCREDITS " + progression.bioCredits : ""));
            if (GUI.Button(new Rect(24, 270, 240, 42), "BATTLE AGAIN")) battle = null;
            return;
        }

        DrawPanel("BIOVERSE BIO-DUEL  |  TURN " + battle.turn,
            "YOUR ACTIVE CREATURE\n" + FighterText(battle.playerOne.Active) +
            "\n\nAI ACTIVE CREATURE\n" + FighterText(battle.playerTwo.Active) +
            "\n\n" + message);

        float y = 270;
        GUI.Label(new Rect(24, y, 600, 26), "CHOOSE YOUR ACTION");
        y += 32;
        for (int i = 0; i < 4; i++)
        {
            int ability = i;
            string[] names = { "Basic Pulse (0)", "Toxin Burst (1)", "Photon Lance (2)", "Bloom Overdrive (3)" };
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
            var fighter = battle.playerOne.fighters[i];
            GUI.enabled = fighter != null && !fighter.knockedOut && i != battle.playerOne.activeIndex;
            if (GUI.Button(new Rect(24 + i * 190, switchY + 28, 180, 38),
                "Switch to " + (fighter != null ? fighter.displayName : "Unavailable")))
                Submit(new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Switch, switchToIndex = index });
        }
        GUI.enabled = true;

        if (battle.status != BioVerseBattleEngine.BattleStatus.InProgress)
        {
            GUI.Label(new Rect(24, switchY + 80, 600, 30), "RESULT: " + battle.status);
            if (GUI.Button(new Rect(24, switchY + 115, 180, 38), "BATTLE AGAIN")) battle = null;
        }
    }

    private void StartBattle()
    {
        var owned = collection.OwnedCreatures;
        if (owned == null || owned.Count < BioVerseBattleEngine.TeamSize)
        {
            message = "You need at least three collected creatures. Collect and add them to your collection first.";
            return;
        }

        var playerIds = new List<string>();
        for (int i = 0; i < owned.Count && playerIds.Count < BioVerseBattleEngine.TeamSize; i++)
            if (owned[i] != null && !string.IsNullOrEmpty(owned[i].instanceId)) playerIds.Add(owned[i].instanceId);

        BioVerseBattleEngine.Team playerTeam;
        string error;
        if (!BioVerseBattleTeamBuilder.TryBuildTeam(collection, playerId, playerIds, out playerTeam, out error))
        {
            message = error;
            return;
        }

        BioVerseBattleEngine.Team aiTeam = new BioVerseBattleEngine.Team { playerId = opponentId };
        if (collection.catalog == null || collection.catalog.creatures == null)
        {
            message = "Assign a BioVerse creature catalogue before starting.";
            return;
        }

        int added = 0;
        for (int i = 0; i < collection.catalog.creatures.Count && added < BioVerseBattleEngine.TeamSize; i++)
        {
            BioVerseCreatureDefinition definition = collection.catalog.creatures[i];
            if (definition == null || string.IsNullOrEmpty(definition.id)) continue;
            var dummy = new BioVerseOwnedCreature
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
        var aiAction = BioVerseBattleAI.ChooseAction(battle, true);
        var result = BioVerseBattleEngine.ResolveTurn(battle, playerAction, aiAction);
        message = result.log;
        if (result.status != BioVerseBattleEngine.BattleStatus.InProgress)
        {
            if (!rewardGranted && progression != null)
            {
                bool won = result.status == BioVerseBattleEngine.BattleStatus.PlayerOneWon;
                bool draw = result.status == BioVerseBattleEngine.BattleStatus.Draw;
                int xp = won ? 100 : draw ? 50 : 35;
                int credits = won ? 50 : draw ? 20 : 15;
                progression.Award(xp, credits);
                message = "Battle finished: " + result.status + "  |  +" + xp +
                    " Research XP  |  +" + credits + " BioCredits";
                rewardGranted = true;
            }
            else message = "Battle finished: " + result.status;
        }
    }

    private static string TeamText(BioVerseBattleEngine.Team team)
    {
        if (team == null || team.fighters == null) return "No team";
        string output = "";
        for (int i = 0; i < team.fighters.Count; i++)
        {
            var fighter = team.fighters[i];
            if (fighter == null) continue;
            output += (i + 1) + ". " + fighter.displayName + " — " +
                (fighter.knockedOut ? "KNOCKED OUT" : "HP " + fighter.health + "/" + fighter.maxHealth) + "\n";
        }
        return output;
    }

    private static string FighterText(BioVerseBattleEngine.Fighter fighter)
    {
        if (fighter == null) return "No active creature";
        return fighter.displayName + "  Lv." + fighter.level +
            "\nHP " + fighter.health + "/" + fighter.maxHealth +
            "   Energy " + fighter.energy + "/" + BioVerseBattleEngine.MaxEnergy +
            "\nATK " + fighter.attack + "  DEF " + fighter.defence + "  SPD " + fighter.speed;
    }

    private static void DrawPanel(string heading, string body)
    {
        GUI.Box(new Rect(12, 12, 590, 235), "");
        GUI.Label(new Rect(24, 24, 560, 32), "<size=20><b>" + heading + "</b></size>");
        GUI.Label(new Rect(24, 62, 555, 160), "<size=13>" + body + "</size>");
    }
}
