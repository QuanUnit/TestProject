using System;
using QCore.Tools.Identifiers;
using UnityEngine;

namespace Services.Items
{
    [Serializable]
    public struct ItemSignature
    {
        public QGuid Id;
        public string Name;
        public bool IsStackable;
        public int StackSize;
        public Color Color;
        
        public bool Equals(ItemSignature other)
        {
            return Id.Equals(other.Id) && 
                   Name == other.Name && 
                   IsStackable == other.IsStackable && 
                   StackSize == other.StackSize && 
                   Color.Equals(other.Color);
        }

        public override bool Equals(object obj)
        {
            return obj is ItemSignature other && Equals(other);
        }
        
        public static bool operator ==(ItemSignature a, ItemSignature b)
        {
            return a.Equals(b);
        }

        public static bool operator !=(ItemSignature a, ItemSignature b)
        {
            return !(a == b);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Id, Name, IsStackable, StackSize, Color);
        }
    }
}