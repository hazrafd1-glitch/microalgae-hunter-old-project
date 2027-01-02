using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deterministic, data-driven 3v3 BioVerse battle rules.
/// This is the shared rules layer for local AI and future online PvP.
/// It is not a networking transport or a finished online matchmaking service.
/// </summary>
public static class BioVerseBattleEngine
{
    public const int TeamSize = 3;
    public const int StartingEnergy = 3;
    public const int MaxEnergy = 5;

    public enum ActionType { Ability, Switch, Guard }
    public enum EffectType { None, Poisoned, Slowed, Burning }
    public enum BattleStatus { Ready, InProgress, PlayerOneWon, PlayerTwoWon, Draw }

    [Serializable]
    public class Fighter
    {
        public string instanceId;
        public string speciesId;
        public string displayName;
        public string battleRole;
        public int level = 1;
        public int maxHealth = 100;
        public int health = 100;
        public int speed = 10;
        public int attack = 18;
        public int defence = 10;
        public int energy = StartingEnergy;
        public bool guarding;
        public bool knockedOut;
        public EffectType activeEffect = EffectType.None;
        public int effectTurnsRemaining;
        public int effectDamagePerTurn;
        public int speedBeforeEffect;

        public Fighter Copy()
        {
            return (Fighter)MemberwiseClone();
        }
    }

    [Serializable]
    public class Team
    {
        public string playerId;
        public List<Fighter> fighters = new List<Fighter>();
        public int activeIndex;

        public Fighter Active
        {
            get
            {
                if (fighters == null || activeIndex < 0 || activeIndex >= fighters.Count) return null;
                return fighters[activeIndex];
            }
        }

        public bool HasStandingFighter()
        {
            if (fighters == null) return false;
            for (int i = 0; i < fighters.Count; i++)
                if (fighters[i] != null && !fighters[i].knockedOut && fighters[i].health > 0) return true;
            return false;
        }
    }

    [Serializable]
    public class BattleAction
    {
        public ActionType type = ActionType.Ability;
        public int abilityIndex;
        public int switchToIndex = -1;
    }

    [Serializable]
    public class TurnResult
    {
        public int turn;
        public string log = "";
        public BattleStatus status;
        public int playerOneHealth;
        public int playerTwoHealth;
    }

    [Serializable]
    public class BattleState
    {
        public int turn = 1;
        public int seed = 12345;
        public BattleStatus status = BattleStatus.Ready;
        public Team playerOne = new Team();
        public Team playerTwo = new Team();
    }

    /// <summary>Build a battle fighter from an owned creature and its catalogue definition.</summary>
    public static Fighter CreateFighter(BioVerseOwnedCreature owned, BioVerseCreatureDefinition definition)
    {
        if (owned == null || definition == null) return null;
        int level = Mathf.Clamp(owned.level, 1, 50);
        int conditionBonus = Mathf.RoundToInt((owned.vitality + owned.nutrition + owned.cultureCondition) / 30f);
        string role = string.IsNullOrEmpty(definition.battleRole) ? "Balanced" : definition.battleRole;
        int attack = 16 + level * 2 + conditionBonus;
        int defence = 10 + level + conditionBonus;
        int speed = 10 + level / 2;
        if (Contains(role, "Support")) { defence += 5; attack -= 2; }
        else if (Contains(role, "Control")) { speed += 4; attack -= 1; }
        else if (Contains(role, "Striker")) { attack += 5; defence -= 2; }

        return new Fighter
        {
            instanceId = owned.instanceId,
            speciesId = definition.id,
            displayName = string.IsNullOrEmpty(definition.displayName) ? definition.scientificName : definition.displayName,
            battleRole = role,
            level = level,
            maxHealth = 90 + level * 5 + conditionBonus * 3,
            health = 90 + level * 5 + conditionBonus * 3,
            attack = Mathf.Max(1, attack),
            defence = Mathf.Max(1, defence),
            speed = Mathf.Max(1, speed),
            energy = StartingEnergy
        };
    }

    public static bool TryStart(Team one, Team two, int seed, out BattleState state, out string error)
    {
        state = null;
        error = "";
        if (!ValidTeam(one) || !ValidTeam(two))
        {
            error = "Each player must select exactly three valid creatures.";
            return false;
        }

        state = new BattleState
        {
            seed = seed == 0 ? 12345 : seed,
            status = BattleStatus.InProgress,
            playerOne = CloneTeam(one),
            playerTwo = CloneTeam(two)
        };
        return true;
    }

