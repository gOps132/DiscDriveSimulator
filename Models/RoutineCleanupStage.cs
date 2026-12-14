namespace DiscDriveSimulator.Models;

public class RoutineCleanupStage
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DiscSet Set1 { get; set; }
    public DiscSet Set2 { get; set; }

    // Stage intel as listed on the Zenless Zone Zero Wiki. Display only.
    public string[] BuffedAttributes { get; set; } = Array.Empty<string>();
    public string SpecialEffect { get; set; } = string.Empty;

    public static readonly List<RoutineCleanupStage> AllStages = new()
    {
        new()
        {
            Id = "stage_1",
            BuffedAttributes = new[] { "Ether" },
            SpecialEffect = "Increase the DMG of Special Attacks and EX Special Attacks by 100%.",
            Name = "Monster and Weirdo",
            Description = "Swing Jazz & Chaotic Metal",
            Set1 = DiscSet.SwingJazz,
            Set2 = DiscSet.ChaoticMetal
        },
        new()
        {
            Id = "stage_2",
            BuffedAttributes = new[] { "Ice", "Physical" },
            SpecialEffect = "Agent Daze dealt increases by 30%. Stunned enemies' Stun DMG Multiplier increases by 50%.",
            Name = "Fist and Gun",
            Description = "Hormone Punk & Fanged Metal",
            Set1 = DiscSet.HormonePunk,
            Set2 = DiscSet.FangedMetal
        },
        new()
        {
            Id = "stage_3",
            BuffedAttributes = new[] { "Electric" },
            SpecialEffect = "Dodge Counter DMG increases by 120%. Daze inflicted increases by 80%. When Perfect Dodge is triggered, all squad members recover 10 Energy, with an 8s cooldown.",
            Name = "Hunter and Hound",
            Description = "Shockstar Disco & Thunder Metal",
            Set1 = DiscSet.ShockstarDisco,
            Set2 = DiscSet.ThunderMetal
        },
        new()
        {
            Id = "stage_4",
            BuffedAttributes = new[] { "Electric" },
            SpecialEffect = "Increases Agent Anomaly Buildup Rate by 50%, and Attribute Anomaly DMG by 100%.",
            Name = "Tower and Cannon",
            Description = "Woodpecker Electro & Soul Rock",
            Set1 = DiscSet.WoodpeckerElectro,
            Set2 = DiscSet.SoulRock
        },
        new()
        {
            Id = "stage_5",
            BuffedAttributes = new[] { "Fire" },
            SpecialEffect = "Defensive Assist's Daze increases by 50%. Assist Follow-Up's DMG increases by 100%.",
            Name = "Madman and Follower",
            Description = "Puffer Electro & Inferno Metal",
            Set1 = DiscSet.PufferElectro,
            Set2 = DiscSet.InfernoMetal
        },
        new()
        {
            Id = "stage_6",
            BuffedAttributes = new[] { "Ice", "Ether" },
            SpecialEffect = "Agent Daze dealt increases by 30%. Stunned enemies' Stun DMG Multiplier increases by 50%.",
            Name = "Sharp Fang and Blunt Axe",
            Description = "Freedom Blues & Polar Metal",
            Set1 = DiscSet.FreedomBlues,
            Set2 = DiscSet.PolarMetal
        },
        new()
        {
            Id = "stage_7",
            BuffedAttributes = new[] { "Physical", "Fire" },
            SpecialEffect = "Agent Anomaly Buildup Rate increases by 35%. After triggering an Attribute Anomaly, Agent ATK increases by 25% for 15s, and all squad members generate 20 Energy. This effect can trigger once every 15s.",
            Name = "Hunter and Beast",
            Description = "Chaos Jazz & Proto Punk",
            Set1 = DiscSet.ChaosJazz,
            Set2 = DiscSet.ProtoPunk
        },
        new()
        {
            Id = "stage_8",
            BuffedAttributes = new[] { "Ice", "Ether" },
            SpecialEffect = "Increases Agent Anomaly Buildup Rate by 35%, and Disorder DMG by 60%.",
            Name = "Monster Duet",
            Description = "Branch and Blade Song & Astral Voice",
            Set1 = DiscSet.BranchBladeSong,
            Set2 = DiscSet.AstralVoice
        },
        new()
        {
            Id = "stage_9",
            BuffedAttributes = new[] { "Electric" },
            SpecialEffect = "Aftershocks generate 30% more Daze and deal 50% increased DMG.",
            Name = "Gunslinger vs Guardian",
            Description = "Phaethon's Melody & Shadow Harmony",
            Set1 = DiscSet.PhaethonsMelody,
            Set2 = DiscSet.ShadowHarmony
        },
        new()
        {
            Id = "stage_10",
            BuffedAttributes = new[] { "Ether" },
            SpecialEffect = "Sheer DMG dealt increases by 25%.",
            Name = "Words and Weapons",
            Description = "Yunkui Tales & King of the Summit",
            Set1 = DiscSet.YunkuiTales,
            Set2 = DiscSet.KingOfTheSummit
        },
        new()
        {
            Id = "stage_11",
            BuffedAttributes = new[] { "Electric" },
            SpecialEffect = "Aftershock DMG ignores 35% of the target's All-Attribute RES.",
            Name = "Iron Law and Outlaws",
            Description = "Dawn's Bloom & Moonlight Lullaby",
            Set1 = DiscSet.DawnsBloom,
            Set2 = DiscSet.MoonlightLullaby
        },
        new()
        {
            Id = "stage_12",
            BuffedAttributes = new[] { "Electric", "Physical" },
            SpecialEffect = "While in Ether Veil, Agent's CRIT DMG increases by 48%.",
            Name = "Deceits and Bulwarks",
            Description = "White Water Ballad & Shining Aria",
            Set1 = DiscSet.WhiteWaterBallad,
            Set2 = DiscSet.ShiningAria
        },
        new()
        {
            Id = "stage_13",
            BuffedAttributes = new[] { "Fire", "Ice" },
            SpecialEffect = "Attribute Anomaly, Disorder, and Abloom DMG increase by 36%.",
            Name = "Dragon Taming Chariot",
            Description = "Bunny in Wonderland & Notes From the Chained",
            Set1 = DiscSet.BunnyInWonderland,
            Set2 = DiscSet.NotesFromTheChained
        },
        new()
        {
            Id = "stage_14",
            BuffedAttributes = new[] { "Wind", "Ether" },
            SpecialEffect = "After triggering the Windswept effect, the whole squad's Anomaly Proficiency increases by 90 for 15s.",
            Name = "Pilot and the Rebel Mech",
            Description = "The Sky Ablaze & Wuthering Salon",
            Set1 = DiscSet.TheSkyAblaze,
            Set2 = DiscSet.WutheringSalon
        },
        new()
        {
            Id = "stage_15",
            BuffedAttributes = new[] { "Fire", "Wind" },
            SpecialEffect = "Increases Anomaly Proficiency for the whole squad by 50 points, with an additional 50 points for uncontrolled characters.",
            Name = "Swiftspine and Splitclaw",
            Description = "Feathered Fate & Thorned Rose",
            Set1 = DiscSet.FeatheredFate,
            Set2 = DiscSet.ThornedRose
        }
    };

    // AllStages is in release order; the carousel shows the latest stage first, as the game does.
    public static readonly IReadOnlyList<RoutineCleanupStage> NewestFirst =
        Enumerable.Reverse(AllStages).ToList();

    // What a new or reset player has selected: the first card in the carousel.
    public static string DefaultId => NewestFirst[0].Id;
}
