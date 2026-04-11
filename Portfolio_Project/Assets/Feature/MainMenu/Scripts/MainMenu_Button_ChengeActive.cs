using UnityEngine;
using UnityEngine.UI;

public class ToggleToAnimator : MonoBehaviour
{
    public Toggle toggle;
    public Animator animator;

    void Start()
    {
        toggle.onValueChanged.AddListener(OnChanged);
        animator.SetBool("IsOn", toggle.isOn);
    }

    void OnChanged(bool value)
    {
        animator.SetBool("IsOn", value);
    }
}