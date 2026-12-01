using System;
using System.IO;
using System.Linq;

namespace Common
{
    public class DataSetRepo(string sourceFolderNameForYear)
    {
        private const string SOLUTION_SOURCE_FOLDER_NAME = "AdventsOfCode";
        private const string DATASET_SOURCE_DIR_NAME_UC = "DATASETS";

        public string[] ReadDataSet(string dataSetFileName)
        {
            return ReadDataSetFile(SOLUTION_SOURCE_FOLDER_NAME, sourceFolderNameForYear, dataSetFileName);
        }

        public string[] ReadDataSetForDay(int day)
        {
            var dayPrefix = $"Day{day:D2}";
            var solutionRootDir = GetSolutionRootDir(SOLUTION_SOURCE_FOLDER_NAME.ToUpper());
            var projectDir = GetProjectDir(solutionRootDir, sourceFolderNameForYear);
            var dataSetFolder = GetDataSetDirectory(projectDir);

            var exact = dataSetFolder.GetFiles($"{dayPrefix}.txt").FirstOrDefault();
            if (exact != null)
                return ReadFile(exact);

            var match = dataSetFolder.GetFiles($"{dayPrefix}*.txt").FirstOrDefault()
                        ?? throw new FileNotFoundException(
                               $"No dataset for day {day} in {dataSetFolder.FullName}");
            return ReadFile(match);
        }

        private static string[] ReadDataSetFile(string solutionFolderName, string projectFolderNameForYear, string fileName)
        {
            var solutionFolderNameUC = solutionFolderName.ToUpper();

            var solutionRootDir = GetSolutionRootDir(solutionFolderNameUC);
            var projectDir = GetProjectDir(solutionRootDir, projectFolderNameForYear);
            var dataSetFolder = GetDataSetDirectory(projectDir);
            var dataSetFile = GetDataSetFile(dataSetFolder, fileName);
            var fileContent = ReadFile(dataSetFile);
            return fileContent;
        }

        private static DirectoryInfo GetSolutionRootDir(string sourceFolderNameUC)
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);

            while (directory.Parent != null)
            {
                if (directory.Name.ToUpper() == sourceFolderNameUC)
                    return directory;
                directory = directory.Parent;
            }

            throw new Exception("Solution root directory not found");
        }

        private static DirectoryInfo GetProjectDir(DirectoryInfo solutionRootDir, string projectFolderNameForYear)
        {
            try
            {
                var projectFolderNameForYearUC = projectFolderNameForYear.ToUpper();
                return solutionRootDir.GetDirectories().First(d => d.Name.ToUpper() == projectFolderNameForYearUC);
            }
            catch (Exception ex)
            {
                throw new Exception($"Project directory not found at location {solutionRootDir}", ex);
            }
        }

        private static DirectoryInfo GetDataSetDirectory(DirectoryInfo projectDir)
        {
            try
            {
                return projectDir.GetDirectories().First(d => d.Name.ToUpper() == DATASET_SOURCE_DIR_NAME_UC);
            }
            catch (Exception ex)
            {
                throw new Exception($"DataSets folder not found at location {projectDir}", ex);
            }
        }

        private static FileInfo GetDataSetFile(DirectoryInfo dataSetFolder, string fileName)
        {
            try
            {
                var fileNameUC = fileName.ToUpper();
                return dataSetFolder.GetFiles().First(f => f.Name.ToUpper() == fileNameUC);
            }
            catch (Exception ex)
            {
                throw new Exception($"DataSet file '{fileName}' not found at location {dataSetFolder}", ex);
            }
        }

        private static string[] ReadFile(FileInfo file)
        {
            try
            {
                return File.ReadAllLines(file.FullName);
            }
            catch (Exception ex)
            {
                throw new Exception($"DataSet file not found: {file.FullName}", ex);
            }
        }
    }
}
