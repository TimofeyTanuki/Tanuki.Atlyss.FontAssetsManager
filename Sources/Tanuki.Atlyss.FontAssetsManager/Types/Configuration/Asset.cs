using Newtonsoft.Json;
using System;

namespace Tanuki.Atlyss.FontAssetsManager.Types.Configuration;

[Serializable]
internal struct Asset
{
    [JsonProperty("Bundle")]
    public string Bundle;

    [JsonProperty("Object")]
    public string Object;
}
