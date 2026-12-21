using System.Collections.Generic;
using UnityEngine;

public partial class LumenGame
{
    const string SavePrefix = "Lumen.Session.";
    SessionSaveData currentSave;
    bool saveLoaded;
    int completedMask;

    bool HasSave
    {
        get
        {
            if (!saveLoaded) LoadSession();
            return currentSave != null;
        }
    }

    void LoadSession()
    {
        saveLoaded = true;
        currentSave = SessionSaveFile.Read(out string error);
        if (error != null) Debug.LogWarning(error);
        if (currentSave != null || PlayerPrefs.GetInt(SavePrefix + "Exists", 0) != 1) return;

        // Upgrade older DreamJumb sessions saved by PlayerPrefs.
        int map = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Map", 1), 1, MapCatalog.All.Length);
        int heroNumber = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "Hero", 0), 0, HeroCatalog.All.Length - 1);
        var migrated = NewSession(map, heroNumber);
        if (PlayerPrefs.GetInt(SavePrefix + "LayoutVersion", 0) == 2)
        {
            migrated.health = Mathf.Clamp(PlayerPrefs.GetInt(SavePrefix + "HP", migrated.health), 1, migrated.health);
            migrated.score = Mathf.Max(0, PlayerPrefs.GetInt(SavePrefix + "Score", 0));
            migrated.checkpoint = PlayerPrefs.GetInt(SavePrefix + "Checkpoint", 0) == 1;
            if (migrated.checkpoint)
                migrated.respawnPosition = new Vector2(MapCatalog.All[map - 1].Checkpoint + .25f, 1.7f);
            ParseOldIndices(PlayerPrefs.GetString(SavePrefix + "Gems", ""), migrated.collected);
            ParseOldIndices(PlayerPrefs.GetString(SavePrefix + "Enemies", ""), migrated.defeated);
        }
        currentSave = migrated;
        CommitSession(migrated);
    }

    static void ParseOldIndices(string value, List<int> indices)
    {
        foreach (string entry in value.Split(','))
            if (int.TryParse(entry, out int index) && index >= 0) indices.Add(index);
    }

    static SessionSaveData NewSession(int map, int heroNumber)
    {
        return new SessionSaveData
        {
            map = map,
            hero = heroNumber,
            health = HeroCatalog.All[heroNumber].Health,
            respawnPosition = new Vector2(1.5f, 1.7f)
        };
    }

    bool CommitSession(SessionSaveData data)
    {
        string error;
        bool success = data == null ? SessionSaveFile.Delete(out error) : SessionSaveFile.Write(data, out error);
        if (!success)
        {
            Debug.LogWarning(error);
            return false;
        }

        saveLoaded = true;
        currentSave = data;
        PlayerPrefs.DeleteKey(SavePrefix + "Exists");
        PlayerPrefs.Save();
        return true;
    }

    bool SaveProgress()
    {
        if (!started || lost || won) return true;

        var data = NewSession(stage, heroIndex);
        data.health = Mathf.Max(1, hp);
        data.score = score;
        data.checkpoint = checkpointSet;
        data.respawnPosition = spawn;
        data.elapsedSeconds = clock;
        for (int i = 0; i < items.Count; i++)
            if (!items[i].go.activeSelf) data.collected.Add(i);
        for (int i = 0; i < enemies.Count; i++)
            if (!enemies[i].body.gameObject.activeSelf) data.defeated.Add(i);
        return CommitSession(data);
    }

    void SaveManually() => NotifySave(SaveProgress(), "Đã lưu game tại điểm hồi sinh.");

    void NotifySave(bool success, string message)
    {
        navigationMessage = success ? message : "Chưa lưu được game. Hãy thử lại.";
        navigationMessageUntil = Time.unscaledTime + 4f;
    }

    void ContinueGame()
    {
        if (HasSave) BeginSceneTransition(ContinueGameNow);
    }

    void ContinueGameNow()
    {
        if (!HasSave) return;
        var data = currentSave;
        heroIndex = data.hero;
        if (!CanPlay(data.map))
        {
            int next = FirstUnfinished();
            StartMapNow(next > 0 ? next : 1);
            return;
        }

        QueueStage(data.map, () => RestoreStage(data));
    }

    void RestoreStage(SessionSaveData data)
    {
        started = true;
        paused = false;
        Build(data.map, true);
        hp = Mathf.Clamp(data.health, 1, SelectedHero.Health);
        score = data.score;
        clock = data.elapsedSeconds;
        checkpointSet = data.checkpoint;
        if (checkpointSet)
        {
            spawn = data.respawnPosition;
            body.position = spawn;
            hero.transform.position = spawn;
            checkpoint.sprite = LumenSpriteLibrary.Get("World/Checkpoint_Active", () => LumenArt.Sign(true));
            SnapCamera();
        }
        foreach (int i in data.collected)
            if (i >= 0 && i < items.Count) items[i].go.SetActive(false);
        foreach (int i in data.defeated)
            if (i >= 0 && i < enemies.Count) enemies[i].body.gameObject.SetActive(false);
    }

    void StartMap(int number)
    {
        if (CanPlay(number)) BeginSceneTransition(() => StartMapNow(number));
    }

    void StartMapNow(int number)
    {
        if (!CanPlay(number)) return;
        QueueStage(number, () =>
        {
            started = true;
            paused = false;
            menuPage = MenuPage.Home;
            Build(number, true);
            if (!SaveProgress()) NotifySave(false, "");
        });
    }

    void FinishMap()
    {
        won = true;
        body.simulated = false;
        menuPage = MenuPage.Result;
        RecordStageResult();
        completedMask |= 1 << (stage - 1);
        PlayerPrefs.SetInt("Lumen.Completed", completedMask);
        RecordBest();
        PlayerPrefs.Save();
        PlayEffect("win");

        int next = FirstUnfinished();
        var nextSave = next > 0 ? NewSession(next, heroIndex) : null;
        if (!CommitSession(nextSave)) NotifySave(false, "");
    }

    void ReturnHome()
    {
        if (!SaveProgress())
        {
            NotifySave(false, "");
            return;
        }
        started = false;
        paused = false;
        won = lost = false;
        menuPage = MenuPage.Home;
        if (body) body.simulated = false;
    }

    void OnApplicationPause(bool state)
    {
        if (!state) return;
        SaveProgress();
        StoreSettings();
    }

    void OnApplicationQuit()
    {
        SaveProgress();
        StoreSettings();
    }
}
