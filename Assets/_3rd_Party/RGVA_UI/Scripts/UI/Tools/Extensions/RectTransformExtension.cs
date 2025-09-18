using UnityEngine;
using System;
using DG.Tweening;

namespace RGVA.UI
{
    public static class RectTransformExtension
    {
        private static void AnimateScale(RectTransform panel, Vector3 endScale, float duration, Position pos, Action onComplete)
        {
            var offsetMax = panel.offsetMax;
            var offsetMin = panel.offsetMin;
            if(duration > 0) LoadingUIHandler.ShowRaycastBlocker();
            switch (pos)
            {
                case Position.Center:
                    panel.SetAnchorToCenter();
                    panel.DOScale(endScale, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.Top:
                    panel.SetAnchorToTop();
                    panel.DOScaleY(endScale.y, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.Bottom:
                    panel.SetAnchorToBottom();
                    panel.DOScaleY(endScale.y, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.Left:
                    panel.SetAnchorToLeft();
                    panel.DOScaleX(endScale.x, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.Right:
                    panel.SetAnchorToRight();
                    panel.DOScaleX(endScale.x, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.TopLeft:
                    panel.SetAnchorToTopLeft();
                    panel.DOScale(endScale, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.TopRight:
                    panel.SetAnchorToTopRight();
                    panel.DOScale(endScale, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.BottomLeft:
                    panel.SetAnchorToBottomLeft();
                    panel.DOScale(endScale, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
                case Position.BottomRight:
                    panel.SetAnchorToBottomRight();
                    panel.DOScale(endScale, duration).OnComplete(() => { onComplete?.Invoke(); LoadingUIHandler.HideRaycastBlocker(); });
                    break;
            }
            panel.offsetMax = offsetMax;
            panel.offsetMin = offsetMin;
        }

        public static void SetTop(this RectTransform rt, float top)
        {
            rt.offsetMax = new Vector2(rt.offsetMax.x, -top);
        }

        public static void SetBottom(this RectTransform rt, float bottom)
        {
            rt.offsetMin = new Vector2(rt.offsetMin.x, bottom);
        }

        public static void SetLeft(this RectTransform rt, float left)
        {
            rt.offsetMin = new Vector2(left, rt.offsetMin.y);
        }

        public static void SetRight(this RectTransform rt, float right)
        {
            rt.offsetMax = new Vector2(-right, rt.offsetMax.y);
        }

        public static void SetAnchorToCenter(this RectTransform rt)
        {
            rt.pivot = new Vector2(0.5f, .5f);
        }

        public static void SetAnchorToTop(this RectTransform rt)
        {
            rt.pivot = new Vector2(0.5f, 1f);
        }

        public static void SetAnchorToBottom(this RectTransform rt)
        {
            rt.pivot = new Vector2(0.5f, 0f);
        }

        public static void SetAnchorToLeft(this RectTransform rt)
        {
            rt.pivot = new Vector2(0f, 0f);
        }

        public static void SetAnchorToRight(this RectTransform rt)
        {
            rt.pivot = new Vector2(1f, 0f);
        }

        public static void SetAnchorToTopLeft(this RectTransform rt)
        {
            rt.pivot = new Vector2(0f, 1f);
        }

        public static void SetAnchorToTopRight(this RectTransform rt)
        {
            rt.pivot = new Vector2(1f, 1f);
        }

        public static void SetAnchorToBottomLeft(this RectTransform rt)
        {
            rt.pivot = new Vector2(0f, 0f);
        }

        public static void SetAnchorToBottomRight(this RectTransform rt)
        {
            rt.pivot = new Vector2(1f, 0f);
        }

        public enum Position
        {
            Center, Top, Bottom, Left, Right, TopLeft, TopRight, BottomLeft, BottomRight
        }

        public static void DoScaleToCenter(this RectTransform rt, Vector3 endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, endScale, duration, Position.Center, onComplete);
        public static void DoScaleToTop(this RectTransform rt, float endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, new Vector3(0, endScale, 0), duration, Position.Top, onComplete);
        public static void DoScaleToBottom(this RectTransform rt, float endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, new Vector3(0, endScale, 0), duration, Position.Bottom, onComplete);
        public static void DoScaleToLeft(this RectTransform rt, float endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, new Vector3(endScale, 0, 0), duration, Position.Left, onComplete);
        public static void DoScaleToRight(this RectTransform rt, float endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, new Vector3(endScale, 0, 0), duration, Position.Right, onComplete);
        public static void DoScaleToTopLeft(this RectTransform rt, Vector3 endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, endScale, duration, Position.TopLeft, onComplete);
        public static void DoScaleToTopRight(this RectTransform rt, Vector3 endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, endScale, duration, Position.TopRight, onComplete);
        public static void DoScaleToBottomLeft(this RectTransform rt, Vector3 endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, endScale, duration, Position.BottomLeft, onComplete);
        public static void DoScaleToBottomRight(this RectTransform rt, Vector3 endScale, float duration = 0f, Action onComplete = null) => AnimateScale(rt, endScale, duration, Position.BottomRight, onComplete);
    }
}


