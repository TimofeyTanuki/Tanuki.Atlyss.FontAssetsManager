using Newtonsoft.Json;
using System;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Configuration;

[Serializable]
internal struct Replacement
{
    [JsonProperty("Asset")]
    public Asset Asset;

    [JsonProperty("Rule")]
    public Rule Rule;
}
