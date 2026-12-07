using System;
using UnityEngine;

public class EngineNoises : MonoBehaviour
{
    //Max speed is 18
    private AudioSource source;
    [SerializeField] private AudioClip idle;
    [SerializeField] private AudioClip low;
    [SerializeField] private AudioClip med;
    [SerializeField] private AudioClip high;
    [SerializeField] private AudioClip max;
    private Rigidbody rb;
    public enum Gear
    { 
        IDLE,
        LOW,
        MED,
        HIGH,
        MAX
    }
    public Gear gear;
    bool switched = false;
    Vector3 test;
    void Start()
    {
        rb = this.GetComponent<Rigidbody>();
        source = this.GetComponent<AudioSource>();
        gear = Gear.IDLE;
        source.clip = idle;
        source.Play();
    }

    void FixedUpdate()
    {
        test = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
        if (gear != Gear.IDLE && test.magnitude <= 2)
        {
            source.generator = idle;
            gear = Gear.IDLE;
            source.Play();
        }
        else if (gear != Gear.LOW && test.magnitude > 2 &&
                    rb.linearVelocity.magnitude <= 10)
        {
            source.generator = low;
            gear = Gear.LOW;
            source.Play();
        }
        if (gear != Gear.MED && test.magnitude > 10 &&
                    rb.linearVelocity.magnitude <= 20)
        {
            source.generator = med;
            gear = Gear.MED;
            source.Play();
        }
        else if (gear != Gear.HIGH && test.magnitude > 20 &&
                    rb.linearVelocity.magnitude <= 22)
        {
            source.generator = high;
            gear = Gear.HIGH;
            source.Play();
        }
        else if (gear != Gear.MAX && test.magnitude > 22f)
        {
            source.generator = max;
            gear = Gear.MAX;
            source.Play();
        }
    }
}
