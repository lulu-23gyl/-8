using UnityEngine;

public class PhysicsDrivenEmitter : MonoBehaviour
{
    public ParticleSystem ps;
    public float emitRatePerSecond = 20f;

    private float _timer;

    void FixedUpdate()
    {
        // FixedUpdate 的时间间隔是 Time.fixedDeltaTime（默认 0.02s）
        _timer += Time.fixedDeltaTime;
        float interval = 1f / emitRatePerSecond;

        while (_timer >= interval)
        {
            _timer -= interval;
            ps.Emit(1); // 每次发射一个粒子
        }
    }
}