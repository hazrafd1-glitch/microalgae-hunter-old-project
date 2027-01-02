using System.Collections.Generic;

/// <summary>
/// Converts three selected owned-creature instance IDs into a battle-ready BioVerse team.
/// Keeps team selection separate from battle rules and persistent collection data.
/// </summary>
public static class BioVerseBattleTeamBuilder
{
    public static bool TryBuildTeam(
        BioVerseCreatureCollection collection,
        string playerId,
        IList<string> selectedInstanceIds,
        out BioVerseBattleEngine.Team team,
        out string error)
    {
        team = null;
        error = "";

        if (collection == null)
        {
            error = "Creature collection is missing.";
            return false;
        }
        if (selectedInstanceIds == null || selectedInstanceIds.Count != BioVerseBattleEngine.TeamSize)
        {
            error = "Select exactly three creatures for your Bio-Duel team.";
            return false;
        }

        var uniqueIds = new HashSet<string>();
        var result = new BioVerseBattleEngine.Team { playerId = playerId ?? "" };

        for (int i = 0; i < selectedInstanceIds.Count; i++)
        {
            string instanceId = selectedInstanceIds[i];
            if (string.IsNullOrEmpty(instanceId) || !uniqueIds.Add(instanceId))
            {
                error = "Each team slot must contain a different owned creature.";
                return false;
            }

            BioVerseOwnedCreature owned = collection.FindOwned(instanceId);
            if (owned == null)
            {
                error = "A selected creature is not in your collection.";
                return false;
            }

            BioVerseCreatureDefinition definition;
            if (!collection.TryGetDefinition(owned.speciesId, out definition))
            {
                error = "A selected creature is missing its catalogue definition.";
                return false;
            }

            BioVerseBattleEngine.Fighter fighter =
                BioVerseBattleEngine.CreateFighter(owned, definition);
            if (fighter == null)
            {
                error = "A selected creature could not be prepared for battle.";
                return false;
            }

            result.fighters.Add(fighter);
        }

        team = result;
        return true;
    }
}