    /// <summary>
    /// Resolves both submitted actions as one turn. The caller must validate that each
    /// player submitted only one action for the current turn before invoking this method.
    /// </summary>
    public static TurnResult ResolveTurn(BattleState state, BattleAction one, BattleAction two)
    {
        if (state == null || state.status != BattleStatus.InProgress)
            return Result(state, "Battle is not active.");

        if (!ValidAction(state.playerOne, one) || !ValidAction(state.playerTwo, two))
            return Result(state, "Invalid action. Turn was not advanced.");

        state.playerOne.Active.guarding = false;
        state.playerTwo.Active.guarding = false;

        string statusLog = ProcessEffect(state.playerOne.Active);
        statusLog += ProcessEffect(state.playerTwo.Active);
        EnsureActiveFighter(state.playerOne);
        EnsureActiveFighter(state.playerTwo);
        if (!state.playerOne.HasStandingFighter() || !state.playerTwo.HasStandingFighter())
        {
            if (!state.playerOne.HasStandingFighter() && !state.playerTwo.HasStandingFighter()) state.status = BattleStatus.Draw;
            else if (!state.playerTwo.HasStandingFighter()) state.status = BattleStatus.PlayerOneWon;
            else state.status = BattleStatus.PlayerTwoWon;
            return Result(state, string.IsNullOrEmpty(statusLog) ? "A creature was defeated by a status effect." : statusLog);
        }

        bool oneFirst = state.playerOne.Active.speed >= state.playerTwo.Active.speed;
        if (oneFirst)
        {
            ApplyAction(state, state.playerOne, state.playerTwo, one, "Player 1");
            if (state.playerTwo.HasStandingFighter())
                ApplyAction(state, state.playerTwo, state.playerOne, two, "Player 2");
        }
        else
        {
            ApplyAction(state, state.playerTwo, state.playerOne, two, "Player 2");
            if (state.playerOne.HasStandingFighter())
                ApplyAction(state, state.playerOne, state.playerTwo, one, "Player 1");
        }

        EnsureActiveFighter(state.playerOne);
        EnsureActiveFighter(state.playerTwo);
        state.turn++;
        if (!state.playerOne.HasStandingFighter() && !state.playerTwo.HasStandingFighter())
            state.status = BattleStatus.Draw;
        else if (!state.playerTwo.HasStandingFighter())
            state.status = BattleStatus.PlayerOneWon;
        else if (!state.playerOne.HasStandingFighter())
            state.status = BattleStatus.PlayerTwoWon;

        return Result(state, string.IsNullOrEmpty(statusLog) ? "Turn resolved." : statusLog + " Turn resolved.");
    }

    private static void ApplyAction(BattleState state, Team actor, Team opponent, BattleAction action, string label)
    {
        Fighter active = actor.Active;
        if (active == null || active.knockedOut) return;

        if (action.type == ActionType.Switch)
        {
            active.guarding = false;
            actor.activeIndex = action.switchToIndex;
            return;
        }
        if (action.type == ActionType.Guard)
        {
            active.guarding = true;
            active.energy = Mathf.Min(MaxEnergy, active.energy + 1);
            return;
        }

        Fighter target = opponent.Active;
        if (target == null || target.knockedOut) return;

        // Four generic move archetypes. Species-specific names/effects can be mapped later.
        int cost = action.abilityIndex == 0 ? 0 : action.abilityIndex == 1 ? 1 : action.abilityIndex == 2 ? 2 : 3;
        if (active.energy < cost) return;

        active.energy -= cost;
        int power = action.abilityIndex == 0 ? 1 : action.abilityIndex == 1 ? 2 : action.abilityIndex == 2 ? 3 : 4;
        int rawDamage = active.attack * power / 2;
        int damage = Mathf.Max(1, rawDamage - target.defence / 2);
        if (target.guarding) damage = Mathf.Max(1, damage / 2);
        target.health = Mathf.Max(0, target.health - damage);

        if (target.health > 0 && !target.guarding)
        {
            if (action.abilityIndex == 1) ApplyEffect(target, EffectType.Poisoned, 2, Mathf.Max(2, target.maxHealth / 20));
            else if (action.abilityIndex == 2) ApplyEffect(target, EffectType.Slowed, 2, 0);
            else if (action.abilityIndex == 3) ApplyEffect(target, EffectType.Burning, 2, Mathf.Max(3, target.maxHealth / 12));
        }

        if (target.health == 0)
        {
            target.knockedOut = true;
            EnsureActiveFighter(opponent);
        }
        active.energy = Mathf.Min(MaxEnergy, active.energy + 1);
    }

