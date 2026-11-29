using System.Diagnostics.CodeAnalysis;
using BaseLib.Config;

namespace LemonemoneEntomancer.LemonemoneEntomancerCode;

[SuppressMessage("ReSharper", "AutoPropertyCanBeMadeGetOnly.Global")]
internal class Config : SimpleModConfig
{
    public static bool UsePhobiaAudio { get; set; } = false;
}