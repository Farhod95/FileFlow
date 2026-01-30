namespace FileFlow
{
    public class FileService
    {
        private readonly Dictionary<string, string> _fileGroups = new Dictionary<string, string>
        {
            // Images
            { ".jpg", "Images" }, { ".jpeg", "Images" }, { ".png", "Images" },
            { ".gif", "Images" }, { ".svg", "Images" },
            
            // Documents
            { ".pdf", "Documents" }, { ".docx", "Documents" }, { ".xlsx", "Documents" },
            { ".txt", "Documents" }, { ".pptx", "Documents" },
            
            // Videos
            { ".mp4", "Videos" }, { ".mkv", "Videos" }, { ".mov", "Videos" }, { ".avi", "Videos" },
            
            // Archives
            { ".zip", "Archives" }, { ".rar", "Archives" }, { ".7z", "Archives" }, { ".tar", "Archives" },
            
            // Apps
            { ".exe", "Apps" }, { ".msi", "Apps" }, { ".apk", "Apps" }
        };
        List<string> fayllarListi = new List<string>();

        public string Manzil()
        {
            Console.Write("\n[!] Ishlashimiz kutilayotgan papka manzilini kiriting:");
            return Console.ReadLine();
        }
        public void FileTartiblash(string path)
        {
            // berilgan manzilda papka haqiqatda borligini tekshiradi
            if (!Directory.Exists(path))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n[XATO] Ko'rsatilgan manzil mavjud emas!");
                Console.ResetColor();
                return;
            }

            // Manzil togri bolsa, undagi barcha fayllarni toliq manzili bilan lisga oladi
            var papkaFayllariList = Directory.GetFiles(path).ToList();
            Console.WriteLine("\n[*] Jarayon boshlandi...");

            // Listdagi har bir qiymatni tekshirib chiqiladi
            foreach (var filePath in papkaFayllariList)
            {
                // manzilni faqat nuqta va kengaytma nomi bilan oladi ( .jpg)
                string extension = Path.GetExtension(filePath).ToLower();
                string folderName;


                // Agar extension _fileGroups ichidan topilsa out borligi uchun folderName ga qiymat avtomatik otadi va TryGetValue true qaytaradi , shunda if ichiga kirmaydi
                // Agar extension topilmasa TryGetValue false qaytaradi va if ichiga kirib folderName = "Others"; boladi
                if (!_fileGroups.TryGetValue(extension, out folderName))
                {
                    folderName = "Others";
                }

                // berilgan manzil va papka nomi ( folderName) birlashtriladi
                string targetFolder = Path.Combine(path, folderName);

                try
                {
                    // agar papka yoq bolsa yangi papka yaratiladi
                    if (!Directory.Exists(targetFolder))
                    {
                        Directory.CreateDirectory(targetFolder);
                    }

                    //Berilgan manzildagi faylning nomi va kengaytmasini olinyabdi M: rasm.jpg
                    string fileName = Path.GetFileName(filePath);

                    // Oxirgi toliq manzil olinadi
                    string oxirgiToliqMazil = Path.Combine(targetFolder, fileName);



                    // Faylni ko'chirish (Agar u yerda shunday nomli fayl bo'lsa xato bermasligi uchun tekshirish mumkin)
                    if (!File.Exists(oxirgiToliqMazil))
                    {
                        File.Move(filePath, oxirgiToliqMazil);
                        // Console.WriteLine($"[OK] {fileName} -> {folderName}");
                        fayllarListi.Add($"[OK] {fileName} -> {folderName}");
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        Console.WriteLine($"  [!] {fileName} allaqachon mavjud.");
                    }

                }
                catch (Exception ex)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"  [XATO] {ex.Message}");
                }
                finally { Console.ResetColor(); }
            }
            Console.WriteLine("\n" + new string('-', 40));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(" [SUCCESS] Jarayon yakunlandi!");
            Console.WriteLine($" [INFO] Muvaffaqiyatli bajarildi: {fayllarListi.Count} ta.");
            Console.ResetColor();
            Console.WriteLine(new string('-', 40));
        }

        public void PapkadagiBarchaFayllar(string path)
        {
            var fileName = Directory.EnumerateFiles(path).Select(Path.GetFileName).ToList();
            foreach (var item in fileName)
            {
                Console.WriteLine(item);
            }
        }
        public void KochirilganFayllarniKorish()
        {
            Console.WriteLine("\n--- KO'CHIRILGAN FAYLLAR RO'YXATI ---");
            if (fayllarListi.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.WriteLine(" [Bo'sh]");
            }
            else
            {
                foreach (var item in fayllarListi)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public async Task KochirilganFayllarMalumotiniTxtOlish(string path)
        {
            string fileName = "Ko'chirilgan fayllar ro'yxati.txt";

            string fayl = Path.Combine(path, fileName);

            if (fayllarListi.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine(" [!] Ko'chirilgan fayllar mavjud emas, hisobot yaratilmadi.");
                Console.ResetColor();
                return;
            }
            try
            {
                await File.AppendAllLinesAsync(fayl, fayllarListi);

                Console.WriteLine("\n" + new string('*', 40));
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine(" [DONE] Hisobot fayli tayyor!");
                Console.WriteLine($" [FILE] Manzil: {fayl}");
                Console.ResetColor();
                Console.WriteLine(new string('*', 40));
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" [XATO] Faylga yozishda xatolik: {ex.Message}");
                Console.ResetColor();
            }
        }

        public bool QaytaIshgaTushir()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.Write("\n>> Bosh menyuga qaytasizmi? (yes/no): ");
            Console.ResetColor();
            return Console.ReadLine()?.ToLower() == "yes";
        }
    }
}
