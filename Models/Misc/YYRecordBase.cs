namespace YYModels.Models;

/// <summary>
/// <see cref="ResourceBase"/> with some information such as the name and parent removed.
/// </summary>
[YYVersion(0)]
public class YYRecordBase : IResourceBase
{
    public string ResourceVersion { get; set; }

    [GameMakerIgnore]
    public string ResourceName { get; set; }

    /// <summary>
    /// The legacy type of the record.
    /// </summary>
    [GameMakerProperty("resourceType")]
    public string LegacyResourceType => GetType().Name;

    /// <summary>
    /// The legacy version of the record.
    /// </summary>
    [GameMakerProperty("resourceVersion")]
    public string LegacyVersion { get; set; } = "2.0";
}
