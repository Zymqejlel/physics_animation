using UnityEngine;
using System.Collections.Generic;

public class RopeSimulation : MonoBehaviour
{
    [Header("绳索参数")]
    public int massCount = 80;
    public float mass = 0.05f;
    public float springK = 10000f;
    public float restLength = 0.08f;
    public float dampingSpring = 0.2f;
    public Vector3 gravity = new Vector3(0, -9.81f, 0);
    public float airDamping = 0.02f;
    public float groundY = 0.5f;
    public float moveSpeed = 7f;

    private List<RopeMass> masses = new List<RopeMass>();
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();

        lineRenderer.positionCount = massCount;
        lineRenderer.startWidth = 0.08f;
        lineRenderer.endWidth = 0.08f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.yellow;
        lineRenderer.endColor = Color.yellow;

        Vector3 startPos = new Vector3(0, 3.2f, 0);
        masses.Clear();
        for (int i = 0; i < massCount; i++)
        {
            RopeMass m = new RopeMass();
            m.pos = startPos;
            m.prevPos = startPos;
            m.vel = Vector3.zero;
            masses.Add(m);
            startPos += Vector3.forward * restLength;
        }

        masses[masses.Count - 1].vel.z = 10f;
    }

    void FixedUpdate()
    {
        Vector3 headVel = Vector3.zero;
        if (Input.GetKey(KeyCode.UpArrow)) headVel.z += moveSpeed;
        if (Input.GetKey(KeyCode.DownArrow)) headVel.z -= moveSpeed;
        if (Input.GetKey(KeyCode.LeftArrow)) headVel.x -= moveSpeed;
        if (Input.GetKey(KeyCode.RightArrow)) headVel.x += moveSpeed;
        if (Input.GetKey(KeyCode.Home)) headVel.y += moveSpeed;
        if (Input.GetKey(KeyCode.End)) headVel.y -= moveSpeed;

        masses[0].vel = headVel;

        float dt = Time.fixedDeltaTime;
        float maxDt = 0.002f;
        int iter = Mathf.FloorToInt(dt / maxDt) + 1;
        float subDt = dt / iter;

        for (int it = 0; it < iter; it++)
        {
            SimulateStep(subDt);
        }

        for (int i = 0; i < masses.Count; i++)
        {
            lineRenderer.SetPosition(i, masses[i].pos);
        }
    }

    void SimulateStep(float dt)
    {
        for (int i = 0; i < masses.Count; i++)
        {
            RopeMass m = masses[i];
            m.vel += gravity * dt;
            m.vel *= (1 - airDamping);
            m.prevPos = m.pos;
            m.pos += m.vel * dt;

          
            if (m.pos.y < groundY)
            {
                m.pos.y = groundY;
                m.vel.y *= -0.2f;
            }
        }

        for (int i = 0; i < masses.Count - 1; i++)
        {
            RopeMass a = masses[i];
            RopeMass b = masses[i + 1];
            Vector3 dir = b.pos - a.pos;
            float dist = dir.magnitude;
            float delta = dist - restLength;
            Vector3 force = dir.normalized * delta * springK;

            a.vel += force / mass * dt;
            b.vel -= force / mass * dt;

            Vector3 relVel = b.vel - a.vel;
            Vector3 dampForce = dir.normalized * Vector3.Dot(relVel, dir.normalized) * dampingSpring;
            a.vel += dampForce / mass * dt;
            b.vel -= dampForce / mass * dt;
        }
    }

    public class RopeMass
    {
        public Vector3 pos;
        public Vector3 prevPos;
        public Vector3 vel;
    }
}