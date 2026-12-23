# Tələbə Siyahısı İdxalçısı (JSON)

C# WinForms (.NET Framework 4.8, C# 7.3) ilə hazırlanmış tələbə siyahısı idxalçısı. Proqram `students.json` faylını `Newtonsoft.Json` vasitəsilə oxuyur, hər bir elementi yoxlayır, düzgün tələbələri cədvəldə (`DataGridView`), xətalı elementləri isə `ListBox` siyahısında göstərir.

## Funksionallıq
- **JSON oxuma:** `Newtonsoft.Json` (`JsonConvert.DeserializeObject`) ilə `students.json` faylının oxunması
- **Məlumat yoxlaması:** `int.TryParse`, `16–60` yaş aralığı, boş və ya təkrarlanan e-poçt nəzarəti
- **Custom Exception-lar:** `InvalidAgeException`, `DuplicateEmailException`
- **Xəta idarəetməsi:** Daxili və xarici `try / catch / finally` blokları (fayl tapılmadıqda və ya JSON formatı pozulduqda proqram çökmür)
- **Resursların təhlükəsiz bağlanması:** `StreamReader` və `StreamWriter` üçün `using` bloku
- **Loqlaşdırma:** Xətalı elementlərin tarixlə `errors.log` faylına yazılması

## Layihə Faylları
- `Models.cs` — `Student`, `StudentDto`, `InvalidAgeException`, `DuplicateEmailException`
- `Form1.cs` / `Form1.Designer.cs` — Əsas interfeys (`btnLoad`, `lblStatus`, `dgvStudents`, `lstErrors`)
- `students.json` — Test məlumatları (3 düzgün, 4 xətalı element)

## İşə Salma Qaydası
1. Solution-u Visual Studio-da açın (`.NET Framework 4.8`).
2. Lazım olarsa, NuGet Package Manager-dən `Newtonsoft.Json` paketini bərpa edin.
3. `students.json` faylının `Properties` bölməsində **Copy to Output Directory → Copy always** seçili olduğundan əmin olun.
4. `F5` düyməsi ilə proqramı işə salıb **Faylı yüklə** düyməsini basın.
