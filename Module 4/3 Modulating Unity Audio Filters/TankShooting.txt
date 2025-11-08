using UnityEngine;
using UnityEngine.UI;

namespace Complete
{
    public class TankShooting : Monobehaviour
    {
        public int m_PlayerNumber = 1;              // Used to identify the different players.
        public Rigidbody m_Shell;                   // Prefab of the shell.
        public Transform m_FireTransform;           // A child of the tank where the shells are spawned.
        public Slider m_AimSlider;                  // A child of the tank that displays the current launch force.
        public float m_MinLaunchForce = 15f;        // The force given to the shell if the fire button is not held.
        public float m_MaxLaunchForce = 30f;        // The force given to the shell if the fire button is held for the max charge time.
        public float m_MaxChargeTime = 0.75f;       // How long the shell can charge for before it is fired at max force.

        public bool applyBonusPower = false;        // Is the player currently powered up?
        public float Timer;                         // A timer that counts down how long it has been since the player got a power up.
        public float effectTime;                    // How long the player will be powered up for.

        private string m_FireButton;                // The input axis that is used for launching shells.
        private float m_CurrentLaunchForce;         // The force that will be given to the shell when the fire button is released.
        private float m_ChargeSpeed;                // How fast the launch force increases, based on the max charge time.
        private bool m_Fired;                       // Whether or not the shell has been launched with this button press.

        private AudioSource source;
        public AudioClip[] clips = new AudioClip[3];
        private static int lastIndex = 0;

        public AudioClip ShotChargingClip;
        private AudioEchoFilter echo;

        private void OnEnable()
        {
            // When the tank is turned on, reset the launch force and the UI
            m_CurrentLaunchForce = m_MinLaunchForce;
            m_AimSlider.value = m_MinLaunchForce;
        }

        private void Start ()
        {
            // The fire axis is based on the player number.
            m_FireButton = "Fire" + m_PlayerNumber;

            // The rate that the launch force charges up is the range of possible forces by the max charge time.
            m_ChargeSpeed = (m_MaxLaunchForce - m_MinLaunchForce) / m_MaxChargeTime;

            source = GetComponent<AudioSource>();
            echo = GetComponent<AudioEchoFilter>();
        }


        private void Update ()
        {
            // The slider should have a default value of the minimum launch force.
            m_AimSlider.value = m_MinLaunchForce;

            // If the max force has been exceeded and the shell hasn't yet been launched...
            if (m_CurrentLaunchForce >= m_MaxLaunchForce && !m_Fired)
            {
                // ... use the max force and launch the shell.
                m_CurrentLaunchForce = m_MaxLaunchForce;
                Fire ();
            }
            // Otherwise, if the fire button has just started being pressed...
            else if (Input.GetButtonDown (m_FireButton))
            {
                source.clip = ShotChargingClip;
                source.Play();
                // ... reset the fired flag and reset the launch force.
                m_Fired = false;
                m_CurrentLaunchForce = m_MinLaunchForce;
            }
            // Otherwise, if the fire button is being held and the shell hasn't been launched yet...
            else if (Input.GetButton (m_FireButton) && !m_Fired)
            {
                echo.wetMix += Time.deltaTime / m_MaxChargeTime;
                // Increment the launch force and update the slider.
                m_CurrentLaunchForce += m_ChargeSpeed * Time.deltaTime;

                m_AimSlider.value = m_CurrentLaunchForce;
            }
            // Otherwise, if the fire button is released and the shell hasn't been launched yet...
            else if (Input.GetButtonUp (m_FireButton) && !m_Fired)
            {
                // ... launch the shell.
                Fire ();
            }

            if (applyBonusPower)
                ApplyBonus();

            if (!applyBonusPower && GetComponent<ParticleSystem>().isPlaying)
                GetComponent<ParticleSystem>().Stop();
        }

        

        private void ApplyBonus()
        {
            if (Timer == effectTime)
            {
                GetComponent<ParticleSystem>().Play();
            }

            Timer -= Time.deltaTime;

            if(Timer <= 0f)
            {
                applyBonusPower = false;
                GetComponent<ParticleSystem>().Stop();
            }
        }

        private void OnDisable()
        {
            applyBonusPower = false;
        }

        private void Fire ()
        {
            // Set the fired flag so only Fire is only called once.
            m_Fired = true;

            // Create an instance of the shell and store a reference to it's rigidbody.
            Rigidbody shellInstance =
                Instantiate (m_Shell, m_FireTransform.position, m_FireTransform.rotation) as Rigidbody;

            // Set the shell's velocity to the launch force in the fire position's forward direction.
            shellInstance.velocity = m_CurrentLaunchForce * m_FireTransform.forward;

            //Add A Bonus Force If The Player Is Powered Up
            if(applyBonusPower)
                shellInstance.GetComponent<ShellExplosion>().applyBonus = true;

            // Reset the launch force.  This is a precaution in case of missing button events.
            m_CurrentLaunchForce = m_MinLaunchForce;

            source.Stop();
            echo.wetMix = 0f;

            int newIndex = Random.Range(0, clips.Length);

            while (newIndex == lastIndex)
                newIndex = Random.Range(0, clips.Length);

            Debug.Log("new Index: " + newIndex);
            source.PlayOneShot(clips[newIndex]);
            lastIndex = newIndex;
        }
    }
}