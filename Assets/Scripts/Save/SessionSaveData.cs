using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class SessionSaveData
{
    public const int CurrentVersion = 1;
    public int version = CurrentVersion;
    public int map;
    public int hero;
    public int health;
    public int score;
    public float elapsedSeconds;
    public bool checkpoint;
    public Vector2 respawnPosition;
    public List<int> collected = new List<int>();
    public List<int> defeated = new List<int>();

    public bool IsValid()
    {
        return version == CurrentVersion
            && map >= 1 && map <= MapCatalog.All.Length
            && hero >= 0 && hero < HeroCatalog.All.Length
            && health > 0 && score >= 0 && elapsedSeconds >= 0 && !float.IsInfinity(elapsedSeconds)
            && (!checkpoint || (respawnPosition.x >= 0 && respawnPosition.x <= MapCatalog.All[map - 1].Width
                && respawnPosition.y >= 0 && respawnPosition.y <= 10))
            && collected != null && defeated != null;
    }
}
