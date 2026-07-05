using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WIN, LOSE }

public class BattleSystem : MonoBehaviour
{
    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public SceneManager sceneManager;

    Unit playerUnit;
    Unit enemyUnit;

    private bool isPlayerChoosingAction;

    public BattleHUD playerHUD;
    public BattleHUD enemyHUD;

    public TMP_Text dialogueText;

    public BattleState state;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        GameObject playerGO = Instantiate(playerPrefab);
        playerUnit = playerGO.GetComponent<Unit>();
        
        GameObject enemyGO = Instantiate(enemyPrefab);
        enemyUnit = enemyGO.GetComponent<Unit>();

        dialogueText.text = "Bersiaplah untuk menghadapi " + enemyUnit.unitName;

        playerHUD.SetHUD(playerUnit);
        enemyHUD.SetHUD(enemyUnit);

        yield return new WaitForSeconds(2f);

        state = BattleState.PLAYERTURN;
        PlayerTurn();
    }

    IEnumerator EndBattle()
    {

        if(state == BattleState.WIN)
        {
            dialogueText.text = enemyUnit.unitName + " berhasil dikalahkan karena bingung dengan meme Gen Z";
            yield return new WaitForSeconds(2f);
            sceneManager.NextScene();
        }else if(state == BattleState.LOSE)
        {
            dialogueText.text = playerUnit.unitName + " gagal mengalahkan jokes bapak - bapak dan humornya menjadi receh";
            yield return new WaitForSeconds(2f);
            sceneManager.PreviousScene();
        }
    }

    IEnumerator PlayerAttack()
    {
        bool isDead = enemyUnit.TakeDamage(playerUnit.damage);
        enemyHUD.SetHP(enemyUnit.currentHP);
        dialogueText.text = "Menyerang dengan meme Gen Z";

        int action = Random.Range(0, 2);

        GameObject meme = Instantiate(playerUnit.attackImg[action]);

        yield return new WaitForSeconds(2f);

        Destroy(meme);

        yield return new WaitForSeconds(2f);

        if (isDead)
        {
            state = BattleState.WIN;
            StartCoroutine(EndBattle());
        }
        else
        {
            state = BattleState.ENEMYTURN;
            StartCoroutine(EnemyTurn());
        }
    }

    IEnumerator EnemyHeal()
    {
        dialogueText.text = enemyUnit.unitName + " mencoba mengingat kembali jokes bapak - bapak terbaiknya";
        yield return new WaitForSeconds(2f);

        enemyUnit.Heal(5);

        enemyHUD.SetHP(enemyUnit.currentHP);

        dialogueText.text = enemyUnit.unitName + " memulihkan 5 HP";
        yield return new WaitForSeconds(2f);

        state = BattleState.PLAYERTURN;
        PlayerTurn();
    }

    IEnumerator EnemyTurn()
    {
        bool canHeal = enemyUnit.currentHP < enemyUnit.maxHP;

        int action = Random.Range(0, 2);

        if (action == 1 && canHeal)
        {
            yield return StartCoroutine(EnemyHeal());
            yield break;
        }

        dialogueText.text = enemyUnit.unitName + " memberi tebak - tebakan";
        yield return new WaitForSeconds(1f);

        dialogueText.text = "Barang apa yang gak bohong";
        yield return new WaitForSeconds(2f);

        dialogueText.text = "Lampu, karena terus terang xixixixi";

        bool isDead = playerUnit.TakeDamage(enemyUnit.damage);

        playerHUD.SetHP(playerUnit.currentHP);

        yield return new WaitForSeconds(1f);

        if (isDead)
        {
            state = BattleState.LOSE;
            StartCoroutine(EndBattle());
        }
        else
        {
            state = BattleState.PLAYERTURN;
            PlayerTurn();
        }
    }

    void PlayerTurn()
    {
        isPlayerChoosingAction = true;
        dialogueText.text = "Pilih Aksi";
    }

    IEnumerator PlayerHeal()
    {

        playerUnit.Heal(5);
        playerHUD.SetHP(playerUnit.currentHP);
        dialogueText.text = "Mencoba menahan tertawa";

        yield return new WaitForSeconds(2f);
        state = BattleState.ENEMYTURN;
        StartCoroutine(EnemyTurn());
    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN) return;
        if (!isPlayerChoosingAction) return;

        isPlayerChoosingAction = false;

        StartCoroutine(PlayerAttack());
    }

    public void OnHealButton()
    {
        if (state != BattleState.PLAYERTURN) return;
        if (!isPlayerChoosingAction) return;

        isPlayerChoosingAction = false;

        StartCoroutine(PlayerHeal());
    }

}
