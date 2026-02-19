using System.Linq;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
    public List<Vector2> pathToTarget;
    public List<Node> checkedNodes = new List<Node>();
    public List<Node> freeNodes = new List<Node>();
    public List<Node> waitingNodes = new List<Node>();
    public LayerMask solidLayer;
    private Enemy enemy;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
    }

    void Start()
    {
        LoadFreeNodes();
    }

    void LoadFreeNodes()
    {
        freeNodes.Clear();
        for (int x = -6; x <= 22; x++)
        {
            for (int y = -5; y <= 5; y++)
            {
                Vector2 nodePosition = new Vector2(x, y);
                if (!Physics2D.OverlapCircle(nodePosition, 0.1f, solidLayer))
                {
                    Node newNode = new Node(0, nodePosition, Vector2.zero, null);
                    freeNodes.Add(newNode);
                }
            }
        }
    }

    public List<Vector2> GetPath(Vector2 target)
    {
        pathToTarget = new List<Vector2>();
        checkedNodes = new List<Node>();
        waitingNodes = new List<Node>();
        Vector2 startPosition = new Vector2(Mathf.Round(transform.position.x), Mathf.Round(transform.position.y));
        Vector2 targetPosition = new Vector2(Mathf.Round(target.x), Mathf.Round(target.y));
        if (IsNodeOccupied(targetPosition))
        {
            enemy.persecution = false;
            return pathToTarget;
        }
        if (startPosition == targetPosition)
        {
            return pathToTarget;
        }
        Node startNode = new Node(0, startPosition, targetPosition, null);
        checkedNodes.Add(startNode);
        waitingNodes.AddRange(GetNeighbourNodes(startNode));
        while (waitingNodes.Count > 0)
        {
            Node nodeToCheck = waitingNodes.Where(x => x.F == waitingNodes.Min(y => y.F)).FirstOrDefault();
            if (nodeToCheck.positionNode == targetPosition)
            {
                return CalculatePathFromNode(nodeToCheck);
            }
            var walkable = !Physics2D.OverlapCircle(nodeToCheck.positionNode, 0.1f, solidLayer) && !IsNodeOccupied(nodeToCheck.positionNode);
            if (!walkable)
            {
                waitingNodes.Remove(nodeToCheck);
                checkedNodes.Add(nodeToCheck);
            }
            else
            {
                waitingNodes.Remove(nodeToCheck);
                if (!checkedNodes.Any(x => x.positionNode == nodeToCheck.positionNode))
                {
                    checkedNodes.Add(nodeToCheck);
                    waitingNodes.AddRange(GetNeighbourNodes(nodeToCheck));
                }
            }
        }
        return pathToTarget;
    }

    private bool IsNodeOccupied(Vector2 position)
    {
        return Physics2D.OverlapCircle(position, 0.1f, solidLayer);
    }

    public List<Vector2> CalculatePathFromNode(Node node)
    {
        var path = new List<Vector2>();
        Node currentNode = node;
        while (currentNode.previousNode != null)
        {
            path.Add(new Vector2(currentNode.positionNode.x, currentNode.positionNode.y));
            currentNode = currentNode.previousNode;
        }
        return path;
    }

    List<Node> GetNeighbourNodes(Node node)
    {
        var neighbours = new List<Node>();
        neighbours.Add(new Node(node.G + 1, new Vector2(node.positionNode.x - 1, node.positionNode.y), node.positionTarget, node));
        neighbours.Add(new Node(node.G + 1, new Vector2(node.positionNode.x + 1, node.positionNode.y), node.positionTarget, node));
        neighbours.Add(new Node(node.G + 1, new Vector2(node.positionNode.x, node.positionNode.y - 1), node.positionTarget, node));
        neighbours.Add(new Node(node.G + 1, new Vector2(node.positionNode.x, node.positionNode.y + 1), node.positionTarget, node));
        return neighbours;
    }

    void OnDrawGizmos()
    {
        foreach (var item in checkedNodes)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawSphere(new Vector2(item.positionNode.x, item.positionNode.y), 0.1f);
        }
        if (pathToTarget != null)
        {
            foreach (var item in pathToTarget)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(new Vector2(item.x, item.y), 0.2f);
            }
        }
    }
}

public class Node
{
    public Vector2 positionNode, positionTarget;
    public Node previousNode;
    public int F, G, H;
    public Node(int g, Vector2 nodePosition, Vector2 targetPosition, Node nodePrevious)
    {
        positionNode = nodePosition;
        positionTarget = targetPosition;
        previousNode = nodePrevious;
        G = g;
        H = (int)Mathf.Abs(targetPosition.x - positionNode.x) + (int)Mathf.Abs(targetPosition.y - positionNode.y);
        F = G + H;
    }
}