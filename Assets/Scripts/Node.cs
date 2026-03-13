using System.Collections.Generic;
using UnityEngine;

public class Node
{
    public int EValue { get; set; }
    public int Team { get; set; }
    public Node Parent { get; set; }
    public int Alpha { get; set; }
    public int Beta { get; set; }
    public int Value { get; set; }
    public Stack<Node> NodeChildren { get; set; }
    public int[,] MatrixNode { get; set; }
    public Node BestChild { get; set; }
    public int X { get; set; }
    public int Y { get; set; }
    public bool Pruned { get; set; }
    public Node(Node parent, int team, int alpha, int beta, int x, int y, int[,] matrixNode)
    {
        Team = team;
        Parent = parent;
        Alpha = alpha;
        Beta = beta;
        Value = -team * 2;
        NodeChildren = new Stack<Node>();
        MatrixNode = matrixNode;
        X = x;
        Y = y;
        Pruned = false;
        //BuildAuxMatrix(this);
        //DebugMatrix(MatrixNode);
    }

    // No necessari
    public void BuildAuxMatrix(Node node)
    {
        if (node.Parent != null)
        {
            MatrixNode[node.Parent.X, node.Parent.Y] = -node.Parent.Team;
            BuildAuxMatrix(node.Parent);
        }
    }
    public void DebugMatrix(int[,] matrix)
    {
        string text = "";
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                text += matrix[i, j] + " ";
            }
            text += "\n";
        }
        Debug.Log(text);
    }
    public List<Node> GenerateChildren()
    {
        List<Node> children = new List<Node>();

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (MatrixNode[i, j] == 0)
                {
                    int[,] newMatrix = (int[,])MatrixNode.Clone();
                    newMatrix[i, j] = Team;

                    Node child = new Node(
                        parent: this,
                        team: -Team,
                        alpha: Alpha,
                        beta: Beta,
                        x: i,
                        y: j,
                        matrixNode: newMatrix
                    );

                    children.Add(child);
                }
            }
        }
        return children;
    }
}