using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.EventSystems;

namespace RGVA.UI
{
    public class PageViewUiHandler : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Header("Settings")]
        [SerializeField]
        private Color colorActive = new Color(.9372f, .9372f, .9372f, 1);
        [SerializeField]
        private Color colorNotActive = new Color(.149f, .149f, .149f, 1);

        [Header("Item References")]
        [SerializeField]
        private RectTransform[] contents;
        [SerializeField]
        private Image[] pageViewIndicators;

        private int widthSize;
        private int currentPage = 0;

        private bool isMoving = false;

        void Start()
        {
            InitializedPageView();
        }

        private void InitializedPageView()
        {
            if (contents == null || contents.Length == 0)
            {
                Debug.LogError("Please Set Contents");
                return;
            }

            if (pageViewIndicators == null || pageViewIndicators.Length == 0)
            {
                Debug.LogError("Please Set pageViewIndicators");
                return;
            }

            widthSize = (int)GetComponentInParent<Canvas>().GetComponent<RectTransform>().sizeDelta.x; // Screen.width;
            SetContentInitialView();
            SetPageIndicator();
        }

        private void SetContentInitialView()
        {
            for (int i = 0; i < contents.Length; i++)
            {
                var localPositon = contents[i].localPosition;
                contents[i].localPosition = new Vector3(localPositon.z + (widthSize * i), localPositon.y, localPositon.z);
            }
        }

        private void SetPageIndicator()
        {
            for (int i = 0; i < pageViewIndicators.Length; i++)
            {
                pageViewIndicators[i].color = i == currentPage ? colorActive : colorNotActive;
            }
        }

        private void Move(int direction)
        {
            if (currentPage + -direction == -1 || currentPage + -direction == contents.Length) return;
            isMoving = true;
            currentPage += -direction;
            for (int i = 0; i < contents.Length; i++)
            {
                var newPosition = direction > 0 ? (i + 1 * widthSize) : -(i + 1 * widthSize);
                contents[i].DOAnchorPosX(contents[i].localPosition.x + newPosition, .5f, true).OnComplete(delegate { isMoving = false; });
            }
            SetPageIndicator();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
        }


        public void OnPointerUp(PointerEventData eventData)
        {
            if (isMoving) return;
            Vector3 dragVectorDirection = (eventData.position - eventData.pressPosition).normalized;
            switch (GetDragDirection(dragVectorDirection))
            {
                case DraggedDirection.Right:
                    Move(1);
                    break;
                case DraggedDirection.Left:
                    Move(-1);
                    break;
            }
        }

        private enum DraggedDirection
        {
            Right,
            Left
        }

        private DraggedDirection GetDragDirection(Vector3 dragVector)
        {
            float positiveX = Mathf.Abs(dragVector.x);
            DraggedDirection draggedDir;
            draggedDir = (dragVector.x > 0) ? DraggedDirection.Right : DraggedDirection.Left;
            Debug.Log(draggedDir);
            return draggedDir;
        }
    }

}