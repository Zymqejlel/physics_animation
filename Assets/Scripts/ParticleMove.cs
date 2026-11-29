using UnityEngine;

public class ParticleMove : MonoBehaviour
{
    public ParticleSystem ps;
    public float rotSpeed = 90f;
    private int colorIdx;
    private float sizeVal = 1f;
    private float speedVal = 5f;

    void Start()
    {
        ps = GetComponent<ParticleSystem>();
    }

    void Update()
    {
        if(ps == null) return;
        var main = ps.main;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Rotate(Vector3.right, -rotSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Rotate(Vector3.right, rotSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(Vector3.up, -rotSpeed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(Vector3.up, rotSpeed * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            colorIdx++;
            if (colorIdx % 3 == 0) main.startColor = Color.red;
            else if (colorIdx % 3 == 1) main.startColor = Color.green;
            else main.startColor = Color.blue;
        }

        if (Input.GetKey(KeyCode.Alpha1))
        {
            sizeVal += Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Alpha2))
        {
            sizeVal = Mathf.Max(0.1f, sizeVal - Time.deltaTime);
        }
        main.startSize = new ParticleSystem.MinMaxCurve(sizeVal);

        if (Input.GetKey(KeyCode.Alpha3))
        {
            speedVal += Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.Alpha4))
        {
            speedVal = Mathf.Max(0.1f, speedVal - Time.deltaTime);
        }
        main.startSpeed = new ParticleSystem.MinMaxCurve(speedVal);
    }
}