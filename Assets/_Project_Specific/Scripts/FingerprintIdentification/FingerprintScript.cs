using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Sirenix.OdinInspector;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using RGVA;

namespace FingerprintIdentification
{
    public class FingerprintScript : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Public Properties")]
        public string ID;
        public eFingerprintTypes Type;
        public Sprite Sprite;
        public FingerprintFrame FrameContainer;
        
        public ePlotNames[] AnswerKey;

        [Header("Settings")]
        [SerializeField] private float PanSensitivity = 0.3f;

        [Header("Prefabs and Assets")]
        public GameObject PlotPrefab;

        [Header("References")]
        [SerializeField, ReadOnly] public FingerprintRegion[] m_Regions;
        [SerializeField, ReadOnly] private Button m_Button;

        private RectTransform m_RectTransform;
        private bool m_IsMouseHover;
        private Vector3 m_TouchStart;
        [Button]
        public void SetRef()
        {
            m_Regions = GetComponentsInChildren<FingerprintRegion>();
            m_Button = GetComponent<Button>();
            Sprite = GetComponent<Image>().sprite;
        }

        [Button]
        public void CreateAnswerKey()
        {
            FingerprintRegion[] fregions = GetComponentsInChildren<FingerprintRegion>();

            AnswerKey = new ePlotNames[ fregions.Length ];

            for (int i = 0; i < fregions.Length; i++)
            {
                // AnswerKey.Add( new KeyValuePair<int, ePlotNames>( fregions[ i ].ID, fregions[ i ].PlotName ) );
                AnswerKey[ fregions[ i ].ID - 1 ] = fregions[ i ].PlotName;
            }
        }


        private void Start()
        {
            m_RectTransform = transform as RectTransform;
            //m_RectTransform.localScale = Vector3.one * MinZoom;
            SetActiveOfRegions( false );
        }

        public void SetActiveOfRegions( bool i_IsActive )
        {
            for (int i = 0; i < m_Regions.Length; i++)
            {
                m_Regions[ i ].gameObject.SetActive( i_IsActive );
            }
        }

        public void SetHighlightOfRegions( bool i_IsOn )
        {
            for (int i = 0; i < m_Regions.Length; i++)
            {
                m_Regions[ i ].SetHighlightVisibility( i_IsOn );
            }
        }

        //#if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        private void Update()
        {
            if (Type == eFingerprintTypes.Latent)
            {
                #region Keyboard panning and zooming for latent fingerprint
                if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D))
                {
                    float yFactor = 0f;
                    float xFactor = 0f;

                    if (Input.GetKey(KeyCode.W))
                    {
                        yFactor = PanSensitivity;
                    }
                    else if (Input.GetKey(KeyCode.S))
                    {
                        yFactor = -PanSensitivity;
                    }

                    if (Input.GetKey(KeyCode.A))
                    {
                        xFactor = -PanSensitivity;
                    }
                    else if (Input.GetKey(KeyCode.D))
                    {
                        xFactor = PanSensitivity;
                    }

                    // transform.Translate( Vector3.up * 0.1f );
                    transform.position = Tools.ClampPosition(transform.position + (Vector3.up * yFactor) + (Vector3.right * xFactor),
                                                                FrameContainer.TopLeftLimit.position.x, FrameContainer.BottomRightLimit.position.x,
                                                                FrameContainer.BottomRightLimit.position.y, FrameContainer.TopLeftLimit.position.y);

                }
                else if (Input.GetKeyDown(KeyCode.Equals))
                {
                    StartCoroutine(Zoom(true, Input.mousePosition));
                }
                else if (Input.GetKeyDown(KeyCode.Minus))
                {
                    StartCoroutine(Zoom(false, Input.mousePosition));
                }
                #endregion
            }
            else if (Type == eFingerprintTypes.Known)
            {
                #region Keyboard panning and zooming for known fingerprint
                if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
                {
                    float yFactor = 0f;
                    float xFactor = 0f;

                    if (Input.GetKey(KeyCode.UpArrow))
                    {
                        yFactor = PanSensitivity;
                    }
                    else if (Input.GetKey(KeyCode.DownArrow))
                    {
                        yFactor = -PanSensitivity;
                    }

                    if (Input.GetKey(KeyCode.LeftArrow))
                    {
                        xFactor = -PanSensitivity;
                    }
                    else if (Input.GetKey(KeyCode.RightArrow))
                    {
                        xFactor = PanSensitivity;
                    }

                    // transform.Translate( Vector3.up * 0.1f );
                    transform.position = Tools.ClampPosition(transform.position + (Vector3.up * yFactor) + (Vector3.right * xFactor),
                                                                FrameContainer.TopLeftLimit.position.x, FrameContainer.BottomRightLimit.position.x,
                                                                FrameContainer.BottomRightLimit.position.y, FrameContainer.TopLeftLimit.position.y);

                }
                else if (Input.GetKeyDown(KeyCode.KeypadPlus))
                {
                    StartCoroutine(Zoom(true, Input.mousePosition));
                }
                else if (Input.GetKeyDown(KeyCode.KeypadMinus))
                {
                    StartCoroutine(Zoom(false, Input.mousePosition));
                }
                #endregion
            }

        }
        //#endif

        // #if UNITY_EDITOR || UNITY_STANDALONE || UNITY_WEBGL
        public void OnPointerEnter(PointerEventData i_eventData)
        {
            m_IsMouseHover = true;
          //  FingerprintController.Instance.SetFingerprint(transform);
        }

        public void OnPointerExit(PointerEventData i_eventData)
        {
            m_IsMouseHover = false;
          //  FingerprintController.Instance.ClearFingerprint(transform);
        }
        // #endif

        private void OnEnable()
        {
            m_Button.onClick.AddListener(OnClick);
        }


        private void OnDisable()
        {
            m_Button.onClick.RemoveListener(OnClick);
        }

        private void OnClick()
        {
            switch (PlayerInputManager.Instance.InputMode)
            {
                case eInputModes.AddPlot:
                    Instantiate(PlotPrefab, Input.mousePosition, Quaternion.identity, transform);
                    break;
                case eInputModes.ZoomIn:
                    StartCoroutine(Zoom(true, Input.mousePosition));
                    break;
                case eInputModes.ZoomOut:
                    StartCoroutine(Zoom(false, Input.mousePosition));
                    break;
            }
        }

        private IEnumerator Zoom(bool i_flag, Vector3 i_clickPosition)
        {
            float zoomAmount = 0.5f;

            // Zoom out if true. Otherwise, zoom out.
            if (i_flag)
            {
            
                if (m_RectTransform.localScale.x < FingerprintController.Instance.MaxZoom)
                {
                    GameManager.Instance.SetPanning(true);
                    yield return new WaitForSeconds(0.1f);
                    FingerprintController.Instance.Zoom(zoomAmount);
                    yield return new WaitForSeconds(0.1f);
                    GameManager.Instance.SetPanning(PlayerInputManager.Instance.InputMode == eInputModes.Pan);
                }
            }
            else
            {
                if (m_RectTransform.localScale.x > FingerprintController.Instance.MinZoom)
                {
                    GameManager.Instance.SetPanning(true);
                    yield return new WaitForSeconds(0.1f);
                    FingerprintController.Instance.Zoom(-zoomAmount);
                    yield return new WaitForSeconds(0.1f);
                    GameManager.Instance.SetPanning(PlayerInputManager.Instance.InputMode == eInputModes.Pan);
                }
            }
        }

    }
}