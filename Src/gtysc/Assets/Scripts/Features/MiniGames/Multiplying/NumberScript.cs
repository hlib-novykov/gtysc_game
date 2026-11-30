using TMPro;
using UnityEngine;

public class NumberScript : MonoBehaviour
{
    [SerializeField] private TMP_FontAsset numberFont;

    private int value;
    private bool isChosen;

    private Collider2D objectCollider;

    private TextMeshPro numberText;
    private SpriteRenderer circleSprite;
    private static readonly Color numberColor = new Color(0.12f, 0.06f, 0.2f);
    private static readonly Color chosenColor = new Color(0.74f, 0.02f, 0.29f);

    private NumberScript connected;

    public void Init(int value)
    {
        isChosen = false;

        this.value = value;


        objectCollider = transform.GetChild(1).GetComponent<Collider2D>();

        numberText = new GameObject("Number").AddComponent<TextMeshPro>();
        numberText.transform.SetParent(transform, false);
        numberText.transform.localPosition = new Vector3(0f, 0.23f, 0f);
        numberText.rectTransform.sizeDelta = new Vector2(1.4f, 1.3f);
        numberText.font = numberFont;
        numberText.fontSize = 9f;
        numberText.fontStyle = FontStyles.Bold;
        numberText.alignment = TextAlignmentOptions.Center;
        numberText.text = value.ToString();
        numberText.color = numberColor;
        numberText.GetComponent<MeshRenderer>().sortingOrder = 3;

        circleSprite = transform.GetChild(2).GetComponent<SpriteRenderer>();
        circleSprite.color = Color.white;
        connected = null;
    }

    public bool IsBound(Vector2 position)
    {
        Vector2 size = objectCollider.bounds.size;

        if (Mathf.Abs(position.x - transform.position.x) < size.x / 2)
        {
            if (Mathf.Abs(position.y - transform.position.y) < size.y / 2)
            {
                return true;
            }
        }
        return false;
    }

    public void UpdateConnected(NumberScript toConnect, Color color)
    {
        if (toConnect != null && toConnect != this)
        {
            DisconnectIfConnected();
            toConnect.DisconnectIfConnected();

            connected = toConnect;
            toConnect.connected = this;

            circleSprite.color = color;
            toConnect.circleSprite.color = color;
        }
    }

    private void DisconnectIfConnected()
    {
        if (connected != null)
        {
            connected.circleSprite.color = Color.white;
            connected.connected = null;
            connected = null;
        }
    }

    public void SetChosen(bool chosen)
    {
        isChosen = chosen;
    }

    public void UpdateChosen()
    {
        numberText.color = isChosen ? chosenColor : numberColor;
    }

    public bool IsConnected()
    {
        return connected != null;
    }

    public Color GetCircleColor()
    {
        return circleSprite.color;
    }

    public int GetMultiply()
    {
        return connected == null ? 0 : value * connected.value;
    }

    public int GetValue()
    {
        return value;
    }
}
