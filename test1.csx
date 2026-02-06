using System.IO;
using UndertaleModLib.Models;
int embeddedAudioIndex = 449;
foreach(var snd in Data.Sounds)
{
    if (!snd.Name.Content.StartsWith("mus")) continue;
    snd.AudioFile = Data.EmbeddedAudio[embeddedAudioIndex];
    snd.AudioID = embeddedAudioIndex;
    embeddedAudioIndex++;
}