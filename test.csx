using System.IO;
using UndertaleModLib.Models;

// --- CONFIGURATION ---
string musicFolderPath = @"C:\Users\thiamb\Documents\undertale-yellow-v1-2-2\Undertale Yellow v1_2_2\mus"; 
// ---------------------

int count = 0;
ScriptMessage("Starting Internalization Debug...");

foreach (var snd in Data.Sounds)
{
    // Skip small sound effects (usually start with 'snd_') 
    // and only look for music (usually starts with 'mus_')
    if (!snd.Name.Content.StartsWith("mus")) continue;

    string fileName = snd.Name.Content.Replace("mus_","") + ".ogg";
    string fullPath = Path.Combine(musicFolderPath, fileName);

    if (File.Exists(fullPath))
    {
        // 2. Read and create entry
        byte[] audioData = File.ReadAllBytes(fullPath);
        UndertaleEmbeddedAudio embedded = new UndertaleEmbeddedAudio();
        embedded.Data = audioData;
        Data.EmbeddedAudio.Add(embedded);

        // 3. FORCE the Assignment
        // We set the ID to the specific count minus one
        int newID = Data.EmbeddedAudio.Count - 1;
        snd.AudioID = newID;
        snd.AudioFile = embedded;
        // 4. Force it into the Main Group (0)
        snd.AudioGroup = Data.AudioGroups[0];

        // 5. Hard-set Flags (IsEmbedded | Regular)
        // This clears any hidden 'Streamed' or 'Compressed' flags
        snd.Flags = UndertaleSound.AudioEntryFlags.IsEmbedded | UndertaleSound.AudioEntryFlags.Regular;

        count++;
    }
    else 
    {
        // This will tell you exactly what file is missing
        // Check if your folder has "mus_intro.ogg" or just "intro.ogg"
        ScriptMessage("MISSING: " + fileName + " (Expected at: " + fullPath + ")");
    }
}

ScriptMessage("Success! Internalized " + count + " tracks.");