using UCHPropLib;
using UnityEngine;

namespace UCHFollowMine
{
    /// <summary>
    /// Sits still until a player comes close, warns, then flies after that player and explodes on contact or when its
    /// time is up. It is back in its place for the next run.
    ///
    /// Every player's game moves the mine itself. Only the two moments that must match for everyone are sent: who
    /// woke it, and where it blew up. The chased player's own game reports the hit, so nobody dies to a mine that was
    /// still a step away on their screen.
    /// </summary>
    public class FollowMine : PropBlock
    {
        private const float WakeRadius = 4f;
        private const float WarnTime = 0.5f;
        private const float ChaseTime = 4f;
        private const float TopSpeed = 9.5f;
        private const float Acceleration = 22f;
        private const float HitRadius = 0.85f;
        private const float BlastRadius = 1.9f;

        private const byte WakeMessage = 1;
        private const byte ExplodeMessage = 2;

        private enum State { Idle, Warning, Chasing, Exploded }

        internal static Sprite IdleSprite, ArmedSprite, BlastSprite;

        private State state;
        private float stateTime;
        private Vector2 velocity;
        private Character target;
        private bool messageSent;

        private SpriteRenderer Art => ArtSprites[0];

        internal static void Configure(PropBlock prop)
        {
            prop.KillType = "FollowMine";
            prop.SFXEventName = "Minibomb";
            // Solid only while building, so that nothing else can be placed inside it.
            foreach (ColliderModeControl control in prop.AllColliderControls)
                control.RunPhase = false;
        }

        public override void Reset()
        {
            base.Reset();
            state = State.Idle;
            stateTime = 0f;
            velocity = Vector2.zero;
            target = null;
            messageSent = false;
            Art.transform.localPosition = Vector3.zero;
            Art.transform.rotation = transform.rotation;
            Art.sprite = IdleSprite;
            Art.enabled = true;
        }

        public override void Enable()
        {
            base.Enable();
            // The game enables blocks again at several moments of a run.
            Art.enabled = state != State.Exploded;
        }

        protected override void Act(float deltaTime)
        {
            base.Act(deltaTime);
            stateTime += deltaTime;
            switch (state)
            {
                case State.Idle:
                    LookForPlayer();
                    break;
                case State.Warning:
                    Art.transform.localPosition = Random.insideUnitCircle * 0.05f;
                    if (stateTime >= WarnTime)
                    {
                        Art.transform.localPosition = Vector3.zero;
                        Art.sortingLayerName = "MovingBlocks";
                        ChangeState(State.Chasing);
                    }
                    break;
                case State.Chasing:
                    Chase(deltaTime);
                    break;
            }
        }

        private void LookForPlayer()
        {
            if (messageSent)
                return;
            foreach (Character character in LivingCharacters())
            {
                if (character.hasAuthority && Distance(character) <= WakeRadius)
                {
                    messageSent = true;
                    Send(WakeMessage, character.networkNumber);
                    return;
                }
            }
        }

        private void Chase(float deltaTime)
        {
            bool hasTarget = IsAlive(target);
            if (hasTarget)
            {
                Vector2 wanted = (Center(target) - (Vector2)Art.transform.position).normalized * TopSpeed;
                velocity = Vector2.MoveTowards(velocity, wanted, Acceleration * deltaTime);
            }
            Art.transform.position += (Vector3)(velocity * deltaTime);
            Art.transform.rotation = Quaternion.Euler(0f, 0f, -velocity.x * 2f);

            if (messageSent)
                return;
            bool hit = hasTarget && target.hasAuthority && Distance(target) <= HitRadius;
            bool over = LobbyManager.instance.IsHost && (!hasTarget || stateTime >= ChaseTime);
            if (hit || over)
            {
                messageSent = true;
                Send(ExplodeMessage, 0, Art.transform.position);
            }
        }

        protected override void OnMessage(byte kind, int value, Vector2 position)
        {
            // Outside a run this is a late message from the previous one.
            if (!Active)
                return;
            if (kind == WakeMessage && state == State.Idle)
            {
                foreach (Character character in LivingCharacters())
                {
                    if (character.networkNumber == value)
                        target = character;
                }
                messageSent = false;
                Art.sprite = ArmedSprite;
                AkSoundEngine.PostEvent("SFX_ThwompBlock_Alert", gameObject);
                ChangeState(State.Warning);
            }
            else if (kind == ExplodeMessage && (state == State.Warning || state == State.Chasing))
            {
                Explode(position);
            }
        }

        private void Explode(Vector2 position)
        {
            Art.transform.position = position;
            Art.enabled = false;
            ChangeState(State.Exploded);
            Blast.Create(position, BlastRadius);
            AkSoundEngine.PostEvent("SFX_Pieces_Minibomb_Explode", gameObject);
            LobbyManager.instance.GetCurrentZoomCamera()?.shakeCamera();

            // Only acts on this machine's characters; the other players' games take care of theirs.
            foreach (Character character in LivingCharacters())
            {
                if (Distance(character) <= BlastRadius)
                    character.KillCharacter(KillType, deathFreezeOn: true, placedByPlayerNumber);
            }
        }

        private void ChangeState(State next)
        {
            state = next;
            stateTime = 0f;
        }

        private float Distance(Character character) => Vector2.Distance(Center(character), Art.transform.position);

        /// <summary>A character's position is at its hips; this is the middle of its body.</summary>
        private static Vector2 Center(Character character)
        {
            return character.transform.position + Vector3.up * (0.3f * character.transform.localScale.y);
        }
    }
}
