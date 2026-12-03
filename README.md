
مشروع Desktop Application باستخدام **C# Windows Forms** و **ADO.NET** و **SQL Server**.


-------

ProjectName/
├── Database/
│   ├── 01_schema.sql        (كود إنشاء الداتابيز والجداول والعلاقات)
│   ├── 02_seed.sql          (بيانات تجريبية عشان الشاشات متبقاش فاضية)
│   └── 03_procedures.sql    (لو هتستخدموا Stored Procedures أو Views)
├── Docs/
│   └── ERD.png              (صورة الـ ERD أو ملفات التحليل عشان تبقى قدام الكل)
├── Src/
│   └── YourProject.sln      (مشروع الـ Visual Studio ومتقسم جواه Forms, DAL, Models)
├── .gitignore
└── README.md
---

## 1. هيكل المشروع (Project Structure)
- `Database/` : ملفات إنشاء الداتابيز والبيانات التجريبية (`.sql`).
- `Docs/` : الـ ERD ومخططات المشروع.
- `Src/` : مشروع Visual Studio (مقسم لـ `Forms`, `DataAccess`, `Models`).

---

## 2. خطوات التشغيل لأول مرة (Setup)
1. اعمل Clone للريبو على جهازك.
2. افتح **SSMS** وشغّل ملفات فولدر `Database` بالترتيب:
   - `01_schema.sql` (لإنشاء الداتابيز والجداول)
   - `02_seed.sql` (لإضافة بيانات تجريبية)
3. انسخ ملف `dbconfig.example.txt` وسمّيه `dbconfig.txt` وحط فيه اسم الـ SQL Server بتاع جهازك.
4. افتح ملف الـ `.sln` من جوه فولدر `Src/` في Visual Studio واعمل Run.

---

## 3. قواعد شغل التيم (Team Rules)
- **ممنوع الـ Push المباشر على `main`:** أي تاسك جديدة اعملها Branch باسمها (مثال: `feat/login`) ولما تخلص اعمل **Pull Request**.
- **قواعد WinForms:** ممنوع اتنين يشتغلوا على نفس الـ `Form` في نفس الوقت عشان نتجنب الـ Merge Conflicts في ملفات الـ Designer.
- **قواعد الداتابيز:** ممنوع رفع ملفات `.bak` أو `.mdf`. أي تعديل في الجداول يتضاف ككود SQL في فولدر `Database/`.
- **قواعد الكود:** ممنوع كتابة SQL Queries جوه الـ Form مباشرة، كل التعامل مع الداتابيز يكون جوه فولدر `DataAccess/`.
- 
