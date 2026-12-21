using UnityEngine;

public partial class LumenGame
{
    class Item
    {
        public GameObject go;
    }

    void Gem(Vector2 position)
    {
        var crystal = assignmentSpawner.SpawnCrystal(position, GroupFor("Crystal"));
        items.Add(new Item { go = crystal });
    }
}
