using UnityEngine;

public class ComponentTitleAttribute : PropertyAttribute
{
    public string Placeholder {
        get;
        private set;
    }

    public ComponentTitleAttribute(string placeholder = "Enter title here...") {
        Placeholder = placeholder;
    }
}
