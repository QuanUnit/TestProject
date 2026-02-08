using UnityEngine;

namespace Services.Items.World.Spawning
{
    public interface IWorldItemFactory
    {
        public WorldItem Create(ItemSignature itemSignature, Vector3 position);
    }
}