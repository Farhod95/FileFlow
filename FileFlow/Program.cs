namespace FileFlow
{
    internal class Program
    {
        public FileService fileService { get; set; }

        public Program()
        {
            this.fileService = new FileService();
        }

        static async Task Main(string[] args)
        {
            var p = new Program();
            await p.Run();
        }

        public async Task Run()
        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("====================================================");
            Console.WriteLine("║            FILE FLOW - SMART ORGANIZER           ║");
            Console.WriteLine("====================================================");
            Console.ResetColor();

            string path = this.fileService.Manzil();

            bool sorov = false;
            while (!sorov)
            {
                sorov = true;
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("┌──────────────────────────────────────────────────┐");
                Console.WriteLine("│                ASOSIY MENYU                      │");
                Console.WriteLine("├──────────────────────────────────────────────────┤");
                Console.WriteLine("│  1. Papka ichidagi fayllarni tartiblash          │");
                Console.WriteLine("│  2. Papkadagi barcha fayllarni ko'rish           │");
                Console.WriteLine("│  3. Ko'chirilgan fayllar hisobotini ko'rish      │");
                Console.WriteLine("│  4. Hisobotni .txt faylga saqlash                │");
                Console.WriteLine("│  0. Chiqish                                      │");
                Console.WriteLine("└──────────────────────────────────────────────────┘");
                Console.ResetColor();
                Console.Write("\n>> Kerakli bo'limni tanlang: ");

                switch (Console.ReadLine().ToLower())
                {
                    case "0":
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("\n[!] Dastur yopildi. Xayr!");
                            Console.ResetColor();
                            return;
                        }
                    case "1":
                        {
                            this.fileService.FileTartiblash(path);
                            if (this.fileService.QaytaIshgaTushir()) { sorov = false; continue; }
                            else { continue; }
                        }
                    case "2":
                        {
                            this.fileService.PapkadagiBarchaFayllar(path);
                            if (this.fileService.QaytaIshgaTushir()) { sorov = false; continue; }
                            else { continue; }
                        }
                    case "3":
                        {
                            this.fileService.KochirilganFayllarniKorish();
                            if (this.fileService.QaytaIshgaTushir()) { sorov = false; continue; }
                            else { continue; }
                        }
                    case "4":
                        {
                            await this.fileService.KochirilganFayllarMalumotiniTxtOlish(path);
                            if (this.fileService.QaytaIshgaTushir()) { sorov = false; continue; }
                            else { continue; }
                        }
                    default:
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine(" Notogri amal kiritildi");
                            Console.ResetColor();
                            if (this.fileService.QaytaIshgaTushir()) { sorov = false; continue; }
                            else { continue; }
                        }
                }
            }

        }
    }
}
