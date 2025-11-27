using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Zadanie
{
    public partial class FileCopyForm : Form
    {
        private int totalFilesToCopy;
        private int totalCopiedFiles;
        private object progressLock = new object();
        private CancellationTokenSource cts;

        public FileCopyForm()
        {
            InitializeComponent();
            progressBar.Minimum = 0;
            progressBar.Value = 0;
            button4.Enabled = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    textBoxSource.Text = dlg.SelectedPath;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (var dlg = new FolderBrowserDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    textBoxDestination.Text = dlg.SelectedPath;
                }
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            string sourcePath = textBoxSource.Text;
            string destinationPath = textBoxDestination.Text;

            int maxThreads = (int)numericUpDownThreads.Value;

            if (!Directory.Exists(sourcePath))
            {
                MessageBox.Show("Исходная папка не существует.");
                return;
            }

            if (!Directory.Exists(destinationPath))
            {
                MessageBox.Show("Целевая папка не существует.");
                return;
            }

            totalCopiedFiles = 0;
            progressBar.Value = 0;

            string[] files = Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories);
            totalFilesToCopy = files.Length;
            progressBar.Maximum = totalFilesToCopy;

            if (totalFilesToCopy == 0)
            {
                MessageBox.Show("Нет файлов для копирования.");
                return;
            }

            cts = new CancellationTokenSource();

            button3.Enabled = false;
            button4.Enabled = true;

            try
            {
                await CopyDirectoryAsync(sourcePath, destinationPath, maxThreads, cts.Token);
                MessageBox.Show("Копирование завершено успешно");
            }
            catch (OperationCanceledException)
            {
                MessageBox.Show("Копирование отменено");
            }
            finally
            {
                button3.Enabled = true;
                button4.Enabled = false;
            }
        }

        private async Task CopyDirectoryAsync(string sourceDir, string targetDir, int maxDegreeOfParallelism, CancellationToken token)
        {
            Directory.CreateDirectory(targetDir);

            var dirs = Directory.GetDirectories(sourceDir, "*", SearchOption.AllDirectories);
            foreach (var dir in dirs)
            {
                var relativePath = GetRelativePath(sourceDir, dir);
                Directory.CreateDirectory(Path.Combine(targetDir, relativePath));
            }

            var files = Directory.GetFiles(sourceDir, "*.*", SearchOption.AllDirectories);
            var semaphore = new SemaphoreSlim(maxDegreeOfParallelism);

            var tasks = new List<Task>();

            foreach (var file in files)
            {
                await semaphore.WaitAsync(token);

                string relativePath = GetRelativePath(sourceDir, file);
                string destFilePath = Path.Combine(targetDir, relativePath);

                var task = Task.Run(async () =>
                {
                    try
                    {
                        using (var sourceStream = new FileStream(file, FileMode.Open, FileAccess.Read))
                        using (var destStream = new FileStream(destFilePath, FileMode.Create, FileAccess.Write))
                        {
                            await sourceStream.CopyToAsync(destStream, 81920, token);
                        }
                        lock (progressLock)
                        {
                            totalCopiedFiles++;
                        }
                        UpdateProgress();
                    }
                    catch (OperationCanceledException)
                    {
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                }, token);
                tasks.Add(task);
            }

            await Task.WhenAll(tasks);
        }

        private void UpdateProgress()
        {
            if (progressBar.InvokeRequired)
            {
                progressBar.Invoke(new Action(UpdateProgress));
            }
            else
            {
                progressBar.Value = Math.Min(totalCopiedFiles, totalFilesToCopy);
                labelProgress.Text = $"{totalCopiedFiles} / {totalFilesToCopy} файлов";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            cts?.Cancel();
            button4.Enabled = false;
        }

        public static string GetRelativePath(string basePath, string fullPath)
        {
            Uri baseUri = new Uri(AppendDirectorySeparatorChar(basePath));
            Uri fullUri = new Uri(fullPath);
            Uri relativeUri = baseUri.MakeRelativeUri(fullUri);
            string relativePath = Uri.UnescapeDataString(relativeUri.ToString());
            return relativePath.Replace('/', Path.DirectorySeparatorChar);
        }

        private static string AppendDirectorySeparatorChar(string path)
        {
            if (!path.EndsWith(Path.DirectorySeparatorChar.ToString()))
            {
                return path + Path.DirectorySeparatorChar;
            }
            return path;
        }
    }
}