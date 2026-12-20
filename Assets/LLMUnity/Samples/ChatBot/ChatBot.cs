using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using LLMUnity;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace LLMUnitySamples
{
    public class ChatBot : MonoBehaviour
    {
        public AudioSource streamAudioSource;
        public Transform chatContainer;
        public Color playerColor = new Color32(75, 70, 80, 255);
        public Color aiColor = new Color32(70, 80, 80, 255);
        public Color fontColor = Color.white;
        public Font font;
        public int fontSize = 16;
        public int bubbleWidth = 600;
        public LLMAgent llmAgent;
        public float textPadding = 10f;
        public float bubbleSpacing = 10f;
        public Sprite sprite;
        public Button stopButton;

        public Transform inputContainer;
        public float bottomPadding = 10f;
        public Sprite roundedSprite16;
        public Sprite roundedSprite32;
        public Sprite roundedSprite64;
        public AnthropicChatHandler llmCharacter;
        public SoVITSTTSHandler ttsHandler;
        public string inputPlaceholder = "Message me";
        public Camera targetCamera;
        public Material playerMaterial;
        public Material aiMaterial;
        public Material playerTextMaterial;
        public Material aiTextMaterial;
        public ScrollRect scrollRect;
        public bool autoScrollOnNewMessage = true;
        public bool respectUserScroll = true;
        [Min(0)] public int maxMessages = 100;
        public bool trimOnlyWhenAtBottom = true;
        public bool enableOffscreenTrim = false;
        public Color playerFontColor = Color.white;
        public Color aiFontColor = Color.white;
        public int cornerRadius = 16;

        private bool layoutDirty;
        private Animator avatarAnimator;
        private static readonly int Talking = Animator.StringToHash("isTalking");
        private readonly List<Bubble> replies = new();
        private InputBubble inputBubble;
        private List<Bubble> chatBubbles = new List<Bubble>();
        private bool blockInput = true;
        private BubbleUI playerUI, aiUI;
        private bool warmUpDone = false;
        private int lastBubbleOutsideFOV = -1;

        void Start()
        {
            if (!chatContainer || (!llmCharacter && !llmAgent))
            {
                Debug.LogWarning("聊天容器或聊天服务尚未绑定，已停用聊天输入。", this);
                enabled = false;
                return;
            }
            ConfigureBubbles();
            CreateInput();
            ShowLoadedMessages();
            if (llmCharacter) llmCharacter.Warmup(WarmUpCallback);
            else _ = llmAgent.Warmup(WarmUpCallback);
        }

        void ConfigureBubbles()
        {
            var rounded = cornerRadius <= 16 ? roundedSprite16 : cornerRadius <= 32 ? roundedSprite32 : roundedSprite64;
            if (rounded) sprite = rounded;
            if (font == null) font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            playerUI = new BubbleUI
            {
                sprite = sprite,
                font = font,
                fontSize = fontSize,
                fontColor = llmCharacter ? playerFontColor : fontColor,
                bubbleColor = playerColor,
                bottomPosition = 0,
                leftPosition = 0,
                textPadding = textPadding,
                bubbleOffset = bubbleSpacing,
                bubbleWidth = bubbleWidth,
                bubbleHeight = -1
            };
            aiUI = playerUI;
            aiUI.bubbleColor = aiColor;
            aiUI.leftPosition = 1;
            if (llmCharacter) aiUI.fontColor = aiFontColor;
        }

        void CreateInput()
        {
            inputBubble = new InputBubble(inputContainer ? inputContainer : chatContainer, playerUI, "InputBubble", "Loading...", 4);
            inputBubble.AddSubmitListener(OnInputFieldSubmit);
            inputBubble.AddValueChangedListener(OnValueChanged);
            inputBubble.setInteractable(false);
            if (stopButton) stopButton.gameObject.SetActive(true);
        }

        Bubble AddBubble(string message, bool isPlayerMessage)
        {
            Bubble bubble = new Bubble(chatContainer, isPlayerMessage ? playerUI : aiUI, isPlayerMessage ? "PlayerBubble" : "AIBubble", message);
            chatBubbles.Add(bubble);
            var background = isPlayerMessage ? playerMaterial : aiMaterial;
            if (background) bubble.GetOuterRectTransform().GetComponent<Image>().material = background;
            var text = isPlayerMessage ? playerTextMaterial : aiTextMaterial;
            if (text) bubble.GetRectTransform().GetComponent<Text>().material = text;

            bubble.OnResize(() => layoutDirty = true);
            layoutDirty = true;
            return bubble;
        }

        void ShowLoadedMessages()
        {
            if (llmCharacter)
            {
                foreach (var entry in llmCharacter.chat)
                {
                    var bubble = AddBubble(entry.content, entry.role == "user");
                    if (entry.role == "assistant" && ttsHandler) replies.Add(bubble);
                }
                return;
            }
            for (int i = 1; i < llmAgent.chat.Count; i++) AddBubble(llmAgent.chat[i].content, i % 2 == 1);
        }

        void OnInputFieldSubmit(string newText)
        {
            inputBubble.ActivateInputField();
#if ENABLE_INPUT_SYSTEM
            // new input system for latest Unity version
            bool shiftHeld = Keyboard.current != null && (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
#else
            // old input system
            bool shiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
#endif
            if (blockInput || newText.Trim() == "" || shiftHeld)
            {
                StartCoroutine(BlockInteraction());
                return;
            }
            blockInput = true;
            // replace vertical_tab
            string message = inputBubble.GetText().Replace("\v", "\n");

            AddBubble(message, true);
            Bubble aiBubble = AddBubble("...", false);
            if (llmCharacter) SendMessageToCharacter(message, aiBubble);
            else _ = llmAgent.Chat(message, aiBubble.SetText, AllowInput);
            inputBubble.SetText("");
        }

        void SendMessageToCharacter(string message, Bubble reply)
        {
            var loader = FindAnyObjectByType<VRMLoader>();
            var model = loader ? loader.GetCurrentModel() : null;
            if (!model && loader) model = loader.mainModel;
            avatarAnimator = model ? model.GetComponentInChildren<Animator>() : null;
            if (avatarAnimator && avatarAnimator.HasParameter("isTalking", AnimatorControllerParameterType.Bool))
                avatarAnimator.SetBool(Talking, true);
            else avatarAnimator = null;

            llmCharacter.Chat(message, text =>
            {
                if (!this || !chatBubbles.Contains(reply)) return;
                reply.SetText(text);
                if (!ttsHandler) return;
                replies.Add(reply);
                if (isActiveAndEnabled) ttsHandler.Speak(text);
            }, () =>
            {
                if (this) AllowInput();
            }, onError: error =>
            {
                if (this && chatBubbles.Contains(reply)) reply.SetText(error);
            });
        }

        void OnEnable()
        {
            if (warmUpDone && !blockInput) AllowInput();
        }

        void OnDisable()
        {
            if (avatarAnimator) avatarAnimator.SetBool(Talking, false);
            if (streamAudioSource) streamAudioSource.Stop();
            if (ttsHandler) ttsHandler.Stop();
        }

        public void ClearBubbles()
        {
            if (ttsHandler) ttsHandler.Stop();
            foreach (var bubble in chatBubbles) bubble.Destroy();
            chatBubbles.Clear();
            replies.Clear();
            layoutDirty = true;
            if (warmUpDone) AllowInput();
        }

        public void WarmUpCallback()
        {
            warmUpDone = true;
            inputBubble.SetPlaceHolderText(inputPlaceholder);
            AllowInput();
        }

        public void AllowInput()
        {
            if (avatarAnimator) avatarAnimator.SetBool(Talking, false);
            blockInput = false;
            if (!isActiveAndEnabled || inputBubble == null) return;
            inputBubble.setInteractable(true);
            inputBubble.ReActivateInputField();
        }

        public void CancelRequests()
        {
            if (llmCharacter) llmCharacter.CancelRequests();
            else if (llmAgent) llmAgent.CancelRequests();
            AllowInput();
        }

        IEnumerator<string> BlockInteraction()
        {
            // prevent from change until next frame
            inputBubble.setInteractable(false);
            yield return null;
            inputBubble.setInteractable(true);
            // change the caret position to the end of the text
            inputBubble.MoveTextEnd();
        }

        void OnValueChanged(string newText)
        {
            // Remove newline added by Enter
#if ENABLE_INPUT_SYSTEM
            // new input system for latest Unity version
            bool enterPressed = Keyboard.current != null && Keyboard.current.enterKey.wasPressedThisFrame;
#else
            // old input system
            bool enterPressed = Input.GetKey(KeyCode.Return);
#endif
            if (enterPressed)
            {
                if (inputBubble.GetText().Trim() == "")
                    inputBubble.SetText("");
            }
        }

        public void UpdateBubblePositions()
        {
            lastBubbleOutsideFOV = -1;
            float y = inputContainer ? bottomPadding + textPadding : inputBubble.GetSize().y + inputBubble.GetRectTransform().offsetMin.y + bubbleSpacing;
            float containerHeight = chatContainer.GetComponent<RectTransform>().rect.height;
            for (int i = chatBubbles.Count - 1; i >= 0; i--)
            {
                Bubble bubble = chatBubbles[i];
                RectTransform childRect = bubble.GetRectTransform();
                childRect.anchoredPosition = new Vector2(childRect.anchoredPosition.x, y);

                // last bubble outside the container
                if (enableOffscreenTrim && y > containerHeight && lastBubbleOutsideFOV == -1)
                {
                    lastBubbleOutsideFOV = i;
                }
                y += bubble.GetSize().y + bubbleSpacing;
            }
            if (scrollRect && scrollRect.content == chatContainer)
                scrollRect.content.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, y + bottomPadding);
        }

        void Update()
        {
            if (warmUpDone && !blockInput && !inputBubble.inputFocused())
            {
                inputBubble.ActivateInputField();
                StartCoroutine(BlockInteraction());
            }
            if (!ttsHandler || !Input.GetMouseButtonDown(0)) return;
            foreach (var reply in replies)
            {
                var rect = reply.GetOuterRectTransform();
                if (!RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition, targetCamera)) continue;
                if (ttsHandler.IsPlaying) ttsHandler.Stop();
                else ttsHandler.Speak(reply.GetText());
                break;
            }
        }

        void LateUpdate()
        {
            if (!layoutDirty) return;
            layoutDirty = false;
            bool atBottom = !scrollRect || scrollRect.verticalNormalizedPosition <= 0.01f;
            UpdateBubblePositions();
            int remove = lastBubbleOutsideFOV + 1;
            if (maxMessages > 0 && (atBottom || !trimOnlyWhenAtBottom))
                remove = Mathf.Max(remove, chatBubbles.Count - maxMessages);
            if (remove > 0)
            {
                for (int i = 0; i < remove; i++)
                {
                    replies.Remove(chatBubbles[i]);
                    chatBubbles[i].Destroy();
                }
                chatBubbles.RemoveRange(0, remove);
                UpdateBubblePositions();
            }
            if (scrollRect && autoScrollOnNewMessage && (!respectUserScroll || atBottom))
                scrollRect.verticalNormalizedPosition = 0f;
        }

        public void ExitGame()
        {
            Debug.Log("Exit button clicked");
            Application.Quit();
        }

        bool onValidateWarning = true;
        void OnValidate()
        {
            if (onValidateWarning && llmAgent && !llmAgent.remote && llmAgent.llm != null && llmAgent.llm.model == "")
            {
                Debug.LogWarning($"Please select a model in the {llmAgent.llm.gameObject.name} GameObject!");
                onValidateWarning = false;
            }
        }
    }
}
