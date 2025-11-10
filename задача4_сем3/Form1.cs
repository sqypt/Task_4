using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ZedGraph;
using задача3;

namespace SortingAlgorithmsAnalyzer
{
    public partial class MainForm : Form
    {
        private Dictionary<string, int[]> testArrays;
        private Dictionary<string, Dictionary<string, int[]>> sortedArrays;
        private Dictionary<string, Dictionary<string, double>> performanceResults;
        private Dictionary<string, Dictionary<string, double>> genericPerformanceResults;

        private readonly Dictionary<string, List<string>> algorithmGroups = new Dictionary<string, List<string>>
        {
            { "Группа 1", new List<string> { "BubbleSort", "InsertionSort", "SelectionSort", "ShakerSort", "GnomeSort" } },
            { "Группа 2", new List<string> { "BitonicSort", "ShellSort", "TreeSort" } },
            { "Группа 3", new List<string> { "CombSort", "HeapSort", "QuickSort", "MergeSort", "RadixSort" } }
        };

        private readonly Dictionary<string, List<string>> genericAlgorithmGroups = new Dictionary<string, List<string>>
        {
            { "Обобщённые", new List<string> { "GenericBubbleSort", "GenericInsertionSort", "GenericSelectionSort", "GenericQuickSort", "GenericMergeSort", "GenericHeapSort" } },
            { "Сравнение всех", new List<string> { "BubbleSort", "QuickSort", "MergeSort", "GenericBubbleSort", "GenericQuickSort", "GenericMergeSort" } }
        };

        private readonly int[] arraySizes = { 100, 500, 1000, 2000, 5000 };
        private readonly Random random = new Random();


        private static Comparison<int> IntComparer = CompareIntegers;
        private static Comparison<double> DoubleComparer = CompareDoubles;
        private static Comparison<string> StringComparer = CompareStrings;
        private static int CompareIntegers(int x, int y)
        {
            return x.CompareTo(y);
        }

        private static int CompareDoubles(double x, double y)
        {
            return x.CompareTo(y);
        }

        private static int CompareStrings(string x, string y)
        {
            return string.Compare(x, y, StringComparison.Ordinal);
        }


        public MainForm()
        {
            InitializeComponent();
            InitializeControls();
        }

        private void InitializeControls()
        {
            cmbTestDataGroup.Items.AddRange(new[] {
                "Случайные числа",
                "Разбитые подмассивы",
                "Частично отсортированные",
                "Специальные случаи",
                "Разные типы данных"
            });

            var allGroups = algorithmGroups.Keys.Concat(genericAlgorithmGroups.Keys).ToArray();
            cmbAlgorithmGroup.Items.AddRange(allGroups);

            cmbTestDataGroup.SelectedIndex = 0;
            cmbAlgorithmGroup.SelectedIndex = 0;
            progressBar.Visible = false;
        }

        #region 

        private Dictionary<string, int[]> GenerateRandomArrays()
        {
            var arrays = new Dictionary<string, int[]>();

            foreach (int size in arraySizes)
            {
                int[] array = new int[size];
                for (int i = 0; i < size; i++)
                {
                    array[i] = random.Next(-1000, 1001);
                }
                arrays[$"Random_{size}"] = array;
            }

            return arrays;
        }

        private Dictionary<string, int[]> GenerateSplitArrays()
        {
            var arrays = new Dictionary<string, int[]>();

            foreach (int size in arraySizes)
            {
                int[] array = new int[size];
                int index = 0;

                while (index < size)
                {
                    int chunkSize = Math.Min(random.Next(1, 101), size - index);
                    int startValue = random.Next(-1000, 1001);

                    for (int i = 0; i < chunkSize; i++)
                    {
                        array[index + i] = startValue + i;
                    }

                    index += chunkSize;
                }

                arrays[$"Split_{size}"] = array;
            }

            return arrays;
        }

        private Dictionary<string, int[]> GeneratePartiallySortedArrays()
        {
            var arrays = new Dictionary<string, int[]>();

            foreach (int size in arraySizes)
            {
                int[] array = new int[size];
                for (int i = 0; i < size; i++)
                {
                    array[i] = i;
                }

                int swapCount = Math.Max(1, size / 100);
                for (int i = 0; i < swapCount; i++)
                {
                    int idx1 = random.Next(size);
                    int idx2 = random.Next(size);
                    (array[idx1], array[idx2]) = (array[idx2], array[idx1]);
                }

                arrays[$"PartialSorted_{size}"] = array;
            }

            return arrays;
        }

