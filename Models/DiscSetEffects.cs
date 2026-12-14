namespace DiscDriveSimulator.Models;

public record SetEffect(string TwoPiece, string FourPiece);

// Drive Disc set bonuses, taken from the set infoboxes on the Zenless Zone Zero Wiki
// (https://zenless-zone-zero.fandom.com/wiki/Drive_Disc, CC BY-SA). The simulator only
// displays these; nothing here affects rolls.
public static class DiscSetEffects
{
    public static readonly IReadOnlyDictionary<DiscSet, SetEffect> All = new Dictionary<DiscSet, SetEffect>
    {
        [DiscSet.SwingJazz] = new(
            "Energy Regen increases by 20%.",
            "Launching a Chain Attack or Ultimate increases all squad members' DMG by 15% for 12s. Passive effects of the same name do not stack."),
        [DiscSet.ChaoticMetal] = new(
            "Increases Ether DMG by 10%.",
            "The equipper's CRIT DMG increases by 20%. When any character in the squad triggers Corruption's additional DMG, this effect further increases by 5.5% for 8s, stacking up to 6 times. Repeated triggers reset the duration."),
        [DiscSet.HormonePunk] = new(
            "Increases ATK by 10%.",
            "Upon entering combat or switching in, its user's ATK increases by 25% for 10s. This effect can trigger once every 20s."),
        [DiscSet.FangedMetal] = new(
            "Increases Physical DMG by 10%.",
            "Whenever a squad member inflicts Assault on an enemy, the equipper deals 35% additional DMG to the target for 12s."),
        [DiscSet.ShockstarDisco] = new(
            "Increases Impact by 6%.",
            "Basic Attacks, Dash Attacks, and Dodge Counters inflict 20% more Daze to the main target."),
        [DiscSet.ThunderMetal] = new(
            "Increases Electric DMG by 10%.",
            "As long as an enemy in combat is Shocked, the equipper's ATK is increased by 28%."),
        [DiscSet.WoodpeckerElectro] = new(
            "Increases CRIT Rate by 8%.",
            "Landing a critical hit on an enemy with a Basic Attack, Dodge Counter, or EX Special Attack increases the equipper's ATK by 9% for 6s. The buff duration for different skills are calculated separately."),
        [DiscSet.SoulRock] = new(
            "Increases DEF by 16%.",
            "Upon receiving an enemy attack and losing HP, the equipper takes 40% less DMG for 2.5s. This effect can trigger once every 15s."),
        [DiscSet.PufferElectro] = new(
            "Increases PEN Ratio by 8%.",
            "Ultimate DMG increases by 20%. Launching an Ultimate increases the equipper's ATK by 15% for 12s."),
        [DiscSet.InfernoMetal] = new(
            "Increases Fire DMG by 10%.",
            "Upon hitting a Burning enemy, the equipper's CRIT Rate is increased by 28% for 8s."),
        [DiscSet.FreedomBlues] = new(
            "Increases Anomaly Proficiency by 30.",
            "When an EX Special Attack hits an enemy, reduce the target's Anomaly Buildup RES to the equipper's Attribute by 20% for 8s. This effect does not stack with others of the same attribute."),
        [DiscSet.PolarMetal] = new(
            "Increases Ice DMG by 10%.",
            "Increase the DMG of Basic Attack and Dash Attack by 20%. When any squad member inflicts Freeze or Shatter, this effect increases by an additional 20% for 12s."),
        [DiscSet.ChaosJazz] = new(
            "Anomaly Proficiency +30",
            "Fire DMG and Electric DMG increases by 15%. While off-field, EX Special Attack and Assist Attack DMG increases by 20%. When switching on-field, this buff continues for 5s, and this continuation effect can trigger once every 7.5s."),
        [DiscSet.ProtoPunk] = new(
            "Increases Shield effect by 15%",
            "When any squad member triggers a Defensive Assist or Evasive Assist, all squad members deal 15% increased DMG, lasting 10s. Passive effects of the same name do not stack."),
        [DiscSet.BranchBladeSong] = new(
            "CRIT DMG +16%",
            "When Anomaly Mastery exceeds or equals 115 points, the equipper's CRIT DMG increases by 30%. When any squad member applies Freeze or triggers the Shatter effect on an enemy, the equipper's CRIT Rate increases by 12%, lasting 15s."),
        [DiscSet.AstralVoice] = new(
            "ATK +10%",
            "Whenever any squad member enters the field using a Quick Assist, all squad members gain 1 stack of Astral, up to a maximum of 3 stacks, and lasting 15s. Repeated triggers reset the duration. Each stack of Astral increases the DMG dealt by the character entering the field using a Quick Assist by 8%. Only one instance of this effect can exist in the same squad."),
        [DiscSet.PhaethonsMelody] = new(
            "Anomaly Mastery +8%.",
            "When any squad member uses an EX Special Attack, the equipper's Anomaly Proficiency increases by 45 for 8s. If the character using the EX Special Attack is not the equipper, the equipper's Ether DMG is increased by 25%."),
        [DiscSet.ShadowHarmony] = new(
            "The DMG of Aftershocks and Dash Attacks is increased by 15%.",
            "Upon hitting an enemy with an Aftershock or Dash Attack, if the DMG dealt aligns with the equipper's attribute, the equipper gains 1 stack of a buff effect, at most once per use of a skill. For each stack, the equipper's ATK increases by 4%, and CRIT Rate increases by 4%. The effect can stack up to 3 times and lasts for 15s. Repeated triggers reset the duration."),
        [DiscSet.YunkuiTales] = new(
            "HP +10%",
            "When using EX Special Attack, Chain Attack, or Ultimate, CRIT Rate increases by 4%, stacking up to 3 times and lasting 15s. Repeated triggers reset the duration. When having 3 stacks of this effect, Sheer DMG increases by 10%."),
        [DiscSet.KingOfTheSummit] = new(
            "Increases Daze of attacks by 6%",
            "When the equipper is a Stun character and uses an EX Special Attack or Chain Attack, increases CRIT DMG of all squad members by 15%, and when the equipper's CRIT Rate is more than or equal to 50%, further increases CRIT DMG by 15%, lasting 15s. Repeated triggers reset the duration. Passive effects of the same name do not stack."),
        [DiscSet.DawnsBloom] = new(
            "Increases Basic Attack DMG by 15%.",
            "Increases Basic Attack DMG by 20%. When equipped by an Attack character, using an EX Special Attack or Ultimate will further increase Basic Attack DMG by 20% for 25s. Repeated triggers reset the duration."),
        [DiscSet.MoonlightLullaby] = new(
            "Increases Energy Regen by 20%",
            "When the equipper is a Support character and uses an EX Special Attack or Ultimate, the DMG dealt by all squad members increases by 18% for 25s. Repeated triggers reset the duration. Passive effects of the same name do not stack."),
        [DiscSet.WhiteWaterBallad] = new(
            "Increases Physical DMG by 10%.",
            "When the equipper is within any Ether Veil, their CRIT Rate increases by 10%. After leaving Ether Veil, this bonus remains for 15s. If the equipper is an Attack character, activating an Ether Veil or extending an Ether Veil grants an additional 10% CRIT Rate and 10% ATK for 30s. Repeated triggers reset the duration."),
        [DiscSet.ShiningAria] = new(
            "Increases Ether DMG by 10%.",
            "When the equipper's Basic Attack hits an enemy, their Anomaly Proficiency Increases by 36, lasting 8s. Repeated triggers reset the duration. When any enemy on the field is stunned, the equipper's DMG increases by 25% for 18s. Repeated triggers reset the duration."),
        [DiscSet.BunnyInWonderland] = new(
            "HP +10%",
            "When the equipper is a Defense character: When the equipper launches an EX Special Attack or any squad member triggers a Defensive Assist or Evasive Assist, all squad members' DMG increases by 6%, stacking up to 3 times, lasting 25s. Stacks decay one at a time, and duration refreshes when gained or decayed. Passive effects of the same name do not stack."),
        [DiscSet.NotesFromTheChained] = new(
            "Ice DMG +10%",
            "When the equipper triggers Abloom, their Anomaly Proficiency increases by 48 for 30s; repeated triggers reset the duration. When the equipper triggers a Freeze effect, their All-Attribute Anomaly DMG and Disorder DMG increase by 16% for 30s; repeated triggers reset the duration."),
        [DiscSet.TheSkyAblaze] = new(
            "Ether DMG +10%",
            "When the equipper is an Ether attribute Agent, their CRIT DMG increases by 30%. When the equipper uses an EX Special Attack or Ultimate, their ATK increases by 10% for 30s. Repeated triggers reset the duration."),
        [DiscSet.WutheringSalon] = new(
            "Wind DMG +10%",
            "When the equipper uses an EX Special Attack, their Anomaly Proficiency increases by 25 for 40s, stacking up to 2 times. Repeated triggers reset the duration. When the equipper triggers Windswept, their DMG increases by 18% for 40s. Repeated triggers reset the duration."),
        [DiscSet.FeatheredFate] = new(
            "Anomaly Proficiency +30",
            "When the equipper enters the battlefield or is switched in as the active character, they gain the following buff: Anomaly Proficiency increases by 50. If the equipper is a Lumiflux character, Attribute Anomaly DMG increases by 15%, lasting 15s. This buff remains active while the equipper is off-field."),
        [DiscSet.ThornedRose] = new(
            "DEF +16%",
            "The equipper's DMG increases by 15%. When the equipper's initial DEF is at least 1,000/1,800, CRIT Rate increases by 8/16%."),
    };

    // Every real set, in enum order. SetAlpha and SetBeta are placeholders.
    public static readonly DiscSet[] SelectableSets = Enum.GetValues<DiscSet>()
        .Where(s => s != DiscSet.SetAlpha && s != DiscSet.SetBeta)
        .ToArray();

    public static SetEffect For(DiscSet set) =>
        All.TryGetValue(set, out var effect) ? effect : new SetEffect(string.Empty, string.Empty);
}
