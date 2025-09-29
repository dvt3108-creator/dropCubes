using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DiceManager : MonoBehaviour
{
    [SerializeField] private Dice dicePrefab;
    [SerializeField] private int diceCount = 5;
    [SerializeField] private float minForce = 5f;
    [SerializeField] private float maxForce = 15f;

    private readonly List<Dice> dices = new List<Dice>();

    private void Awake()
    {
        for (var i = 0; i < diceCount; i++)
        {
            var d = Instantiate(dicePrefab, new Vector3(i * 2f, 1f, 0), Quaternion.identity);
            dices.Add(d);
        }
    }
    public void ThrowAll()
    {
        foreach (var d in dices)
            d.Throw(minForce, maxForce);

        StartCoroutine(WaitAndScore());
    }
    private IEnumerator WaitAndScore()
    {
        var allStopped = false;
        while (!allStopped)
        {
            allStopped = true;
            foreach (var d in dices)
                if (!d.IsStopped())
                    allStopped = false;

            yield return null;
        }

        var score = 0;
        foreach (var d in dices)
            score += d.GetTopFaceValue();

        Debug.Log(score);
    }
}
