using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BallController : MonoBehaviour {

    public int force;

    private Rigidbody2D rb;
    private int scoreP1;
    private int scoreP2;

    private Text scoreTextP1;
    private Text scoreTextP2;

    private GameObject finishPanel;
    private Text winnerText;

    private AudioSource audioSource;
    public AudioClip hitSound;

    void Start () {
       rb = GetComponent<Rigidbody2D> ();
       Vector2 direction = new Vector2 (2, 0).normalized;
       rb.AddForce (direction * force);
       
       scoreP1 = 0;
       scoreP2 = 0;

       scoreTextP1 = GameObject.Find ("Score1").GetComponent<Text> ();
       scoreTextP2 = GameObject.Find ("Score2").GetComponent<Text> ();

       finishPanel = GameObject.Find ("FinishedPanel");
       finishPanel.SetActive (false);

       audioSource = GetComponent<AudioSource> ();
    }
    
    void Update () {
       
    }

    void ResetBall() {
       transform.localPosition = Vector2.zero;
       rb.linearVelocity = Vector2.zero;
    }

    void OnCollisionEnter2D (Collision2D collision) {
       if (collision.gameObject.name == "RightEdge") {
          ResetBall ();
          Vector2 direction = new Vector2 (2, 0).normalized;
          rb.AddForce (direction * force);
          scoreP1++;
          UpdateScoreUI ();

          if (scoreP1 >= 5) {
             ShowFinishPanel("Blue Player Winner!", Color.blue);
             Destroy (gameObject);
             return;
          }
       }

       if (collision.gameObject.name == "LeftEdge") {
          ResetBall ();
          Vector2 direction = new Vector2 (-2, 0).normalized;
          rb.AddForce (direction * force);
          scoreP2++;
          UpdateScoreUI ();

          if (scoreP2 >= 5) {
             ShowFinishPanel("Red Player Winner!", Color.red);
             Destroy (gameObject);
             return;
          }
       }

       if (collision.gameObject.name == "Player1" || collision.gameObject.name == "Player2") {
          float angle = (transform.position.y - collision.transform.position.y) * 5f;
          Vector2 direction = new Vector2 (rb.linearVelocity.x, angle).normalized;
          rb.linearVelocity = Vector2.zero;
          rb.AddForce (direction * force * 2);
       }

       audioSource.PlayOneShot (hitSound);
    }

    void UpdateScoreUI() {
       scoreTextP1.text = scoreP1.ToString();
       scoreTextP2.text = scoreP2.ToString();
    }

    void ShowFinishPanel(string message, Color winnerColor) {
       finishPanel.SetActive (true);
       winnerText = GameObject.Find ("Winner").GetComponent<Text> ();
       winnerText.text = message;
       winnerText.color = winnerColor;
    }
}