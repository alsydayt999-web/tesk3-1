
//            //public static void Numbers(int n1, int n2)
//            {
//                Console.WriteLine(n1 + n2);
//            }

//            // 
//            // 2. 

//            public static void Numbers(int n)
//            {
//                for (int i = 1; i <= n; i++)
//                {
//                    Console.Write(i + " ");
//                }
//                Console.WriteLine();
//            }

//            // 
//            //q3:
//            // 
//            public static void Swap(ref int x, ref int y)
//            {
//                int temp = x;
//                x = y;
//                y = temp;
//            }

//            // 
//            // 4. 
//            // 
//            public static void MinMax(int[] arr, out int min, out int max)
//            {
//                min = arr[0];
//                max = arr[0];
//                foreach (int num in arr)
//                {
//                    if (num < min) min = num;
//                    if (num > max) max = num;
//                }
//            }

//            // 
//            q5:
//            // 
//            public static bool num3(int number)
//            {
//                if (number <= 1) return false;
//                for (int i = 2; i * i <= number; i++)
//                {
//                    if (number % i == 0) return false;
//                }
//                return true;
//            }

//            // 
//            // 6.
//            //
//            public static long numbernum(int n)
//            {
//                long result = 1;
//                for (int i = 1; i <= n; i++)
//                {
//                    result *= i;
//                }
//                return result;
//            }

//            // 
//            // 7. 
//            // 
//            public static int Sum(int number)
//            {
//                int sum = 0;
//                while (number > 0)
//                {
//                    sum += number % 10;
//                    number /= 10;
//                }
//                return sum;
//            }

//            // 
//            // 8. 
//            // 
//            public static string  number(string input)
//            {
//                string cleaned = input.Trim('0');
//                int left = 0;
//                int right = cleaned.Length - 1;

//                while (left < right)
//                {
//                    if (cleaned[left] != cleaned[right])
//                    {
//                        return "NO";
//                    }
//                    left++;
//                    right--;
//                }
//                return "YES";
//            }


//            // 9.

//            public static void num2()
//            {


//                string input = Console.ReadLine(); 
//                string[] parts = input.Split(' ');

//                List<int> nonZeroes = new List<int>();
//                int zeroCount = 0;

//                foreach (string s in parts)
//                {
//                    int num = int.Parse(s);
//                    if (num != 0) nonZeroes.Add(num);
//                    else zeroCount++;
//                }

//                foreach (int num in nonZeroes) Console.Write(num + " ");
//                for (int i = 0; i < zeroCount; i++) Console.Write("0 ");
//                Console.WriteLine();
//            }

//            q10:
//            public static void Matrix(int N, int[,] matrix, int x, int y)
//            {

//                for (int j = 0; j < N; j++)
//                {
//                    int temp = matrix[x, j];
//                    matrix[x, j] = matrix[y, j];
//                    matrix[y, j] = temp;
//                }


//                for (int i = 0; i < N; i++)
//                {
//                    int temp = matrix[i, x];
//                    matrix[i, x] = matrix[i, y];
//                    matrix[i, y] = temp;
//                }


//                for (int i = 0; i < N; i++)
//                {
//                    for (int j = 0; j < N; j++)
//                    {
//                        Console.Write(matrix[i, j] + "\t");
//                    }
//                    Console.WriteLine();
//                }
//            }

//        q11:
//            public static void HarryPotterSpell(string binaryCode)
//            {

//                if (binaryCode[binaryCode.Length - 1] == '0')
//                {
//                    Console.WriteLine("add");
//                }
//                else
//                {
//                    Console.WriteLine("enent");
//                }
//            }
//        }
//    }
//    }
//}
