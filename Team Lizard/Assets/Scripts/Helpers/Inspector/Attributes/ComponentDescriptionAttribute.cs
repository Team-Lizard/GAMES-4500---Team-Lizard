using UnityEngine;

public class ComponentDescriptionAttribute : PropertyAttribute
{
    public string Placeholder {
        get;
        private set;
    }

    public ComponentDescriptionAttribute(string placeholder = " Short description of this instance's purpose...") {
        Placeholder = placeholder;
    }
}
