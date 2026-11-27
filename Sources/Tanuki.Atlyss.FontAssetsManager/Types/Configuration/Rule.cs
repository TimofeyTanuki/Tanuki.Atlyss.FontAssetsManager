using Newtonsoft.Json;
using System;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Configuration;

[Serializable]
internal struct Rule
{
    [JsonProperty("Object")]
    public string Object;

    [JsonProperty("Font")]
    public string Font;
}