        private Dictionary<string, int[]> GenerateSpecialCaseArrays()
        {
            var arrays = new Dictionary<string, int[]>();

            foreach (int size in arraySizes)
            {
                int[] sorted = new int[size];
                for (int i = 0; i < size; i++) sorted[i] = i;
                arrays[$"Sorted_{size}"] = sorted;


                int[] reversed = new int[size];
                for (int i = 0; i < size; i++) reversed[i] = size - i - 1;
                arrays[$"Reversed_{size}"] = reversed;

                int[] fewSwaps = (int[])sorted.Clone();
                for (int i = 0; i < Math.Max(1, size / 100); i++)
                {
                    int idx = random.Next(size);
                    fewSwaps[idx] = random.Next(-1000, 1001);
                }
                arrays[$"FewSwaps_{size}"] = fewSwaps;

                double[] repetitionPercentages = { 0.1, 0.25, 0.5, 0.75, 0.9 };
                foreach (double percentage in repetitionPercentages)
                {
                    int repeatValue = random.Next(-1000, 1001);
                    int repeatCount = (int)(size * percentage);
                    int[] repeatedArray = new int[size];

                    for (int i = 0; i < repeatCount; i++)
                        repeatedArray[i] = repeatValue;
                    for (int i = repeatCount; i < size; i++)
                        repeatedArray[i] = random.Next(-1000, 1001);

                    arrays[$"Repeated_{(int)(percentage * 100)}%_{size}"] = repeatedArray;
                }
            }

            return arrays;
        }

        private Dictionary<string, object> GenerateDifferentTypeArrays()
        {
            var arrays = new Dictionary<string, object>();

            foreach (int size in arraySizes.Take(3))
            {
                int[] intArray = new int[size];
                for (int i = 0; i < size; i++)
                    intArray[i] = random.Next(-1000, 1001);
                arrays[$"Int_{size}"] = intArray;

                double[] doubleArray = new double[size];
                for (int i = 0; i < size; i++)
                    doubleArray[i] = random.NextDouble() * 2000 - 1000;
                arrays[$"Double_{size}"] = doubleArray;

                string[] stringArray = new string[size];
                for (int i = 0; i < size; i++)
                    stringArray[i] = GenerateRandomString();
                arrays[$"String_{size}"] = stringArray;
            }

            return arrays;
        }

        private string GenerateRandomString()
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
            int length = random.Next(5, 10);
            char[] stringChars = new char[length];

            for (int i = 0; i < length; i++)
            {
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            return new string(stringChars);
        }



        #endregion

        #region Обработчики событий

        private void btnGenerateArrays_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedGroup = cmbTestDataGroup.SelectedItem.ToString();
                UpdateStatus($"Генерация тестовых данных: {selectedGroup}");

                if (selectedGroup == "Разные типы данных")
                {
                    var differentTypeArrays = GenerateDifferentTypeArrays();
                    testArrays = differentTypeArrays
                        .Where(kv => kv.Value is int[])
                        .ToDictionary(kv => kv.Key, kv => (int[])kv.Value);
                }
                else
                {
                    switch (selectedGroup)
                    {
                        case "Случайные числа":
                            testArrays = GenerateRandomArrays();
                            break;
                        case "Разбитые подмассивы":
                            testArrays = GenerateSplitArrays();
                            break;
                        case "Частично отсортированные":
                            testArrays = GeneratePartiallySortedArrays();
                            break;
                        case "Специальные случаи":
                            testArrays = GenerateSpecialCaseArrays();
                            break;
                    }
                }

                UpdateStatus($"Сгенерировано {testArrays.Count} тестовых массивов");
                MessageBox.Show($"Сгенерировано {testArrays.Count} тестовых массивов",
                              "Генерация завершена", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации массивов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при генерации массивов");
            }
        }

