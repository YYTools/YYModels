namespace YYModels.Models;

public partial class GMSequence
{
    /// <summary>
    /// An interface for track modifiers.
    /// </summary>
    [GameMakerKeyPolymorphic]
    [GameMakerDerivedType(typeof(InvisibleModifier), nameof(InvisibleModifier))]
    [GameMakerDerivedType(typeof(LockedModifier), nameof(LockedModifier))]
    public interface IModifier { }
    
    /// <summary>
    /// A track modifier for visibility.
    /// </summary>
    [YYVersion(0)]
    public class InvisibleModifier : YYRecordBase, IModifier { }

    /// <summary>
    /// A track modifier for locking.
    /// </summary>
    [YYVersion(0)]
    public class LockedModifier : YYRecordBase, IModifier { }
    
    /// <summary>
    /// A track modifier for disabling.
    /// </summary>
    [YYVersion(0)]
    public class DisableModifier : YYRecordBase, IModifier { }
    
    /// <summary>
    /// A track modifier for linking. (not sure?)
    /// </summary>
    [YYVersion(0)]
    public class LinkModifier : YYRecordBase, IModifier { }
}