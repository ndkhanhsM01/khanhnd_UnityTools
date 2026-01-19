
using UnityEngine;

namespace MTools.ColorPicker
{
    [CreateAssetMenu(fileName = "GradientGenerator", menuName = "MTools/ColorPicker/GradientGenerator")]
    public class GradientGenerator: ScriptableObject
    {
        [SerializeField] private Gradient gradient;
        [SerializeField] private GradientDirection direction;
        [SerializeField] private int width = 128;
        [SerializeField] private int height = 128;

        public Texture2D Create()
        {
            Texture2D result = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false, linear: false);
            Color32[] colors = new Color32[width * height];
            Color32 c;

            for (int x = 0; x < width; x++)
            {
                c = gradient.Evaluate((float)x / width);
                for (int y = 0; y < height; y++)
                {
                    colors[y * width + x] = c;
                }
            }

            result.SetPixels32(colors);
            result.Apply();

            return result;
        }
    
        
        public enum GradientDirection { Horizontal, Vertical}
    }
}
