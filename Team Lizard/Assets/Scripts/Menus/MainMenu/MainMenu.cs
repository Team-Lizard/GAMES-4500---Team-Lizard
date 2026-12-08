using Menus;
using UnityEngine;
using UnityEngine.SceneManagement;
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

    [SerializeField]
    [Tooltip("The reusable settings menu opened from the main menu.")]
    private SettingsMenu m_settingsMenu;

    [SerializeField]
    [Tooltip("The name of the level that should be loaded when start is pressed; make sure the scene is inside the build profile (go to File -> Build Profiles)")]
    private string m_startLevel;

    private PanelRenderer m_panelRenderer;
    private VideoPlayer m_videoPlayer;
    private RenderTexture m_videoTexture;
    private VisualElement m_background;

    private VisualElement m_root;

    private void Start()
    {
        m_panelRenderer = GetComponent<PanelRenderer>();

        if (m_settingsMenu == null)
        {
            m_settingsMenu = GetComponent<SettingsMenu>();
        }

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

    /// <summary>
    /// starts the game by loading the level in m_startlevel
    /// </summary>
    private void OnStartButtonPressed()
    {
        SceneManager.LoadScene(m_startLevel);
    }

    private void OnSettingsButtonPressed()
    {
        if (m_settingsMenu == null)
        {
            Debug.LogError("Main menu cannot open settings because no SettingsMenu is assigned.", this);
            return;
        }

        if (m_background == null)
        {
            Debug.LogError("Main menu cannot open settings because MenuBackground is missing.", this);
            return;
        }

        // Keep MenuBackground itself alive so its video texture remains visible.
        // SettingsMenu clears only this element's children before adding its UI.
        m_settingsMenu.Open(m_background, LoadMainMenu);
    }

    private void LoadMainMenu()
    {
        m_root.Clear();
        m_menuUI.CloneTree(m_root);
        OnUIReload(m_panelRenderer, m_root);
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
