using UnityEngine;

/// <summary>
/// Lightweight local opponent for BioVerse 3v3 battles.
/// Makes a legal tactical choice from the current battle state; no networking required.
/// </summary>
public static class BioVerseBattleAI
{
    public static BioVerseBattleEngine.BattleAction ChooseAction(
        BioVerseBattleEngine.BattleState state, bool controlPlayerOne)
    {
        if (state == null || state.status != BioVerseBattleEngine.BattleStatus.InProgress)
            return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Guard };

        BioVerseBattleEngine.Team own = controlPlayerOne ? state.playerTwo : state.playerOne;
        BioVerseBattleEngine.Team enemy = controlPlayerOne ? state.playerOne : state.playerTwo;
        BioVerseBattleEngine.Fighter active = own != null ? own.Active : null;
        BioVerseBattleEngine.Fighter target = enemy != null ? enemy.Active : null;

        if (active == null || active.knockedOut || target == null)
            return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Guard };

        // Preserve a nearly defeated fighter when a healthy reserve is available.
        if (active.health * 100 / Mathf.Max(1, active.maxHealth) <= 24)
        {
            int bestIndex = -1;
            int bestHealth = active.health;
            for (int i = 0; i < own.fighters.Count; i++)
            {
                BioVerseBattleEngine.Fighter candidate = own.fighters[i];
                if (i != own.activeIndex && candidate != null && !candidate.knockedOut &&
                    candidate.health > bestHealth)
                {
                    bestHealth = candidate.health;
                    bestIndex = i;
                }
            }
            if (bestIndex >= 0)
                return new BioVerseBattleEngine.BattleAction
                {
                    type = BioVerseBattleEngine.ActionType.Switch,
                    switchToIndex = bestIndex
                };
        }

        // Use the strongest affordable move; recover energy with Guard when depleted.
        if (active.energy >= 3)
            return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Ability, abilityIndex = 3 };
        if (active.energy >= 2)
            return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Ability, abilityIndex = 2 };
        if (active.energy >= 1)
            return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Ability, abilityIndex = 1 };

        return new BioVerseBattleEngine.BattleAction { type = BioVerseBattleEngine.ActionType.Guard };
    }
}
