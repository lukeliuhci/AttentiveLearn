using UnityEngine;
using System.Collections;

public class ColliderColorChanger : MonoBehaviour
{
    [Header("Collider References")]
    [Tooltip("Assign your 5 collider GameObjects here")]
    public GameObject[] hitColliders = new GameObject[5];

    [Header("Color Settings")]
    [Tooltip("Color to change to when collision occurs")]
    public Color collisionColor = Color.red;

    [Tooltip("How long the color remains visible after collision ends")]
    public float colorFadeDuration = 0.5f;

    [Tooltip("How quickly the color fades back to transparent")]
    public float fadeSpeed = 2.0f;

    private Renderer[] colliderRenderers;
    private Material[] colliderMaterials;
    private Coroutine[] fadeCoroutines;

    void Start()
    {
        InitializeColliders();
    }

    void InitializeColliders()
    {
        colliderRenderers = new Renderer[hitColliders.Length];
        colliderMaterials = new Material[hitColliders.Length];
        fadeCoroutines = new Coroutine[hitColliders.Length];

        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i] != null)
            {
                colliderRenderers[i] = hitColliders[i].GetComponent<Renderer>();
                if (colliderRenderers[i] == null)
                {
                    colliderRenderers[i] = hitColliders[i].AddComponent<MeshRenderer>();
                }

                colliderMaterials[i] = new Material(Shader.Find("Transparent/Diffuse"));
                colliderRenderers[i].material = colliderMaterials[i];

                Color startColor = collisionColor;
                startColor.a = 0.1f;
                colliderMaterials[i].color = startColor;
            }
        }
    }

    public void OnColliderHit(GameObject hitCollider)
    {
        Debug.Log("OnColliderHit: " +  hitCollider.ToString());
        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i] == hitCollider)
            {
                if (fadeCoroutines[i] != null)
                {
                    StopCoroutine(fadeCoroutines[i]);
                }

                Color fullColor = collisionColor;
                fullColor.a = 1f;
                colliderMaterials[i].color = fullColor;
                break;
            }
        }
    }

    public void OnColliderExit(GameObject exitedCollider)
    {
        for (int i = 0; i < hitColliders.Length; i++)
        {
            if (hitColliders[i] == exitedCollider)
            {
                fadeCoroutines[i] = StartCoroutine(FadeOutColor(i));
                break;
            }
        }
    }

    IEnumerator FadeOutColor(int index)
    {
        yield return new WaitForSeconds(colorFadeDuration);

        Color currentColor = colliderMaterials[index].color;
        while (currentColor.a > 0)
        {
            currentColor.a -= Time.deltaTime * fadeSpeed;
            colliderMaterials[index].color = currentColor;
            yield return null;
        }

        currentColor.a = 0;
        colliderMaterials[index].color = currentColor;
        fadeCoroutines[index] = null;
    }
}
