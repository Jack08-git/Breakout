using UnityEngine;

public class BrickSp : MonoBehaviour
{
    public int row = 6;
    public int column = 4;

    public GameObject brickPrefab;

    public float brickWidth = 1.5f;
    public float brickHeight = 0.5f;

    public float spacingX = 1.0f;
    public float spacingY = 0.3f;

    public float moveUp = 4f;

    public int brickCount = 0;

    void Start()
    {
        CreateBricks();
    }

    //spawns grid of bricks that are changeable in inspector(rows/colums etc)
    void CreateBricks()
    {
        float X = spacingX;
        float Y = spacingY;

        float startX = -((row - 1) * X) / 2f;
        float startY = -((column - 1) * Y) / 2f;

        for (int x = 0; x < row; x++)
        {
            for (int y = 0; y < column; y++)
            {
                Vector3 spawnPosition = new Vector3(
                    transform.position.x + startX + (x * X),
                    transform.position.y + moveUp + startY + (y * Y),
                    transform.position.z
                );

                GameObject brick = Instantiate(brickPrefab, spawnPosition, Quaternion.identity);
                brick.transform.localScale = new Vector3(brickWidth, brickHeight, 1f);
                brickCount++;
            }
        }
                GameManager.instance.SetBrickCount(brickCount);
    }
}