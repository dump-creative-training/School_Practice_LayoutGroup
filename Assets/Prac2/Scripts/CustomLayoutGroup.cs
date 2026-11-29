using UnityEngine;
using UnityEngine.UI;

namespace Prac2
{
    public class CustomLayoutGroup : LayoutGroup
    {
        [SerializeField] Vector2 cellSize = new Vector2(100f, 100f);
        [SerializeField] Vector2 spacing = Vector2.zero;
        [SerializeField] Vector2 offset = Vector2.zero;

        public override void CalculateLayoutInputVertical()
        {

        }

        public override void SetLayoutHorizontal()
        {
            int columns = GetColumnCount();

            for (int i = 0; i < rectChildren.Count; i++)
            {
                int column = i % columns;
                float x = offset.x + column * (cellSize.x + spacing.x);
                SetChildAlongAxis(rectChildren[i], 0, x, cellSize.x);
            }
        }
        public override void SetLayoutVertical()
        {
            int columns = GetColumnCount();

            for (int i = 0; i < rectChildren.Count; i++)
            {
                int row = i / columns;
                float y = offset.y + row * (cellSize.y + spacing.y);
                SetChildAlongAxis(rectChildren[i], 1, y, cellSize.y);
            }
        }

        private int GetColumnCount()
        {
            float width = rectTransform.rect.width - offset.x + spacing.x;
            return Mathf.Max(1, Mathf.FloorToInt(width / (cellSize.x + spacing.x)));
        }
    }
}