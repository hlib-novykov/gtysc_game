using UnityEngine;

public class NumberScript : MonoBehaviour
{
    [SerializeField] private Transform[] numPrefabs;

    private Transform num;
    private int value;
    private bool isChosen;

    private Collider2D objectCollider;

    private SpriteRenderer numberSprite;
    private SpriteRenderer circleSprite;
    private static readonly Color numberColor = new Color(0.12f, 0.06f, 0.2f);
    private static readonly Color chosenColor = new Color(0.74f, 0.02f, 0.29f);

    private NumberScript connected;

    public void Init(int value)
    {
        isChosen = false;

        this.value = value;

        num = Instantiate(numPrefabs[value - 1], transform);
        num.localPosition = new Vector3(0f, 0.23f, 0f);
        num.localScale = new Vector3(0.65f, 0.65f, 1f);

        objectCollider = transform.GetChild(1).GetComponent<Collider2D>();

        numberSprite = num.GetComponent<SpriteRenderer>();
        numberSprite.color = numberColor;
        numberSprite.gameObject.SetActive(true);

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
        if(isChosen)
        {
            numberSprite.color = chosenColor;
        }
        else
        {
            numberSprite.color = numberColor;
        }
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
