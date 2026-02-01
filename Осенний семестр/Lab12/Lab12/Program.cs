using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace FileSystemLab
{
    
    public class NAILog
    {
        private readonly string _logFilePath = "nailogfile.txt";

        public void WriteLog(string action, string details)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(_logFilePath, true, Encoding.UTF8))
                {
                    string logEntry = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {action} | {details}";
                    sw.WriteLine(logEntry);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка записи в лог: {ex.Message}");
            }
        }

        public void ReadAllLogs()
        {
            try
            {
                if (!File.Exists(_logFilePath))
                {
                    Console.WriteLine("Лог-файл не существует.");
                    return;
                }

                using (StreamReader sr = new StreamReader(_logFilePath, Encoding.UTF8))
                {
                    Console.WriteLine("\n=== Содержимое лог-файла ===");
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        Console.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка чтения лога: {ex.Message}");
            }
        }

        public void SearchLogs(string keyword)
        {
            try
            {
                if (!File.Exists(_logFilePath))
                {
                    Console.WriteLine("Лог-файл не существует.");
                    return;
                }

                using (StreamReader sr = new StreamReader(_logFilePath, Encoding.UTF8))
                {
                    Console.WriteLine($"\nПоиск по ключевому слову: {keyword} ");
                    string line;
                    int count = 0;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.ToLower().Contains(keyword.ToLower()))
                        {
                            Console.WriteLine(line);
                            count++;
                        }
                    }
                    Console.WriteLine($"Найдено записей: {count}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска: {ex.Message}");
            }
        }

        public void SearchLogsByDate(DateTime date)
        {
            try
            {
                if (!File.Exists(_logFilePath))
                {
                    Console.WriteLine("Лог-файл не существует.");
                    return;
                }

                string dateStr = date.ToString("yyyy-MM-dd");
                using (StreamReader sr = new StreamReader(_logFilePath, Encoding.UTF8))
                {
                    Console.WriteLine($"\nЗаписи за {dateStr} ");
                    string line;
                    int count = 0;
                    while ((line = sr.ReadLine()) != null)
                    {
                        if (line.Contains(dateStr))
                        {
                            Console.WriteLine(line);
                            count++;
                        }
                    }
                    Console.WriteLine($"Найдено записей: {count}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка поиска по дате: {ex.Message}");
            }
        }

        public int CountLogs()
        {
            try
            {
                if (!File.Exists(_logFilePath))
                    return 0;

                return File.ReadAllLines(_logFilePath).Length;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка подсчета: {ex.Message}");
                return 0;
            }
        }

        public void DeleteOldLogs()
        {
            try
            {
                if (!File.Exists(_logFilePath))
                {
                    Console.WriteLine("Лог-файл не существует.");
                    return;
                }

                string currentHour = DateTime.Now.ToString("yyyy-MM-dd HH");
                var allLines = File.ReadAllLines(_logFilePath);
                var filteredLines = allLines.Where(line => line.Contains(currentHour)).ToArray();

                File.WriteAllLines(_logFilePath, filteredLines, Encoding.UTF8);
                Console.WriteLine($"Оставлено записей за текущий час: {filteredLines.Length}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка удаления старых записей: {ex.Message}");
            }
        }
    }

    public class NAIDiskInfo
    {
        private NAILog _log;

        public NAIDiskInfo(NAILog log)
        {
            _log = log;
        }

        public void ShowAllDrivesInfo()
        {
            try
            {
                Console.WriteLine("\n=== Информация о дисках ===");
                DriveInfo[] drives = DriveInfo.GetDrives();

                foreach (DriveInfo drive in drives)
                {
                    if (drive.IsReady)
                    {
                        Console.WriteLine($"\nДиск: {drive.Name}");
                        Console.WriteLine($"  Тип: {drive.DriveType}");
                        Console.WriteLine($"  Файловая система: {drive.DriveFormat}");
                        Console.WriteLine($"  Метка тома: {drive.VolumeLabel}");
                        Console.WriteLine($"  Общий объем: {drive.TotalSize / (1024 * 1024 * 1024)} ГБ");
                        Console.WriteLine($"  Доступно: {drive.AvailableFreeSpace / (1024 * 1024 * 1024)} ГБ");
                        Console.WriteLine($"  Свободно: {drive.TotalFreeSpace / (1024 * 1024 * 1024)} ГБ");

                        _log.WriteLog("DISK_INFO", $"Просмотр информации о диске {drive.Name}");
                    }
                    else
                    {
                        Console.WriteLine($"\nДиск {drive.Name} не готов");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения информации о дисках: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка при получении информации о дисках: {ex.Message}");
            }
        }

        public void ShowFreeSpace(string driveName)
        {
            try
            {
                DriveInfo drive = new DriveInfo(driveName);
                if (drive.IsReady)
                {
                    Console.WriteLine($"\nСвободное место на диске {driveName}: {drive.AvailableFreeSpace / (1024 * 1024 * 1024)} ГБ");
                    _log.WriteLog("FREE_SPACE", $"Проверка свободного места на {driveName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    
    public class NAIFileInfo
    {
        private NAILog _log;

        public NAIFileInfo(NAILog log)
        {
            _log = log;
        }

        public void ShowFileInfo(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"Файл {filePath} не существует.");
                    return;
                }

                FileInfo fileInfo = new FileInfo(filePath);

                Console.WriteLine($"\n=== Информация о файле ===");
                Console.WriteLine($"Полный путь: {fileInfo.FullName}");
                Console.WriteLine($"Имя файла: {fileInfo.Name}");
                Console.WriteLine($"Расширение: {fileInfo.Extension}");
                Console.WriteLine($"Размер: {fileInfo.Length} байт ({fileInfo.Length / 1024.0:F2} КБ)");
                Console.WriteLine($"Дата создания: {fileInfo.CreationTime}");
                Console.WriteLine($"Дата изменения: {fileInfo.LastWriteTime}");
                Console.WriteLine($"Атрибуты: {fileInfo.Attributes}");

                _log.WriteLog("FILE_INFO", $"Просмотр информации о файле: {filePath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения информации о файле: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка при получении информации о файле: {ex.Message}");
            }
        }
    }

    
    public class NAIDirInfo
    {
        private NAILog _log;

        public NAIDirInfo(NAILog log)
        {
            _log = log;
        }

        public void ShowDirectoryInfo(string dirPath)
        {
            try
            {
                if (!Directory.Exists(dirPath))
                {
                    Console.WriteLine($"Директория {dirPath} не существует.");
                    return;
                }

                DirectoryInfo dirInfo = new DirectoryInfo(dirPath);

                Console.WriteLine($"\n=== Информация о директории ===");
                Console.WriteLine($"Полный путь: {dirInfo.FullName}");
                Console.WriteLine($"Имя: {dirInfo.Name}");
                Console.WriteLine($"Время создания: {dirInfo.CreationTime}");
                Console.WriteLine($"Количество файлов: {dirInfo.GetFiles().Length}");
                Console.WriteLine($"Количество поддиректорий: {dirInfo.GetDirectories().Length}");

                if (dirInfo.Parent != null)
                {
                    Console.WriteLine($"Родительская директория: {dirInfo.Parent.FullName}");
                    Console.WriteLine("\nСписок родительских директорий:");
                    DirectoryInfo parent = dirInfo.Parent;
                    while (parent != null)
                    {
                        Console.WriteLine($"  - {parent.FullName}");
                        parent = parent.Parent;
                    }
                }

                _log.WriteLog("DIR_INFO", $"Просмотр информации о директории: {dirPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка получения информации о директории: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка при получении информации о директории: {ex.Message}");
            }
        }
    }

    
    public class NAIFileManager
    {
        private NAILog _log;

        public NAIFileManager(NAILog log)
        {
            _log = log;
        }

        
        public void InspectDrive(string drivePath)
        {
            try
            {
                string inspectDir = Path.Combine(Directory.GetCurrentDirectory(), "NAIInspect");

                if (!Directory.Exists(inspectDir))
                {
                    Directory.CreateDirectory(inspectDir);
                    _log.WriteLog("CREATE_DIR", $"Создана директория: {inspectDir}");
                }

                string infoFile = Path.Combine(inspectDir, "naidirinfo.txt");

                using (StreamWriter sw = new StreamWriter(infoFile, false, Encoding.UTF8))
                {
                    sw.WriteLine($"Информация о диске: {drivePath}");
                    sw.WriteLine($"Дата создания отчета: {DateTime.Now}");
                    sw.WriteLine("\nФайлы и папки \n");

                    if (Directory.Exists(drivePath))
                    {
                        string[] entries = Directory.GetFileSystemEntries(drivePath);
                        foreach (string entry in entries)
                        {
                            sw.WriteLine(entry);
                        }
                    }
                }

                _log.WriteLog("CREATE_FILE", $"Создан файл: {infoFile}");

               
                string copyFile = Path.Combine(inspectDir, "naidirinfo_copy.txt");
                File.Copy(infoFile, copyFile, true);
                _log.WriteLog("COPY_FILE", $"Создана копия: {copyFile}");

                string renamedFile = Path.Combine(inspectDir, "naidirinfo_renamed.txt");
                if (File.Exists(renamedFile))
                {
                    File.Delete(renamedFile);
                }
                File.Move(copyFile, renamedFile);
                _log.WriteLog("RENAME_FILE", $"Файл переименован в: {renamedFile}");

                
                File.Delete(infoFile);
                _log.WriteLog("DELETE_FILE", $"Удален файл: {infoFile}");

                Console.WriteLine($"\nОперация завершена. Результаты в {inspectDir}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка в InspectDrive: {ex.Message}");
            }
        }

        
        public void CopyFilesByExtension(string sourceDir, string extension)
        {
            try
            {
                string filesDir = Path.Combine(Directory.GetCurrentDirectory(), "NAIFiles");

                if (!Directory.Exists(filesDir))
                {
                    Directory.CreateDirectory(filesDir);
                    _log.WriteLog("CREATE_DIR", $"Создана директория: {filesDir}");
                }

                if (!Directory.Exists(sourceDir))
                {
                    Console.WriteLine($"Директория {sourceDir} не существует.");
                    return;
                }

                string[] files = Directory.GetFiles(sourceDir, $"*.{extension}", SearchOption.AllDirectories);

                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);
                    string destFile = Path.Combine(filesDir, fileName);
                    File.Copy(file, destFile, true);
                    _log.WriteLog("COPY_FILE", $"Скопирован файл: {file} -> {destFile}");
                }

                Console.WriteLine($"Скопировано файлов: {files.Length}");

                
                string inspectDir = Path.Combine(Directory.GetCurrentDirectory(), "NAIInspect");
                if (!Directory.Exists(inspectDir))
                {
                    Directory.CreateDirectory(inspectDir);
                }

                string newFilesDir = Path.Combine(inspectDir, "NAIFiles");
                if (Directory.Exists(newFilesDir))
                {
                    Directory.Delete(newFilesDir, true);
                }

                Directory.Move(filesDir, newFilesDir);
                _log.WriteLog("MOVE_DIR", $"Директория перемещена: {filesDir} -> {newFilesDir}");

                Console.WriteLine($"Директория NAIFiles перемещена в NAIInspect");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка в CopyFilesByExtension: {ex.Message}");
            }
        }

        
        public void ArchiveDirectory(string sourceDir, string archiveName)
        {
            try
            {
                if (!Directory.Exists(sourceDir))
                {
                    Console.WriteLine($"Директория {sourceDir} не существует.");
                    return;
                }

                string archivePath = Path.Combine(Directory.GetCurrentDirectory(), $"{archiveName}.zip");

                if (File.Exists(archivePath))
                {
                    File.Delete(archivePath);
                }

                ZipFile.CreateFromDirectory(sourceDir, archivePath);
                _log.WriteLog("CREATE_ARCHIVE", $"Создан архив: {archivePath}");
                Console.WriteLine($"Архив создан: {archivePath}");
                
                string extractDir = Path.Combine(Directory.GetCurrentDirectory(), $"{archiveName}_extracted");

                if (Directory.Exists(extractDir))
                {
                    Directory.Delete(extractDir, true);
                }

                ZipFile.ExtractToDirectory(archivePath, extractDir);
                _log.WriteLog("EXTRACT_ARCHIVE", $"Архив разархивирован в: {extractDir}");
                Console.WriteLine($"Архив разархивирован в: {extractDir}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                _log.WriteLog("ERROR", $"Ошибка в ArchiveDirectory: {ex.Message}");
            }
        }
    }

    
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            NAILog log = new NAILog();

            try
            {
                
                NAIDiskInfo diskInfo = new NAIDiskInfo(log);
                diskInfo.ShowAllDrivesInfo();


                
                NAIFileInfo fileInfo = new NAIFileInfo(log);


                string testFile = "test_file.txt";
                File.WriteAllText(testFile, "Рандомный текст");
                fileInfo.ShowFileInfo(testFile);


                Console.WriteLine("\nЗАДАНИЕ 4: Информация о директории ");
                NAIDirInfo dirInfo = new NAIDirInfo(log);
                dirInfo.ShowDirectoryInfo(Directory.GetCurrentDirectory());


                Console.WriteLine("\nЗАДАНИЕ 5: Менеджер файлов ");
                NAIFileManager fileManager = new NAIFileManager(log);


                Console.WriteLine("\n5a. Создание NAIInspect и файла информации:");
                fileManager.InspectDrive(Directory.GetCurrentDirectory());


                Console.WriteLine("\n5b. Копирование файлов с расширением .txt:");
                fileManager.CopyFilesByExtension(Directory.GetCurrentDirectory(), "txt");


                Console.WriteLine("\n5c. Создание архива:");
                string filesDir = Path.Combine(Directory.GetCurrentDirectory(), "NAIInspect", "NAIFiles");
                if (Directory.Exists(filesDir))
                {
                    fileManager.ArchiveDirectory(filesDir, "NAIFilesArchive");
                }

                
                Console.WriteLine("\nЗАДАНИЕ 6: Работа с логами ");

                Console.WriteLine("\nВсе логи:");
                log.ReadAllLogs();

                Console.WriteLine($"\nОбщее количество записей: {log.CountLogs()}");

                Console.WriteLine("\nПоиск по ключевому слову 'FILE':");
                log.SearchLogs("FILE");

                Console.WriteLine("\nЗаписи за сегодня:");
                log.SearchLogsByDate(DateTime.Now);

                Console.WriteLine("\nУдаление старых записей (оставить только за текущий час):");
                log.DeleteOldLogs();

             
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОБЩАЯ ОШИБКА: {ex.Message}");
                log.WriteLog("CRITICAL_ERROR", ex.Message);
            }

        }
    }
}