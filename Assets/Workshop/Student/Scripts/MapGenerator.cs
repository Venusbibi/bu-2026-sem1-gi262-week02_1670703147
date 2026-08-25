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

        public string[,] saveItemMap = new string[3, 3] {
            { " ", "Soda", " "},
            { " ", " ", " "},
            { " ", " ", "Food"},
        };

        // 1. declare Players variable

        // 7. declare Exit variable 


        public void Start()
        {
            // 1. random player at the position <0, 0> map

            // 2. create obstacles

            // 3. create floor

            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    int r = UnityEngine.Random.Range(0, floorTiles.Length);
                    GameObject tile = Instantiate(floorTiles[0], new Vector2(x, y), Quaternion.identity);
                    tile.name = "Floor" + x + "_" + y;


                }
            }
            // 4. create walls
            for (int y = -1; y < rows + 1; y++)
            {
                for (int x = -1; x < columns; x++)
                {
                    if (x == -1 || x == columns || y == -1 || y == rows)
                    {
                        int r = UnityEngine.Random.Range(0, floorTiles.Length);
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
            Instantiate(foodTiles[0], new Vector2(X_Food, Y_Food), Quaternion.identity);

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

        }
    }

}