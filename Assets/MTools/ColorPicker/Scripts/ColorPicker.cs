using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace MTools.ColorPicker
{
    public class ColorPicker: MonoBehaviour
    {
        [SerializeField] private RingPicker ringPicker;
        [SerializeField] private SquarePicker squarePicker;

        private Color _color;
        public Color Color => _color; 
    }
}
