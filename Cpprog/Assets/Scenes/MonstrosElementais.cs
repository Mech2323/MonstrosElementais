using System;
using UnityEngine;

public class MonstrosElementais : MonoBehaviour
{
    [SerializeField] private bool agua = false;
    [SerializeField] private bool fogo = false;
    [SerializeField] private bool pedra = false;

    [SerializeField] private int pontos;
    [SerializeField] private int pontosIA;
    [SerializeField] private bool jogo = true;

    [SerializeField] private int monstroinimigo;

    //1 = agua , 2 = pedra, 3 = fogo.

    void Start()
    {
       


    }
    // Update is called once per frame
    void Update()
    {
        if (jogo == true)
        {
            
                 if (agua == true)
                {

                    monstroinimigo = UnityEngine.Random.Range(1, 4);
                    if (monstroinimigo == 1)
                    {
                        print("Dois monstros de água se empatam! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA);

                    }
                    else if (monstroinimigo == 2)
                    {
                        ++pontosIA;
                        print("O monstro de pedra inimigo vence o seu! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA);
                        
                    }
                    else if (monstroinimigo == 3)
                    {
                        ++pontos;
                        print("O Seu monstro de água vence o monstro de fogo inimigo! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA);
                        
                    }
                    agua = false;
                if (pontos == 3)
                {
                    jogo = false;
                    print("parabéns você ganhou!");
                }
                else if (pontosIA == 3)
                {
                    jogo = false;
                    print("Mais sorte na próxima!");
                }
            }
                else if (pedra == true)
                {
                    monstroinimigo = UnityEngine.Random.Range(1, 4);
                    if (monstroinimigo == 2)
                    {
                        print("Dois monstros de pedra se empatam! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA);

                    }
                    else if (monstroinimigo == 3)
                    {
                    ++pontosIA;
                        print("O monstro de fogo inimigo vence o seu! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA );
                        
                    }
                    else if (monstroinimigo == 1)
                    {
                    ++pontos;
                        print("O Seu monstro de pedra vence o monstro de água inimigo! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA );
                        
                    }
                    pedra = false;
                if (pontos == 3)
                {
                    jogo = false;
                    print("parabéns você ganhou!");
                }
                else if (pontosIA == 3)
                {
                    jogo = false;
                    print("Mais sorte na próxima!");
                }
            }
                else if (fogo == true)
                {
                    monstroinimigo = UnityEngine.Random.Range(1, 4);
                    if (monstroinimigo == 3)
                    {
                        print("Dois monstros de fogo se empatam! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA );

                    }
                    else if (monstroinimigo == 1)
                    { ++pontosIA;
                        print("O monstro de água inimigo vence o seu! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA );
                       
                    }
                    else if (monstroinimigo == 2)
                    {    ++pontos;
                        print("O Seu monstro de fogo vence o monstro de pedra inimigo! Seus Pontos: " + pontos + ", pontos inimigos: " + pontosIA );
                        
                    }
                    fogo = false;
                if (pontos == 3)
                {
                    jogo = false;
                    print("parabéns você ganhou!");
                }
                else if (pontosIA == 3)
                {
                    jogo = false;
                    print("Mais sorte na próxima!");
                }
            }
            
        }
        


    }


    
}
