namespace YYModels.Models;


/// <summary>
/// Transformation data for an item in a UI layer.
/// </summary>
[YYVersion(1)]
public class InstanceFlexProps : IResourceBase
{
    public string ResourceVersion { get; set; }

    [GameMakerIgnore]
    public string ResourceName { get; set; }

    [GameMakerProperty("resourceType")]
    public string ResourceType => nameof(InstanceFlexProps);

    /// <summary>
    /// The <see cref="Origin"/> of the item.
    /// </summary>
    [GameMakerProperty("anchor")]
    public Origin Anchor { get; set; }

    /// <summary>
    /// Whether to keep the aspect ratio of the sprite.
    /// </summary>
    [GameMakerProperty("keepAspect")]
    public bool KeepAspectRatio { get; set; }

    /// <summary>
    /// Whether to stretch the height of the item.
    /// </summary>
    [GameMakerProperty("stretchHeight")]
    public bool DoHeight { get; set; }

    /// <summary>
    /// Whether to stretch the width of the item.
    /// </summary>
    [GameMakerProperty("stretchWidth")]
    public bool DoWidth { get; set; }

    /// <summary>
    /// Whether to tile horizontally.
    /// </summary>
    [GameMakerProperty("tileH")]
    public bool TileHorizontally { get; set; }

    /// <summary>
    /// Whether to tile vertically.
    /// </summary>
    [GameMakerProperty("tileV")]
    public bool TileVertically { get; set; }
}