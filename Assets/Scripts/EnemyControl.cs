using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public enum EnemyState
{
    idle,
    attack,
    move
}

public class EnemyControl : MonoBehaviour
{
    private EnemyState currentState = EnemyState.idle;
    public Animator enemyAnimator;
    private EnemyStateMachine enemyStateMachine;
    public NavMeshAgent agent;
    private float currentHP = 100.0f;
    private bool isDead = false;
    public float playerDistance;

    public Transform player;
    public AudioSource AudioSource;
    //Attack sound
    public float AttackVolume = .8f;
    public AudioClip EnemyAttackSound;
    public float searchRange;
    public float attackRange = 3.0f;
    public float maxHP = 100.0f;
    public GameObject DealDamageArea;
    private Transform DealDamagePosition;
    public GameObject TakeDamageEffect;
    private Transform TakeDamageEffectPosition;
    private Slider enemyHealthBar;
    public MonsterDropper dropper;
    public bool IsDead
    {
        get { return isDead; }
    }

    private void Awake()
    {
        enemyAnimator = gameObject.GetComponent<Animator>();
        if (enemyAnimator == null || !enemyAnimator.enabled)
        {
            var childAnimators = gameObject.GetComponentsInChildren<Animator>(true);
            foreach (var animator in childAnimators)
            {
                if (animator.enabled)
                {
                    enemyAnimator = animator;
                    break;
                }
            }
        }
        agent = gameObject.GetComponent<NavMeshAgent>();
        dropper = gameObject.GetComponent<MonsterDropper>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHP = maxHP;
        enemyStateMachine = new EnemyStateMachine(this);
        player = GameObject.FindWithTag("Player").transform;
        TakeDamageEffectPosition = this.transform.Find("EnemyGetHitEffectPosition");
        DealDamagePosition = this.transform.Find("EnemyDamagePosition");
        enemyHealthBar = this.transform.Find("EnemyCanvas/Slider").gameObject.GetComponent<Slider>();

        DealDamageArea.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        playerDistance = Vector3.Distance(this.transform.position, this.player.position);
        if (!isDead)
        {
            enemyStateMachine.Update();
        }
        //EnemyStateController();
        //Dead();
        UIControl();
    }

    public void FaceToPlayer()
    {
        if (!isDead)
        {
            Vector3 PlayerPos = player.position;
            PlayerPos.y = this.transform.position.y;
            this.transform.LookAt(PlayerPos);
        }
    }

    /*
    private void EnemyStateController()
    {
        if (!isDead)
        {
            switch (currentState)
            {
                case EnemyState.idle:
                    this.agent.isStopped = true;
                    this.enemyAnimator.Play("MoveTree");
                    this.enemyAnimator.SetFloat("Speed", 0f);
                    this.enemyAnimator.SetBool("Attacking", false);

                    if (playerDistance <= searchRange && playerDistance > attackRange)
                    {
                        currentState = EnemyState.move;
                    }
                    break;

                case EnemyState.move:
                    FaceToPlayer();
                    this.agent.isStopped = false;
                    this.agent.SetDestination(this.player.position);
                    this.enemyAnimator.SetFloat("Speed", 1f);
                    this.enemyAnimator.SetBool("Attacking", false);

                    if (playerDistance > searchRange)
                    {
                        currentState = EnemyState.idle;
                    }
                    else if (playerDistance <= attackRange)
                    {
                        currentState = EnemyState.attack;
                    }
                    break;

                case EnemyState.attack:
                    this.agent.isStopped = true;
                    EnemyAttack();

                    if (playerDistance > attackRange)
                    {
                        currentState = EnemyState.move;
                    }
                    else if (playerDistance > searchRange)
                    {
                        currentState = EnemyState.idle;
                    }
                    else
                    {
                        currentState = EnemyState.attack;
                    }
                    break;
            }
        }
    }*/

    public void EnemyAttack()
    {
        if (enemyAnimator.GetBool("Attacking"))
        {
            return;
        }
        else
        {
            enemyAnimator.SetBool("Attacking", true);
        }
    }

    private void PlayAttackSound(AnimationEvent attackSoundEvent)
    {
        if (Random.Range(1,5) == 1)
        {
            AudioSource.PlayOneShot(EnemyAttackSound, AttackVolume);
        }
    }

    private void DealDamage()
    {
        this.DealDamageArea.SetActive(true);
    }

    private void EndAttackingAction()
    {
        this.DealDamageArea.SetActive(false);
        this.enemyAnimator.SetBool("Attacking", false);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;
        currentHP -= damage;
        Instantiate(TakeDamageEffect, TakeDamageEffectPosition.position, TakeDamageEffectPosition.rotation);
        //Debug.Log("Enemy taking damage: " + damage.ToString());

        if (currentHP <= 0)
        {
            enemyStateMachine.SwitchState(enemyStateMachine.enemyDeadState);
            Destroy(this.gameObject, 3f);
        }
        //StartUnderAttackAnim();
        else this.enemyAnimator.CrossFade("get_hit", 0.1f);
    }

    /*
    private void StartUnderAttackAnim()
    {
        enemyAnimator.SetBool("TakingDamage", true);
    }
    */

    private void EndUnderAttackAnim()
    {
        enemyAnimator.SetBool("TakingDamage", false);
    }

    private void Dead()
    {
        if (currentHP <= 0 && !isDead)
        {
            isDead = true;
            enemyAnimator.CrossFade("dead_02", 0.1f);
            GetComponent<QuestEnemyContext>()?.ReportDeath();
            dropper?.DropLoot();
            Destroy(this.gameObject, 3f);
        }
    }

    private void UIControl()
    {
        enemyHealthBar.value = currentHP / maxHP;
    }
}
