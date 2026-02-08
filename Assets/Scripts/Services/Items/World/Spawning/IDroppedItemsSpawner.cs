using System.Collections.Generic;

namespace Services.Items.World.Spawning
{
    public interface IDroppedItemsSpawner
    {
        public List<WorldItem> Spawn(ItemSignature itemSignature, int amount = 1);
    }
}