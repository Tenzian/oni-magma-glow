using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace OniMagmaGlow
{
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class MagmaGlowSettings
    {
        // Game reference points: a floor lamp is 1000 lux, a ceiling light 1800. The game calls
        // anything under 500 lux "very low light". Emitters add up, so a magma cell surrounded by
        // magma is about nine times this, and open cells beside magma get a share of it. Format is
        // "F0" because PLib's slider labels default to "G3", which shows the 5000 limit as 5E+03.
        [Option("Light per magma cell (lux)", "How much light each magma cell gives off. Neighbouring magma cells add up, so magma surrounded by magma is up to nine times brighter. A floor lamp gives 1000 lux. Applies the next time a colony is loaded.", Format = "F0")]
        [Limit(1, 5000)]
        [JsonProperty]
        public int Lux { get; set; }

        public MagmaGlowSettings()
        {
            Lux = 300;
        }
    }
}
