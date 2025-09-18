
namespace RGVA.UI
{
    using System.Collections;
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using DG.Tweening;

    public class Timer : MonoBehaviour
    {
        public static Timer instance;
        public delegate void OnTimerStopped();
        public event OnTimerStopped onTimerStopped;

        [SerializeField, Header("Settings")]
        private float timeToAnimate = 10f;

        [Header("References")]
        [SerializeField]
        private TextMeshProUGUI textTimer;
        [SerializeField]
        private Image imageTimer;

        public float time;
        private float countdownTimer;
        private float timeElapsed;
        private bool isAnimating;
        private bool isPaused;
        private Coroutine lastCoroutine;
        private Color defaultColor;

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                defaultColor = imageTimer.color;
            }
            else
                Destroy(gameObject);
        }

        private void OnDestroy()
        {
            Destroy(gameObject);
        }

        private void StartTimer(float time)
        {
            if (lastCoroutine != null) return;
            this.time = time;
            countdownTimer = time;
            lastCoroutine = StartCoroutine(StartTimerCoroutine());
        }

        private void StopTimer()
        {
            textTimer.rectTransform.DOKill();
            textTimer.DOKill();
            StopCoroutine(lastCoroutine);
            lastCoroutine = null;
            isAnimating = false;
            imageTimer.color = defaultColor;
            textTimer.rectTransform.DOScale(Vector3.one, 0f);
        }

        IEnumerator StartTimerCoroutine()
        {
            for (; ; )
            {
                if (!isPaused)
                    if (countdownTimer > 0)
                    {
                        countdownTimer -= Time.deltaTime;
                        timeElapsed += Time.deltaTime;
                        imageTimer.fillAmount = countdownTimer / time;
                        textTimer.text = ConvertTimeToString(countdownTimer);//countdownTimer.ToString("0.0") + "s";
                        if (countdownTimer <= timeToAnimate && !isAnimating)
                        {
                            isAnimating = true;
                            textTimer.rectTransform.DOScale(new Vector3(1.5f, 1.5f, 1.5f), .5f).SetLoops(-1, LoopType.Yoyo);
                            textTimer.DOColor(Color.red, .5f).SetLoops(-1, LoopType.Yoyo);
                            imageTimer.DOColor(Color.red, timeToAnimate / 2);
                        }
                        yield return null;
                    }
                    else
                    {
                        onTimerStopped?.Invoke();
                        break;
                    }
                else
                    yield return null;
            }
        }

        public static string ConvertTimeToString(float timer)
        {
            string newTimeString = "";

            if (timer >= 60)
            {
                int min = (int)timer / 60;
                double sec = (double)timer - (min * 60);
                newTimeString = min.ToString("00") + ":";
                newTimeString += sec.ToString("00.00");
            }
            else
            {
                newTimeString = timer.ToString("00:00.00");
            }

            return newTimeString;
        }

        public static void Begin(float time)
        {
            instance.StartTimer(time);
        }

        public static void Pause()
        {
            instance.isPaused = true;
        }

        public static void Resume()
        {
            instance.isPaused = false;
        }

        public static void Stop()
        {
            instance.StopTimer();
        }

        public static float TimeElapsed { get => instance.timeElapsed; }
    }

}
