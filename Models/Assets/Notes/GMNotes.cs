namespace YYModels.Models;

[YYVersion(2)]
[GMResource("notes")]
public class GMNotes : ResourceBase
{
    /// <summary>
    /// Whether the note is opened when the project is opened for the first time.
    /// </summary>
    /// <remarks>if note name is "readme" then this is forced true.</remarks>
    [GameMakerProperty("openedOnFirstLoad")]
    public bool IsOpenedOnFirstLoad { get; set; }
}
