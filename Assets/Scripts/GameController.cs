using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameController : MonoBehaviour
{

    private List<GameObject> _cans; // Lista de elementos de objetivos
    private int _score = 0;

    public TextMeshProUGUI scoreText;
    
    void Start()
    {
        _cans = new List<GameObject>(GameObject.FindGameObjectsWithTag("Cans"));
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
    }
    public void TargetHit(GameObject go)
    {
        if (_cans.Contains(go))
        {
            _score += 10;
            _cans.Remove(go);
            Debug.Log("Score: " + _score);
            scoreText.text = "Score: " + _score;
            Destroy(go, 5);
        }
    }

}
