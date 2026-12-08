using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Menus
{
    public class SettingsMenu : MonoBehaviour
    {

        [SerializeField]
        [Tooltip("The menu UI that will be loaded when pulling up the settings menu.")]
        private VisualTreeAsset m_menuUI;

        /// <summary>
        /// Stores script components containing the logic for each submenu
        /// </summary>
        private MonoBehaviour m_inputBindingsMenu;
        private MonoBehaviour m_debugMenu;
        private MonoBehaviour m_optionsMenu;

        private VisualElement m_submenuContainer;

        private Action m_backButtonCallback;

        /// <summary>
        /// Called when the object is first loaded
        /// </summary>
        private void Awake()
        {
            m_inputBindingsMenu = GetComponent<InputBindingsMenu>();
            m_debugMenu = GetComponent<DebugMenu>();
            m_optionsMenu = GetComponent<OptionsMenu>();
        }

        /// <summary>
        /// Sets up button callbacks to load submenus in the settings UI.
        /// </summary>
        /// <param name="root"> this UI's root node </param>
        private void SetupSettingsUI(VisualElement root)
        {
            m_submenuContainer = root.Q<VisualElement>("SubmenuContainer");

            // if the submenu container doesn't exist, then the settings menu UI isn't active
            if (m_submenuContainer == null)
            {
                return;
            }

            root.Q<Button>("BindingMenuButton").clicked +=
                () => ShowSubmenu(m_inputBindingsMenu as ISubMenu);

            root.Q<Button>("OptionsMenuButton").clicked +=
                () => ShowSubmenu(m_optionsMenu as ISubMenu);

            root.Q<Button>("DebugMenuButton").clicked +=
                () => ShowSubmenu(m_debugMenu as ISubMenu);

            ShowSubmenu(m_inputBindingsMenu as ISubMenu);
        }

        /// <summary>
        /// Sets up the submenu UI
        /// </summary>
        /// <param name="submenu"> the submenu script used to set up the submenu </param>
        private void ShowSubmenu(ISubMenu submenu)
        {
            m_submenuContainer.Clear();

            if (submenu == null)
            {
                Debug.LogError("SettingsMenu submenu is not assigned or does not implement ISubMenu.");
                return;
            }

            VisualTreeAsset submenuAsset = submenu.GetVisualTreeAsset();
            if (submenuAsset == null)
            {
                Debug.LogError("SettingsMenu submenu does not have a UXML asset assigned.");
                return;
            }

            TemplateContainer submenuRoot = submenuAsset.Instantiate();
            m_submenuContainer.Add(submenuRoot);

            // any UI elements loaded via C# code should be in the Build function, so this sets up the submenu
            submenu.Build(submenuRoot);
        }

        /// <summary>
        /// Opens the settings menu inside the supplied UI root.
        /// </summary>
        /// <param name="root"> the root element that will contain the settings menu </param>
        /// <param name="backButtonCallback"> what should happen when the settings menu is closed </param>
        public void Open(VisualElement root, Action backButtonCallback)
        {
            if (root == null)
            {
                Debug.LogError("Cannot open the settings menu without a UI root.");
                return;
            }

            if (m_menuUI == null)
            {
                Debug.LogError("Settings menu does not have a UXML asset assigned.");
                return;
            }

            m_backButtonCallback = backButtonCallback;
            root.Clear();
            m_menuUI.CloneTree(root);
            SetupSettingsUI(root);

            Button backButton = root.Q<Button>("BackButton");
            if (backButton == null)
            {
                Debug.LogError("Settings menu UXML does not contain a BackButton.");
                return;
            }

            backButton.clicked += Close;
        }

        /// <summary>
        /// Closes the settings menu by invoking the callback supplied to Open.
        /// </summary>
        public void Close()
        {
            Action backButtonCallback = m_backButtonCallback;
            m_backButtonCallback = null;
            backButtonCallback?.Invoke();
        }
    }
}
