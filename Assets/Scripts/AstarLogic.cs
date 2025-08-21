using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class AStarLogic : MonoBehaviour
{
    [SerializeField] AstarNode[,] _nodes;
    [SerializeField] AstarNode _start;
    [SerializeField] AstarNode _end;
    [SerializeField] AstarNode _currentNode;

    [SerializeField] List<AstarNode> _openList = new List<AstarNode>();
    [SerializeField] List<AstarNode> _closeList = new List<AstarNode>();

    [SerializeField] Vector2Int _testStartPosition;
    [SerializeField] Vector2Int _testEndPosition;

    [SerializeField] int _xSize;
    [SerializeField] int _ySize;
    [SerializeField] int _cnt;

    [SerializeField] GameObject _boxPrefab;

    [SerializeField] Material _startMat;
    [SerializeField] Material _endMat;
    [SerializeField] Material _nodeMat;
    [SerializeField] Material _blockMat;

    private void Start()
    {
        CreateNode(_xSize, _ySize);
        SetTargetPosition(_testStartPosition, _testEndPosition);
        StartCoroutine(PathFinding());
    }

    private void Update()
    {
        if (GameObject.FindGameObjectsWithTag("Start") != null)
        {
            GameObject.FindGameObjectWithTag("Start").gameObject.GetComponent<Renderer>().material = _startMat;
        }
        if (GameObject.FindGameObjectsWithTag("End") != null)
        {
            GameObject.FindGameObjectWithTag("End").gameObject.GetComponent<Renderer>().material = _endMat;
        }
    }

    public void CreateNode(int xSize, int ySize)
    {
        _nodes = new AstarNode[xSize, ySize];

        for (int x = 0; x < xSize; x++)
        {
            for (int y = 0; y < ySize; y++)
            {
                int rnd = Random.Range(0, 100);
                bool blocked;

                if (rnd < 20)
                {
                    blocked = true;
                    Debug.Log("블록생성!!!");
                }
                else
                {
                    blocked = false;
                }

                _nodes[x, y] = new AstarNode(blocked, x, y);

                Debug.Log(string.Format("nodes[{0},{1}]", x, y));
                Debug.Log(" :::: " + blocked);
                Debug.Log(string.Format("nodes[{0},{1}]", x, y) + _nodes[x, y].IsWall);
                GameObject obj = Instantiate(_boxPrefab);

                if (_nodes[x, y].IsWall)
                {
                    obj.GetComponent<Renderer>().material = _blockMat;
                    Debug.Log("Here!!!");
                }

                obj.transform.position = new Vector3(x, 0, y);
                obj.name = string.Format("[{0},{1}]", x, y);
            }
        }
    }

    void SetTargetPosition(Vector2Int startPos, Vector2Int endPos)
    {
        _start = _nodes[startPos.x, startPos.y];
        _end = _nodes[endPos.x, endPos.y];
        ChangeTag();
    }

    void ChangeTag()
    {
        if (GameObject.Find(string.Format("[{0},{1}]", _testStartPosition.x, _testStartPosition.y)) != null)
        {
            GameObject.Find(string.Format("[{0},{1}]", _testStartPosition.x, _testStartPosition.y)).tag = "Start";
        }
        if (GameObject.Find(string.Format("[{0},{1}]", _testEndPosition.x, _testEndPosition.y)) != null)
        {
            GameObject.Find(string.Format("[{0},{1}]", _testEndPosition.x, _testEndPosition.y)).tag = "End";
        }
    }

    IEnumerator PathFinding()
    {
        _openList.Clear();
        _closeList.Clear();

        _openList.Add(_start);
        Debug.Log("_openList.Count :::: " + _openList.Count);

        while (_openList.Count > 0)
        {
            _currentNode = _openList[0];

            for(int i=0; i< _openList.Count; i++)
            {
                if (_openList[i].f < _currentNode.f && _openList[i].H < _currentNode.H)
                {
                    _currentNode = _openList[i];
                }
            }

            _openList.Remove(_currentNode);
            _closeList.Add(_currentNode);

            if (_currentNode == _end)
            {
                Debug.Log("목적지에 도착!");
                break;
            }

            OpenListAdd(_currentNode.X, _currentNode.Y + 1);
            OpenListAdd(_currentNode.X + 1, _currentNode.Y);
            OpenListAdd(_currentNode.X, _currentNode.Y - 1);
            OpenListAdd(_currentNode.X - 1, _currentNode.Y);
            _cnt++;
            GameObject.Find(string.Format("[{0},{1}]", _currentNode.X, _currentNode.Y)).GetComponent<Renderer>().material = _nodeMat;

            yield return new WaitForSeconds(0.1f);
        }
    }

    void OpenListAdd(int checkX, int checkY)
    {
        if (checkX < 0 || checkX >= _nodes.GetLength(0) || checkY < 0 || checkY >= _nodes.GetLength(1)) return;

        if (_closeList.Contains(_nodes[checkX, checkY])) return;

        if(_nodes[checkX, checkY].IsWall) return;

        AstarNode neighborNode = _nodes[checkX, checkY];
        int moveCost = _currentNode.G + (_currentNode.X - checkY == 0 || _currentNode.Y - checkY == 0 ? 10 : 14);

        if(moveCost< neighborNode.G || !_openList.Contains(neighborNode))
        {
            neighborNode.G = moveCost;
            neighborNode.H = (Mathf.Abs(neighborNode.X - _end.X) + Mathf.Abs(neighborNode.Y - _end.Y)) * 10;
            neighborNode.ParentNode = _currentNode;
            
            _openList.Add(neighborNode);
        }
    }
}
