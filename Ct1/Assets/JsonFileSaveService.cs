using System.IO;
using UnityEngine;

public class JsonFileSaveService : ISaveService
{
    private string Path => Application.persistentDataPath + "/save.json";

    public void Save(GameData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(Path, json);
    }

    public GameData Load()
    {
        if (!File.Exists(Path))
            return new GameData();

        string json = File.ReadAllText(Path);
        return JsonUtility.FromJson<GameData>(json);
    }
}
