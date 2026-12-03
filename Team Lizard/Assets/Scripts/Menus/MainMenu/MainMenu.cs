using Menus;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Video;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The Main Menu UI.")]
    private VisualTreeAsset m_menuUI;

    [SerializeField]
    [Tooltip("The background video clip.")]
    private VideoClip m_menuBackground;

    private PanelRenderer m_panelRenderer;
    private VideoPlayer m_videoPlayer;
    private RenderTexture m_videoTexture;
    private VisualElement m_background;

    private VisualElement m_root;

    private void Start()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();
        m_panelRenderer.RegisterUIReloadCallback(OnUIReload);

        if (m_menuBackground == null)
        {
            Debug.LogError("MainMenu is missing its menu background video clip.", this);
            return;
        }

        // creating the video player for the background
        m_videoPlayer = gameObject.GetComponent<VideoPlayer>();
        m_videoPlayer.prepareCompleted += OnVideoPrepared;
        m_videoPlayer.Prepare();
    }

    /// <summary>
    /// loads all the UI, including setting up the background video player
    /// </summary>
    /// <param name="renderer"> the panel renderer associated with this callback </param>
    /// <param name="root"> the root element of the above renderer </param>
    private void OnUIReload(PanelRenderer renderer, VisualElement root)
    {
        m_root = root;
        m_background = root.Q<VisualElement>("MenuBackground");

        if (m_background == null)
        {
            Debug.LogError("MainMenu.uxml is missing the MenuBackground element.", this);
            return;
        }

        ApplyVideoTexture();

        // da buttons
        Button startBtn =  root.Q<Button>("StartButton");
        Button settingsBtn = root.Q<Button>("SettingsButton");
        Button exitBtn = root.Q<Button>("ExitButton");

        startBtn.clicked += OnStartButtonPressed;
        settingsBtn.clicked += OnSettingsButtonPressed;
        exitBtn.clicked += OnExitButtonPressed;


    }

    /// <summary>
    /// Starts playing the background video once it's prepared
    /// </summary>
    /// <param name="player"> the player playing the background </param>
    private void OnVideoPrepared(VideoPlayer player)
    {
        int width = (int)player.width;
        int height = (int)player.height;

        m_videoTexture = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32);
        m_videoTexture.Create();

        player.targetTexture = m_videoTexture;
        ApplyVideoTexture();
        player.Play();
    }

    /// <summary>
    /// attaches the background video to the video player
    /// </summary>
    private void ApplyVideoTexture()
    {
        if (m_background == null || m_videoTexture == null)
        {
            return;
        }

        m_background.style.backgroundImage =
            new StyleBackground(Background.FromRenderTexture(m_videoTexture));
    }

    /// <summary>
    /// Unregistering callbacks to avoid memory sillies
    /// </summary>
    private void OnDestroy()
    {
        if (m_panelRenderer != null)
        {
            m_panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        if (m_videoPlayer != null)
        {
            m_videoPlayer.prepareCompleted -= OnVideoPrepared;
            m_videoPlayer.Stop();
        }

        if (m_videoTexture != null)
        {
            m_videoTexture.Release();
            Destroy(m_videoTexture);
        }
    }

    private void OnStartButtonPressed()
    {

    }

    private void OnSettingsButtonPressed()
    {
        m_root.Clear();
        GetComponent<SettingsMenu>().LoadMenuUI(m_panelRenderer, m_root, LoadMainMenu);
    }

    private void LoadMainMenu(PanelRenderer panelRenderer, VisualElement root)
    {
        root.Clear();
        m_menuUI.CloneTree(root);
        OnUIReload(panelRenderer, root);
    }

    private void OnExitButtonPressed()
    {

        // I love preprocessor ifs
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit(0);
        #endif
    }
}
