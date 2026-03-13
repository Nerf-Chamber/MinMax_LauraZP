using System.Collections;
using UnityEngine;
public enum States
{
    CanMove,
    CantMove
}
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public BoxCollider2D collider;
    public GameObject token1, token2;
    public int Size = 3;
    public int[,] Matrix;
    [SerializeField] private States state = States.CanMove;
    public Camera camera;
    void Start()
    {
        Instance = this;
        Matrix = new int[Size, Size];
        Calculs.CalculateDistances(collider, Size);
        for (int i = 0; i < Size; i++)
        {
            for (int j = 0; j < Size; j++)
            {
                Matrix[i, j] = 0; // 0: desocupat, 1: fitxa jugador 1, -1: fitxa IA;
            }
        }
    }
    private void Update()
    {
        if (state == States.CanMove)
        {
            Vector3 m = Input.mousePosition;
            m.z = 10f;
            Vector3 mousepos = camera.ScreenToWorldPoint(m);
            if (Input.GetMouseButtonDown(0))
            {
                if (Calculs.CheckIfValidClick((Vector2)mousepos, Matrix))
                {
                    state = States.CantMove;
                    if(Calculs.EvaluateWin(Matrix)==2)
                        StartCoroutine(WaitingABit());
                }
            }
        }
    }
    private IEnumerator WaitingABit()
    {
        yield return new WaitForSeconds(1f);
        MinMaxMove();
    }

    public void MinMaxMove()
    {
        Node root = new Node(
            parent: null,
            team: -1, // Team IA
            alpha: int.MinValue, // Constant mínima obtenible (no es pot menys infinit)
            beta: int.MaxValue, // Constant màxima obtenible (no es pot més infinit)
            x: -1,
            y: -1,
            matrixNode: (int[,])Matrix.Clone()
        );

        Minimax(root, 0, false);

        int bestX = root.BestChild.X;
        int bestY = root.BestChild.Y;

        DoMove(bestX, bestY, -1);
        state = States.CanMove;
    }

    //public void RandomAI()
    //{
    //    int x;
    //    int y;
    //    do
    //    {
    //        x = Random.Range(0, Size);
    //        y = Random.Range(0, Size);
    //    } while (Matrix[x, y] != 0);
    //    DoMove(x, y, -1);
    //    state = States.CanMove;
    //}

    public void DoMove(int x, int y, int team)
    {
        Matrix[x, y] = team;
        if (team == 1)
            Instantiate(token1, Calculs.CalculatePoint(x, y), Quaternion.identity);
        else
            Instantiate(token2, Calculs.CalculatePoint(x, y), Quaternion.identity);
        int result = Calculs.EvaluateWin(Matrix);
        switch (result)
        {
            case 0:
                Debug.Log("Draw");
                break;
            case 1:
                Debug.Log("You Win");
                break;
            case -1:
                Debug.Log("You Lose");
                break;
            case 2:
                if(state == States.CantMove)
                    state = States.CanMove;
                break;
        }
    }

    public int Minimax(Node node, int treeDepth, bool isMax)
    {
        int result = Calculs.EvaluateWin(node.MatrixNode);

        // Check final de joc
        if (result == 1) return 10 - treeDepth;
        if (result == -1) return treeDepth - 10;
        if (result == 0) return 0; // Empat, continua explorant :D

        if (isMax)
        {
            int maxEval = int.MinValue;

            foreach (Node child in node.GenerateChildren())
            {
                // Mira cada node del següent nivell de profunditat (serà un MIN perquè som a un MAX)
                int childEval = Minimax(child, treeDepth + 1, false);
                if (childEval > maxEval)
                {
                    maxEval = childEval;
                    node.BestChild = child;
                }

                node.Alpha = Mathf.Max(node.Alpha, childEval);
                if (isCondPoda(node))
                {
                    child.Pruned = true;
                    break;
                }
            }

            node.Value = maxEval;
            return maxEval;
        }
        else
        {
            int minEval = int.MaxValue;

            foreach (Node child in node.GenerateChildren())
            {
                // Same, mira cada node del següent nivell de profunditat (serà un MAX perquè som a un MIN)
                int childEval = Minimax(child, treeDepth + 1, true);
                if (childEval < minEval)
                {
                    minEval = childEval;
                    node.BestChild = child;
                }

                node.Beta = Mathf.Min(node.Beta, childEval);
                if (isCondPoda(node))
                {
                    child.Pruned = true;
                    break;
                }
            }

            node.Value = minEval;
            return minEval;
        }
    }

    private bool isCondPoda(Node node) { return node.Beta <= node.Alpha; }
}