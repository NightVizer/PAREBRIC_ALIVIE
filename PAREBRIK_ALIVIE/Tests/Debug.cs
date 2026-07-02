using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PAREBRIK_ALIVIE.Tests
{
    internal static class Debug
    {
        public static void TestInfo(ref PictureBox[,] MatrixMap)
        {
            string info = "";
            info += $"      94 | 95| 96| 97| 98| 99| 00| 01| 02| 03| 04| 05| 06| 07\n";
            for (int i = 490; i < 509; i++)
            {
                info += $"{i}:";
                for (int j = 494; j < 508; j++)
                {
                    if (MatrixMap[i, j] == null)
                    {
                        info += $"nu|";
                    }
                    else
                    {
                        //info += $"{MatrixMap[i, j].Name}  {MatrixMap[i, j].Location.X};{MatrixMap[i, j].Location.Y}  ";
                        info += $"on|";
                    }

                }
                info += "\n";
            }
            MessageBox.Show(info);
        }
        public static void GenerateCSVFile(ref double[,] MatrixMapNumbers)
        {
            string fileName = @"MatrixMapNumbers.csv";
            using FileStream fileStream = new FileStream(fileName, FileMode.OpenOrCreate);
            string forExport = "";


            for (int i = 0; i < MatrixMapNumbers.GetLength(0); i++)
            {
                for (int j = 0; j < MatrixMapNumbers.GetLength(1); j++)
                {
                    forExport += 1 + ";";
                }
                forExport += "\n";
            }
            byte[] buffer = Encoding.Default.GetBytes(forExport);
            fileStream.Write(buffer);
            MessageBox.Show("Сохранено в файл");
        }
    }
}
