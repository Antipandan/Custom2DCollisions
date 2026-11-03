using System;
using UnityEngine;

namespace CustomUtility.CopyComponent
{
    public interface ICustomCopy<in TComponent> where TComponent : Component
    {
        public void CopyComponent(TComponent source, TComponent target);
    }
}