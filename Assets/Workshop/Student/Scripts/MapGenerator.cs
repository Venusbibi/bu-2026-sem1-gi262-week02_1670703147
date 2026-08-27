using System;
using UnityEngine;

namespace Workshop.Student
{
    public class MapGenerator : MonoBehaviour
    {
        public int columns = 10;
        public int rows = 10;

        public GameObject[] floorTiles;
        public GameObject[] wallTiles;
        public GameObject[] foodTiles;
        public GameObject player;
        public GameObject Exit;
        public string[,] saveItemMap = new string[3, 3] {
            { " ", "Soda", " "},
            { " ", " ", " "},
            { " ", " ", "Food"},
        };

        

        


        public void Start()
        {
            // 1. random player at the position <0, 0> map
             
            if (player != null)
            {
                Instantiate(player, new Vector2(0, 0), Quaternion.identity);
            }

            // 2. create obstacles

            int midColumn = columns / 2;
            int halfHeight = rows / 2;
            for (int y = 0; y < halfHeight; y++)
            {
                int r = UnityEngine.Random.Range(0, wallTiles.Length);
                Instantiate(wallTiles[r], new Vector2(midColumn, y), Quaternion.identity);
            }


            // 3. create floor

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    if (x == midColumn && y < halfHeight) continue;

                    int r = UnityEngine.Random.Range(0, floorTiles.Length);
                    GameObject tile = Instantiate(floorTiles[0], new Vector2(x, y), Quaternion.identity);
                    tile.name = "Floor" + x + "_" + y;


                }
            }
            // 4. create walls
            for (int y = -1; y < rows + 1; y++)
            {
               for (int x = -1; x < columns + 1; x++)
                {
                    if (x == -1 || x == columns || y == -1 || y == rows)
                    {
                        int r = UnityEngine.Random.Range(0, wallTiles.Length);
                        GameObject tile = Instantiate(wallTiles[r], new Vector2(x, y), Quaternion.identity);
                        tile.name = "Floor" + x + "_" + y;
                    }


                }
            }

            // 5. random foods
            int numberOfFood = UnityEngine.Random.Range(1, 3);
            for (int i = 0; i < numberOfFood; i++)
            {
                           
            int X_Food = UnityEngine.Random.Range(0, columns);
            int Y_Food = UnityEngine.Random.Range(0, rows);
            int r = UnityEngine.Random.Range(0, foodTiles.Length);
            Instantiate(foodTiles[r], new Vector2(X_Food, Y_Food), Quaternion.identity);

            }
            // 6. generate item along with the saveItemMap
            for (int y = 0; y < saveItemMap.GetLength(0); y++)
            {
                for (int X = 0; X < saveItemMap.GetLength(1); X++)
                {
                    string item = saveItemMap[X, y];
                    if (!string.IsNullOrEmpty(item))
                    {
                        foreach (var foodTile in foodTiles)
                        {
                            if (foodTile.name == item)
                            {
                                Instantiate(foodTile, new Vector2(X, y), Quaternion.identity);
                                break;
                            }

                        }
                    }
                }
            }
            // 7. place exit
             Instantiate(Exit, new Vector2(columns - 1, rows - 1), Quaternion.identity);
        }
        
    }

}