        private void btnRunTests_Click(object sender, EventArgs e)
        {
            if (testArrays == null || testArrays.Count == 0)
            {
                MessageBox.Show("Сначала сгенерируйте тестовые массивы", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string selectedGroup = cmbAlgorithmGroup.SelectedItem.ToString();

                if (algorithmGroups.ContainsKey(selectedGroup))
                {
                    TestStandardAlgorithms(selectedGroup);
                }
                else if (genericAlgorithmGroups.ContainsKey(selectedGroup))
                {
                    if (selectedGroup == "Сравнение всех")
                    {
                        CompareAllAlgorithms();
                    }
                    else
                    {
                        TestGenericAlgorithms(selectedGroup);
                    }
                }

                DisplayComparisonResults();
                UpdateStatus("Тестирование завершено");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при выполнении тестов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при выполнении тестов");
            }
            finally
            {
                progressBar.Visible = false;
            }
        }

        private void btnSaveResults_Click(object sender, EventArgs e)
        {
            if (testArrays == null)
            {
                MessageBox.Show("Нет данных для сохранения", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var saveDialog = new SaveFileDialog())
                {
                    saveDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    saveDialog.Title = "Сохранить результаты тестирования";
                    saveDialog.FileName = $"sorting_results_{DateTime.Now:yyyyMMdd_HHmmss}.txt";

                    if (saveDialog.ShowDialog() == DialogResult.OK)
                    {
                        SaveResultsToFile(saveDialog.FileName);
                        MessageBox.Show("Результаты успешно сохранены", "Сохранение завершено",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        UpdateStatus("Результаты сохранены в файл");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении результатов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при сохранении результатов");
            }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            cmbAlgorithmGroup.SelectedItem = "Сравнение всех";
            btnRunTests_Click(sender, e);
        }

        #endregion

        #region Методы тестирования

        private void TestStandardAlgorithms(string selectedGroup)
        {
            var algorithms = algorithmGroups[selectedGroup];

            performanceResults = new Dictionary<string, Dictionary<string, double>>();
            sortedArrays = new Dictionary<string, Dictionary<string, int[]>>();

            foreach (var algorithm in algorithms)
            {
                performanceResults[algorithm] = new Dictionary<string, double>();
                sortedArrays[algorithm] = new Dictionary<string, int[]>();
            }

            progressBar.Visible = true;
            progressBar.Maximum = algorithms.Count * testArrays.Count * 20;
            progressBar.Value = 0;

            foreach (var algorithm in algorithms)
            {
                UpdateStatus($"Тестирование стандартного алгоритма: {algorithm}");

                foreach (var testArray in testArrays)
                {
                    double totalTime = 0;

                    for (int i = 0; i < 20; i++)
                    {
                        int[] arrayCopy = (int[])testArray.Value.Clone();
                        var watch = System.Diagnostics.Stopwatch.StartNew();

                        ExecuteSortingAlgorithm(algorithm, arrayCopy);

                        watch.Stop();
                        totalTime += watch.Elapsed.TotalMilliseconds;

                        progressBar.Value++;
                        Application.DoEvents();

                        if (i == 0)
                        {
                            sortedArrays[algorithm][testArray.Key] = arrayCopy;
                        }
                    }

                    performanceResults[algorithm][testArray.Key] = totalTime / 20;
                }
            }
        }

        private void TestGenericAlgorithms(string selectedGroup)
        {
            try
            {
                var algorithms = genericAlgorithmGroups[selectedGroup];

                genericPerformanceResults = new Dictionary<string, Dictionary<string, double>>();
                var differentTypeArrays = GenerateDifferentTypeArrays();

                progressBar.Visible = true;
                progressBar.Maximum = algorithms.Count * differentTypeArrays.Count * 20 * 3;
                progressBar.Value = 0;

                foreach (var algorithm in algorithms)
                {
                    genericPerformanceResults[algorithm] = new Dictionary<string, double>();
                    UpdateStatus($"Тестирование обобщённого алгоритма: {algorithm}");

                    TestGenericAlgorithmOnType(algorithm, "Int",differentTypeArrays, IntComparer);
                    TestGenericAlgorithmOnType(algorithm, "Double", differentTypeArrays, DoubleComparer);
                    TestGenericAlgorithmOnType(algorithm, "String", differentTypeArrays, StringComparer);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при тестировании обобщённых алгоритмов: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("Ошибка при тестировании обобщённых алгоритмов");
            }
        }


        private void TestGenericAlgorithmOnType<T>(string algorithm, string typeName,
            Dictionary<string, object> arrays, Comparison<T> comparer)
        {
            var typeArrays = arrays.Where(kv => kv.Key.StartsWith(typeName)).ToList();

            foreach (var testArray in typeArrays)
            {
                double totalTime = 0;
                T[] array = (T[])testArray.Value;

                for (int i = 0; i < 20; i++)
                {
                    T[] arrayCopy = (T[])array.Clone();
                    var watch = System.Diagnostics.Stopwatch.StartNew();

                    ExecuteGenericSortingAlgorithm(algorithm, arrayCopy, comparer);

                    watch.Stop();
                    totalTime += watch.Elapsed.TotalMilliseconds;

                    progressBar.Value++;
                    Application.DoEvents();
                }

                genericPerformanceResults[algorithm][testArray.Key] = totalTime / 20;
            }
        }



        private void CompareAllAlgorithms()
        {
            performanceResults = new Dictionary<string, Dictionary<string, double>>();
            genericPerformanceResults = new Dictionary<string, Dictionary<string, double>>();

            var standardAlgorithms = new List<string> { "BubbleSort", "QuickSort", "MergeSort" };
            var genericAlgorithm = new List<string> { "GenericBubbleSort", "GenericQuickSort", "GenericMergeSort" };

            progressBar.Visible = true;
            progressBar.Maximum = (standardAlgorithms.Count + genericAlgorithm.Count) * testArrays.Count * 20;
            progressBar.Value = 0;

            foreach (var algorithm in standardAlgorithms)
            {
                performanceResults[algorithm] = new Dictionary<string, double>();
                UpdateStatus($"Тестирование стандартного алгоритма: {algorithm}");
                TestStandardAlgorithm(algorithm);
            }

            foreach (var algorithm in genericAlgorithm)
            {
                genericPerformanceResults[algorithm] = new Dictionary<string, double>();
                UpdateStatus($"Тестирование обобщённого алгоритма: {algorithm}");
                TestGenericAlgorithmOnInt(algorithm);
            }
        }

        private void TestStandardAlgorithm(string algorithm)
        {
            foreach (var testArray in testArrays)
            {
                double totalTime = 0;
                for (int i = 0; i < 20; i++)
                {
                    int[] arrayCopy = (int[])testArray.Value.Clone();
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    ExecuteSortingAlgorithm(algorithm, arrayCopy);
                    watch.Stop();
                    totalTime += watch.Elapsed.TotalMilliseconds;
                    progressBar.Value++;
                    Application.DoEvents();
                }
                performanceResults[algorithm][testArray.Key] = totalTime / 20;
            }
        }

        private void TestGenericAlgorithmOnInt(string algorithm)
        {
            foreach (var testArray in testArrays)
            {
                double totalTime = 0;
                for (int i = 0; i < 20; i++)
                {
                    int[] arrayCopy = (int[])testArray.Value.Clone();
                    var watch = System.Diagnostics.Stopwatch.StartNew();
                    ExecuteGenericSortingAlgorithm(algorithm, arrayCopy, IntComparer);
                    watch.Stop();
                    totalTime += watch.Elapsed.TotalMilliseconds;
                    progressBar.Value++;
                    Application.DoEvents();
                }
                genericPerformanceResults[algorithm][testArray.Key] = totalTime / 20;
            }
        }

        #endregion

        #region Вспомогательные методы для выполнения сортировок

        private void ExecuteSortingAlgorithm(string algorithm, int[] array)
        {
            switch (algorithm)
            {
                case "BubbleSort": BubbleSort.Sort(array); break;
                case "InsertionSort": InsertionSort.Sort(array); break;
                case "SelectionSort": SelectionSort.Sort(array); break;
                case "ShakerSort": ShakerSort.Sort(array); break;
                case "GnomeSort": GnomeSort.Sort(array); break;
                case "QuickSort": QuickSort.Sort(array); break;
                case "MergeSort": MergeSort.Sort(array); break;
                case "HeapSort": HeapSort.Sort(array); break;
                case "CombSort": CombSort.Sort(array); break;
                case "ShellSort": ShellSort.Sort(array); break;
            }
        }

        private void ExecuteGenericSortingAlgorithm<T>(string algorithm, T[] array, Comparison<T> comparison)
        {
            switch (algorithm)
            {
                case "GenericBubbleSort": GenericBubbleSort<T>.Sort(array, comparison); break;
                case "GenericInsertionSort": GenericInsertionSort<T>.Sort(array, comparison); break;
                case "GenericSelectionSort": GenericSelectionSort<T>.Sort(array, comparison); break;
                case "GenericQuickSort": GenericQuickSort<T>.Sort(array, comparison); break;
                case "GenericMergeSort": GenericMergeSort<T>.Sort(array, comparison); break;
                case "GenericHeapSort": GenericHeapSort<T>.Sort(array, comparison); break;
            }
        }

        #endregion

        #region Отображение результатов

        private void DisplayComparisonResults()
        {
            GraphPane pane = zedGraphControl.GraphPane;
            pane.CurveList.Clear();

            if (performanceResults != null && genericPerformanceResults != null)
            {
                DisplayStandardVsGenericComparison(pane);
            }
            else if (performanceResults != null)
            {
                DisplayStandardResults(pane);
            }
            else if (genericPerformanceResults != null)
            {
                DisplayGenericResults(pane);
            }

            zedGraphControl.AxisChange();
            zedGraphControl.Invalidate();
        }

        private void DisplayStandardVsGenericComparison(GraphPane pane)
        {
            pane.Title.Text = "Сравнение стандартных и обобщённых алгоритмов";
            pane.XAxis.Title.Text = "Размер массива";
            pane.YAxis.Title.Text = "Время (мс)";

            var colors = new[] { Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple, Color.Brown };
            int colorIndex = 0;

            foreach (var algorithm in performanceResults.Keys)
            {
                var pointList = CreatePointListForAlgorithm(performanceResults[algorithm]);
                if (pointList.Count > 0)
                {
                    var line = pane.AddCurve(algorithm, pointList, colors[colorIndex % colors.Length], SymbolType.Circle);
                    line.Line.Width = 2f;
                    line.Symbol.Fill = new Fill(Color.White);
                    colorIndex++;
                }
            }
            foreach (var algorithm in genericPerformanceResults.Keys)
            {
                var pointList = CreatePointListForAlgorithm(genericPerformanceResults[algorithm]);
                if (pointList.Count > 0)
                {
                    var line = pane.AddCurve(algorithm, pointList, colors[colorIndex % colors.Length], SymbolType.Diamond);
                    line.Line.Width = 2f;
                    line.Line.Style = System.Drawing.Drawing2D.DashStyle.Dash;
                    line.Symbol.Fill = new Fill(Color.White);
                    colorIndex++;
                }
            }

            pane.Legend.IsVisible = true;
        }

        private PointPairList CreatePointListForAlgorithm(Dictionary<string, double> results)
        {
            var pointList = new PointPairList();

            foreach (var size in arraySizes)
            {
                string key = results.Keys.FirstOrDefault(k => k.EndsWith($"_{size}"));
                if (key != null && results.ContainsKey(key))
                {
                    pointList.Add(size, results[key]);
                }
            }

            return pointList;
        }

        private void DisplayStandardResults(GraphPane pane)
        {
            pane.Title.Text = "Стандартные алгоритмы сортировки";
            pane.XAxis.Title.Text = "Размер массива";
            pane.YAxis.Title.Text = "Время (мс)";

            var algorithms = performanceResults.Keys.ToList();
            var colors = new[] { Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple };

            for (int i = 0; i < algorithms.Count; i++)
            {
                var algorithm = algorithms[i];
                var pointList = CreatePointListForAlgorithm(performanceResults[algorithm]);

                if (pointList.Count > 0)
                {
                    var line = pane.AddCurve(GetAlgorithmDisplayName(algorithm), pointList, colors[i % colors.Length], SymbolType.Circle);
                    line.Line.Width = 2f;
                    line.Symbol.Fill = new Fill(Color.White);
                }
            }

            pane.Legend.IsVisible = true;
        }

        private void DisplayGenericResults(GraphPane pane)
        {
            pane.Title.Text = "Обобщённые алгоритмы на разных типах данных";
            pane.XAxis.Title.Text = "Тестовые наборы";
            pane.YAxis.Title.Text = "Время (мс)";

            var algorithms = genericPerformanceResults.Keys.ToList();
            var colors = new[] { Color.Red, Color.Blue, Color.Green, Color.Orange, Color.Purple };

            var labels = new List<string>();
            var allDataPoints = new Dictionary<string, List<double>>();

            foreach (var algorithm in algorithms)
            {
                foreach (var key in genericPerformanceResults[algorithm].Keys)
                {
                    if (!allDataPoints.ContainsKey(key))
                    {
                        allDataPoints[key] = new List<double>();
                        labels.Add(key);
                    }
                }
            }
            for (int i = 0; i < algorithms.Count; i++)
            {
                var algorithm = algorithms[i];
                var pointList = new PointPairList();

                for (int j = 0; j < labels.Count; j++)
                {
                    string label = labels[j];
                    if (genericPerformanceResults[algorithm].ContainsKey(label))
                    {
                        pointList.Add(j, genericPerformanceResults[algorithm][label]);
                    }
                    else
                    {
                        pointList.Add(j, double.NaN);
                    }
                }

                var line = pane.AddCurve(algorithm, pointList, colors[i % colors.Length], SymbolType.Circle);
                line.Line.Width = 2f;
                line.Symbol.Fill = new Fill(Color.White);
            }
            pane.XAxis.Scale.TextLabels = labels.ToArray();
            pane.XAxis.Type = AxisType.Text;
            pane.XAxis.Scale.Align = AlignP.Inside;
            pane.Legend.IsVisible = true;
        }

        private string GetAlgorithmDisplayName(string algorithm)
        {
            var displayNames = new Dictionary<string, string>
            {
                { "BubbleSort", "Пузырьковая" },
                { "InsertionSort", "Вставками" },
                { "SelectionSort", "Выбором" },
                { "ShakerSort", "Шейкерная" },
                { "GnomeSort", "Гномья" },
                { "QuickSort", "Быстрая" },
                { "MergeSort", "Слиянием" },
                { "HeapSort", "Пирамидальная" },
                { "CombSort", "Расческой" },
                { "ShellSort", "Шелла" },
                { "GenericBubbleSort", "Обобщ. пузырьковая" },
                { "GenericInsertionSort", "Обобщ. вставками" },
                { "GenericSelectionSort", "Обобщ. выбором" },
                { "GenericQuickSort", "Обобщ. быстрая" },
                { "GenericMergeSort", "Обобщ. слиянием" },
                { "GenericHeapSort", "Обобщ. пирамидальная" }
            };

            return displayNames.ContainsKey(algorithm) ? displayNames[algorithm] : algorithm;
        }

        #endregion

        #region Вспомогательные методы

        private void UpdateStatus(string message)
        {
            toolStripStatusLabel.Text = message;
            statusStrip.Update();
            Application.DoEvents();
        }

        private void SaveResultsToFile(string filePath)
        {
            using (var writer = new StreamWriter(filePath))
            {
                writer.WriteLine("=== РЕЗУЛЬТАТЫ ТЕСТИРОВАНИЯ АЛГОРИТМОВ СОРТИРОВКИ ===");
                writer.WriteLine($"Дата: {DateTime.Now}");
                writer.WriteLine($"Группа тестовых данных: {cmbTestDataGroup.SelectedItem}");
                writer.WriteLine($"Группа алгоритмов: {cmbAlgorithmGroup.SelectedItem}");
                writer.WriteLine();

                if (performanceResults != null)
                {
                    writer.WriteLine("=== СТАНДАРТНЫЕ АЛГОРИТМЫ ===");
                    foreach (var algorithm in performanceResults.Keys)
                    {
                        writer.WriteLine($"\n--- {algorithm} ---");
                        foreach (var result in performanceResults[algorithm])
                        {
                            writer.WriteLine($"{result.Key}: {result.Value:F4} мс");
                        }
                    }
                }

                if (genericPerformanceResults != null)
                {
                    writer.WriteLine("\n=== ОБОБЩЁННЫЕ АЛГОРИТМЫ ===");
                    foreach (var algorithm in genericPerformanceResults.Keys)
                    {
                        writer.WriteLine($"\n--- {algorithm} ---");
                        foreach (var result in genericPerformanceResults[algorithm])
                        {
                            writer.WriteLine($"{result.Key}: {result.Value:F4} мс");
                        }
                    }
                }
                writer.WriteLine("\n=== АНАЛИЗ ЭФФЕКТИВНОСТИ ===");
                if (performanceResults != null && genericPerformanceResults != null)
                {
                    writer.WriteLine("Сравнение стандартных и обобщённых версий:");
                    foreach (var stdAlg in performanceResults.Keys)
                    {
                        var genericAlg = "Generic" + stdAlg;
                        if (genericPerformanceResults.ContainsKey(genericAlg))
                        {
                            double stdTime = performanceResults[stdAlg].Values.Average();
                            double genTime = genericPerformanceResults[genericAlg].Values.Average();
                            double difference = genTime - stdTime;
                            double percentage = (difference / stdTime) * 100;

                            writer.WriteLine($"{stdAlg}: стандартная {stdTime:F4} мс, обобщённая {genTime:F4} мс, разница: {difference:+0.00;-0.00} мс ({percentage:+0.0;-0.0}%)");
                        }
                    }
                }
            }
        }

        private bool IsArraySorted(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < array[i - 1])
                    return false;
            }
            return true;
        }

        #endregion
    }
}