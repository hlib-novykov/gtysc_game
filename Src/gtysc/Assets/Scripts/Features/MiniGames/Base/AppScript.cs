using Core.Abstractions;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

public class AppScript : SceneTransition
{
    [SerializeField] private string completionFlag;
    [Inject] private readonly IStoryManager storyManager;

    private float lastClickTime;
    private float doubleClickTimeThreshold = 0.2f;

    private Collider2D objectCollider;

    protected override void Start()
    {
        objectCollider = GetComponent<Collider2D>();

        if (objectCollider == null)
        {
            Debug.LogError("Collider was not found on the object!");
        }

        if (!string.IsNullOrEmpty(completionFlag) && storyManager?.CheckFlag(completionFlag) == true)
        {
            var marker = new GameObject("Completed").AddComponent<TextMeshPro>();
            marker.transform.SetParent(transform, false);
            marker.transform.localPosition = new Vector3(0.43f, 0.43f, 0f);
            marker.rectTransform.sizeDelta = new Vector2(0.75f, 0.45f);
            marker.text = "OK";
            marker.fontSize = 3f;
            marker.fontStyle = FontStyles.Bold;
            marker.color = new Color(0.65f, 1f, 0.4f);
            marker.alignment = TextAlignmentOptions.Center;
            marker.GetComponent<MeshRenderer>().sortingOrder = GetComponent<SpriteRenderer>().sortingOrder + 1;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            if (Mathf.Abs(mousePosition.x - transform.position.x) < 0.5)
            {
                if (Mathf.Abs(mousePosition.y - transform.position.y) < 0.5)
                {
                    float timeSinceLastClick = Time.time - lastClickTime;

                    if (timeSinceLastClick < doubleClickTimeThreshold)
                    {
                        StartCoroutine(LoadLevel());
                    }

                    lastClickTime = Time.time;
                }
            }
        }
    }

}
