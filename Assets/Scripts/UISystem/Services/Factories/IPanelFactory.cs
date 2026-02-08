using System;
using UISystem.Panels;
using UnityEngine;

namespace UISystem.Services.Factories
{
    public interface IPanelFactory
    {
        public T Create<T>(Transform root) where T : Panel;
        public Panel Create(Type type, Transform root);
    }
}