using System;
using CustomUtility;
using UnityEngine;
using Button = UnityEngine.UI.Button;
public class ExitButton : CustomMonobehaviour
{
    [SerializeField] private Button button;

    protected override void CheckReferences()
    {
        base.CheckReferences();
        ReferenceValidator.CheckComponentForNull(ref button, gameObject, nameof(button));
    }

    protected override void SubscribeEvents()
    {
        base.SubscribeEvents();
        if (button == null) return;
        button.onClick.AddListener(Quit);
    }

    private static void Quit()
    {
        #if UNITY_EDITOR
        ErrorHandling.ExitPlayModeProperly();
        #endif
        Application.Quit(0);
    }
    protected override void UnsubscribeEvents()
    {
        button.onClick.RemoveListener(Quit);
    }
}