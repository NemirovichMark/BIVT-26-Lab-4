using System.Runtime.InteropServices;

namespace Lab4
{
    public class Blue
    {
        public void Task1(int[] array)
        {
            int maxind = 0;
            int smax = 0;
            int negind = -1;
            if (array == null || array.Length == 0)
            {
                return;
            }
            for (int i=0; i<array.Length; i++)
            {
                if (array[i] > array[maxind])
                {
                    maxind = i;
                }
            }
            if (maxind != array.Length - 1)
            {
                for (int i = maxind + 1; i < array.Length; i++)
                {
                    smax += array[i];
                }
            }
             
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < 0)
                {
                    negind = i;
                    break;
                }
            }

            if (negind != -1)
            {
                array[negind] = smax;
            }

            return;
        }
        public int[] Task2(int[] array, int P)
        {
            int lastpol = -1;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0)
                {
                    lastpol = i;
                }
            }
            if (lastpol == -1)
            {
                int[] narray = new int[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    narray[i] = array[i];
                }
                return narray;
            }

            int[] newarray = new int[array.Length + 1];

            for (int i =0; i <= lastpol; i++)
            {
                newarray[i] = array[i];
            }

            newarray[lastpol + 1] = P;

            for (int i = lastpol + 1; i < array.Length; i++)
            {
                newarray[i + 1] = array[i];
            }

            return newarray;
        }
        public int[] Task3(int[] array)
        {
            int armin = int.MaxValue;
            int arminind = -1;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] > 0 && array[i] < armin)
                {
                    armin = array[i];
                    arminind = i;
                }
            }


            if (arminind == -1)
            {
                int[] narray = new int[array.Length];
                for (int i = 0; i < array.Length; i++)
                {
                    narray[i] = array[i];
                }
                return narray;
            }

            int[] newarray = new int[array.Length - 1];
            int nind = 0;


            for (int i = 0; i < array.Length; i++)
            {
                if (i == arminind)
                {
                    continue;
                }
                newarray[nind] = array[i];
                nind++;
            }


            return newarray;
        }
        public double[] Task4(double[] array)
        {

            double sum = 0;
            for (int i = 0;i < array.Length;i++)
            {
                sum += array[i];
            }
            double sr = sum / array.Length;


            for (int i = 0; i < array.Length; i++)
            {
                array[i] = array[i] - sr;
            }

            return array;
        }
        public int Task5(int[] A, int[] B)
        {
            int sum = 0;

            if (A.Length != B.Length)
            {
                return 0;
            }

            for (int i = 0; i < A.Length; i++)
            {
                sum += A[i] * B[i];
            }

            return sum;
        }
        public int[] Task6(int[] array)
        {
            double sum = 0;
            int skoka = 0;

            if (array == null || array.Length == 0)
            {
                return new int[0];
            }

            for (int i = 0; i < array.Length; i++)
            {
                sum += array[i];
            }

            double sr = sum / array.Length;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < sr)
                {
                    skoka++;
                }
            }

            if (skoka == 0)
            {
                return new int[0];
            }

            int[] narray = new int[skoka];
            int nind = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < sr)
                {
                    narray[nind] = i;
                    nind++;
                }
            }
            return narray;
        }
        public int Task7(int[] array)
        {
            int count = 0;

            if (array == null || array.Length == 0)
            {
                return 0;
            }

            int incLen = 1;
            int decLen = 1;
            count = 1;

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > array[i - 1])
                {
                    incLen++;
                    decLen = 1;
                }
                else if (array[i] < array[i - 1])
                {
                    decLen++;
                    incLen = 1;
                }
                else
                {
                    incLen++;
                    decLen++;
                }

                if (incLen > count)
                {
                    count = incLen;
                }

                if (decLen > count)
                {
                    count = decLen;
                }
            }

            return count;
        }
        public int[] Task8(int[] array)
        {
            int[] answer = null;

            if (array == null || array.Length == 0)
            {
                return null;
            }

            answer = new int[array.Length * 2];

            for (int i = 0; i < array.Length; i++)
            {
                answer[2 * i] = array[i];
                answer[2 * i + 1] = array[i];
            }

            return answer;
        }
        public double[] Task9(int[] array)
        {
            double[] normalized = null;

            if (array == null || array.Length == 0)
            {
                return null;
            }

            int min = array[0];
            int max = array[0];

            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                {
                    min = array[i];
                }

                if (array[i] > max)
                {
                    max = array[i];
                }
            }

            if (min == max)
            {
                return null;
            }

            normalized = new double[array.Length];

            for (int i = 0; i < array.Length; i++)
            {
                normalized[i] = (double)(array[i] - min) / (max - min);
            }

            return normalized;
        }
        public int Task10(int[] array, int P)
        {
            int index = 0;

            if (array == null || array.Length == 0)
            {
                return 0;
            }

            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - 1 - i; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;
                    }
                }
            }

            index = -1;
            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (array[mid] == P)
                {
                    index = mid;
                    break;
                }
                else if (array[mid] < P)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return index;
        }
        public int[] Task11(int a, int b, int c)
        {
            int[] array = null;

            if (b <= 0)
            {
                return null;
            }

            if (a > c)
            {
                return new int[0];
            }

            int len = (c - a) / b + 1;
            array = new int[len];

            int current = a;
            for (int i = 0; i < len; i++)
            {
                array[i] = current;
                current += b;
            }

            return array;
        }

        public int[] Task12(int[] magazine)
        {
            int[] indexes = null;

            if (magazine == null || magazine.Length == 0)
            {
                return null;
            }

            if (magazine.Length < 3)
            {
                indexes = new int[magazine.Length];
                for (int i = 0; i < magazine.Length; i++)
                {
                    indexes[i] = i;
                }
                return indexes;
            }

            int maxSum = magazine[0] + magazine[1] + magazine[2];
            int bestStart = 0;

            for (int i = 1; i <= magazine.Length - 3; i++)
            {
                int sum = magazine[i] + magazine[i + 1] + magazine[i + 2];
                if (sum > maxSum)
                {
                    maxSum = sum;
                    bestStart = i;
                }
            }

            indexes = new int[] { bestStart, bestStart + 1, bestStart + 2 };

            return indexes;
        }
    }
}
