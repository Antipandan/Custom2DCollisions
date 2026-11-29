using CustomUtility;
using UnityEngine;
using Button = UnityEngine.UI.Button;

public class ReloadSceneButton : CustomMonobehaviour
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
        if (button != null) button.onClick.AddListener(ReloadScene);
    }

    protected override void UnsubscribeEvents()
    {
        if (button != null) button.onClick.RemoveListener(ReloadScene);
    }

    private void ReloadScene()
    {
        GameUtilities.ReloadScene();
    }
}