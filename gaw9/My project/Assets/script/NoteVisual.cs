using System.Collections;
using UnityEngine;

public class NoteVisual : MonoBehaviour
{
    public int noteIndex;
    public AudioSource audioSource;
    public AudioClip clip;

    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;

    public float scaleUp = 1.3f;
    public float effectDuration = 0.3f;

    Vector3 defaultScale;
    Material mat;
    Coroutine effectCoroutine;

    void Awake()
    {
        defaultScale = transform.localScale;
        mat = GetComponent<Renderer>().material;
        mat.color = normalColor;
    }

    public void PlayNote()
    {
        audioSource.PlayOneShot(clip);

        if (effectCoroutine != null)
            StopCoroutine(effectCoroutine);

        effectCoroutine = StartCoroutine(Effect());
    }

    IEnumerator Effect()
    {
        mat.color = highlightColor;
        transform.localScale = defaultScale * scaleUp;

        yield return new WaitForSeconds(effectDuration);

        mat.color = normalColor;
        transform.localScale = defaultScale;
    }

    void OnMouseDown()
    {
        GameManager.Instance.OnPlayerInput(noteIndex);
    }
}