    private static void ApplyEffect(Fighter target, EffectType effect, int turns, int damagePerTurn)
    {
        if (target == null || target.knockedOut) return;
        if (target.activeEffect == EffectType.Slowed && effect != EffectType.Slowed && target.speedBeforeEffect > 0)
            target.speed = target.speedBeforeEffect;

        if (effect == EffectType.Slowed && target.activeEffect != EffectType.Slowed)
        {
            target.speedBeforeEffect = target.speed;
            target.speed = Mathf.Max(1, Mathf.RoundToInt(target.speed * 0.7f));
        }
        target.activeEffect = effect;
        target.effectTurnsRemaining = turns;
        target.effectDamagePerTurn = damagePerTurn;
    }

    private static string ProcessEffect(Fighter fighter)
    {
        if (fighter == null || fighter.knockedOut || fighter.activeEffect == EffectType.None ||
            fighter.effectTurnsRemaining <= 0) return "";

        string log = fighter.displayName + " is " + fighter.activeEffect + ". ";
        if (fighter.activeEffect == EffectType.Poisoned || fighter.activeEffect == EffectType.Burning)
        {
            fighter.health = Mathf.Max(0, fighter.health - fighter.effectDamagePerTurn);
            log += "Status damage: " + fighter.effectDamagePerTurn + ". ";
            if (fighter.health <= 0)
            {
                fighter.knockedOut = true;
                ClearEffect(fighter);
                return log + fighter.displayName + " was defeated. ";
            }
        }

        fighter.effectTurnsRemaining--;
        if (fighter.effectTurnsRemaining <= 0) ClearEffect(fighter);
        return log;
    }

    private static void ClearEffect(Fighter fighter)
    {
        if (fighter == null) return;
        if (fighter.activeEffect == EffectType.Slowed && fighter.speedBeforeEffect > 0)
            fighter.speed = fighter.speedBeforeEffect;
        fighter.activeEffect = EffectType.None;
        fighter.effectTurnsRemaining = 0;
        fighter.effectDamagePerTurn = 0;
        fighter.speedBeforeEffect = 0;
    }

    private static void EnsureActiveFighter(Team team)
    {
        if (team == null || (team.Active != null && !team.Active.knockedOut && team.Active.health > 0)) return;
        if (team == null || team.fighters == null) return;
        for (int i = 0; i < team.fighters.Count; i++)
        {
            Fighter fighter = team.fighters[i];
            if (fighter != null && !fighter.knockedOut && fighter.health > 0)
            {
                team.activeIndex = i;
                return;
            }
        }
    }

    private static bool ValidTeam(Team team)
    {
        if (team == null || team.fighters == null || team.fighters.Count != TeamSize) return false;
        if (team.activeIndex < 0 || team.activeIndex >= TeamSize) return false;
        for (int i = 0; i < team.fighters.Count; i++)
            if (team.fighters[i] == null || string.IsNullOrEmpty(team.fighters[i].speciesId) ||
                team.fighters[i].health <= 0 || team.fighters[i].maxHealth <= 0) return false;
        return true;
    }

    private static bool ValidAction(Team team, BattleAction action)
    {
        if (team == null || team.Active == null || action == null) return false;
        if (action.type == ActionType.Switch)
            return action.switchToIndex >= 0 && action.switchToIndex < team.fighters.Count &&
                   action.switchToIndex != team.activeIndex && team.fighters[action.switchToIndex] != null &&
                   !team.fighters[action.switchToIndex].knockedOut && team.fighters[action.switchToIndex].health > 0;
        if (action.type == ActionType.Guard) return true;
        if (action.type != ActionType.Ability || action.abilityIndex < 0 || action.abilityIndex > 3) return false;
        return team.Active.energy >= action.abilityIndex;
    }

    private static Team CloneTeam(Team source)
    {
        Team clone = new Team { playerId = source.playerId, activeIndex = source.activeIndex };
        for (int i = 0; i < source.fighters.Count; i++) clone.fighters.Add(source.fighters[i].Copy());
        return clone;
    }

    private static TurnResult Result(BattleState state, string message)
    {
        return new TurnResult
        {
            turn = state != null ? state.turn : 0,
            log = message,
            status = state != null ? state.status : BattleStatus.Ready,
            playerOneHealth = state != null && state.playerOne.Active != null ? state.playerOne.Active.health : 0,
            playerTwoHealth = state != null && state.playerTwo.Active != null ? state.playerTwo.Active.health : 0
        };
    }

    private static bool Contains(string value, string token)
    {
        return !string.IsNullOrEmpty(value) && value.IndexOf(token, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}
