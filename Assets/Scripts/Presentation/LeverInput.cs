using UnityEngine;
using UnityEngine.EventSystems;

namespace SlotGame
{
    /// <summary>Previews a physical pull and funnels a completed drag through the same spin gate as tap and Space.</summary>
    public sealed class LeverInput : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public SlotController game;
        private Vector2 origin;
        private float distance;
        private bool dragging;

        public void OnBeginDrag(PointerEventData data)
        {
            if (!game.CanPull)
                return;
            origin = data.pressPosition;
            distance = 0;
            dragging = true;
            data.eligibleForClick = false;
        }

        public void OnDrag(PointerEventData data)
        {
            if (!dragging || !game.CanPull)
                return;
            // Normalize by the canvas scale so the gesture takes the same visual distance on phone and desktop.
            float scale = GetComponentInParent<Canvas>().scaleFactor;
            distance = Mathf.Max(0, (origin.y - data.position.y) / Mathf.Max(.01f, scale));
            if (!game.Session.Data.reducedMotion)
                game.view.lever.localRotation = Quaternion.Euler(0, 0, -Mathf.Clamp01(distance / 100) * 95);
        }

        public void OnEndDrag(PointerEventData data)
        {
            if (!dragging)
                return;
            dragging = false;
            if (game.State != GameState.Ready)
                return;
            if (distance >= 55 && game.CanPull)
                game.Spin();
            else
                game.view.lever.localRotation = Quaternion.identity;
        }

        private void OnDisable()
        {
            if (dragging && game != null && game.view != null)
                game.view.lever.localRotation = Quaternion.identity;
            dragging = false;
        }
    }
}
