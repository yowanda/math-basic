namespace Boncvatra.Core
{
    /// <summary>
    /// Categories for memories based on their narrative focus
    /// </summary>
    public enum MemoryCategory
    {
        Personal,     // Self-reflection, identity
        Relationship, // Connections with characters
        Journey,      // Travel, exploration, growth
        Identity      // Core sense of self
    }

    /// <summary>
    /// Memory tier determines significance and weight
    /// </summary>
    public enum MemoryTier
    {
        Fragile,   // Minor memories, easily forgotten
        Enduring,  // Important memories, persist longer
        Defining,  // Core memories that shape identity
        Scar       // Traumatic memories with deep impact
    }

    /// <summary>
    /// The Wanderer's physical form progression
    /// </summary>
    public enum HumanityStage
    {
        Skeleton, // Starting form - barely human
        Flesh,    // First transformation - gaining humanity
        Blood,    // Second transformation - more human
        Human     // Final form - fully human
    }

    /// <summary>
    /// The Wanderer's emotional/spiritual state
    /// </summary>
    public enum SoulState
    {
        Uncertain,     // Lost, confused about purpose
        Searching,     // Actively seeking answers
        Understanding, // Gaining clarity
        Acceptance     // Peace with existence
    }

    /// <summary>
    /// Relationship depth with characters
    /// </summary>
    public enum BondState
    {
        Stranger,      // No relationship
        Familiar,      // Recognized but distant
        Trusted,       // Can rely on each other
        Precious,      // Deep emotional connection
        Irreplaceable  // Unbreakable bond
    }

    /// <summary>
    /// Skill tree paths - Bone (offense), Blood (defense), Soul (magic)
    /// </summary>
    public enum SkillPath
    {
        Bone,  // Melee/ranged offensive skills
        Blood, // Defensive/healing skills
        Soul   // Memory/magic skills
    }

    /// <summary>
    /// Final ending types based on journey choices
    /// </summary>
    public enum EndingType
    {
        Home,       // Return to humanity, live among people
        Continuance,// Continue the journey, keep searching
        Echo,       // Impact others, leave lasting legacy
        Ash         // Fade away, return to nothing
    }

    /// <summary>
    /// Quest progress states
    /// </summary>
    public enum QuestState
    {
        Locked,    // Not yet available
        Active,   // Currently in progress
        Completed,// Successfully finished
        Failed    // Failed or abandoned
    }
}
