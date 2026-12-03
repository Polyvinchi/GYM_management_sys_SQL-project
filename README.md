
مشروع Desktop Application باستخدام **C# Windows Forms** و **ADO.NET** و **SQL Server**.


-------


<img width="677" height="269" alt="image" src="https://github.com/user-attachments/assets/e39a2264-41ad-454c-9150-7285c4719932" />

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
### طريقة تصدير الداتابيز (متوافقة مع SQL Server 2019 والأحدث)
لو عدّلت في الجداول وعايز تطلع ملف `.sql` يشتغل عند التيم كله:
1. في **SSMS**، اعمل كليك يمين على الداتابيز -> **Tasks** -> **Generate Scripts**.
2. اضغط **Next** واختار **Script entire database and all database objects** -> **Next**.
3. اضغط على زرار **Advanced**، وعدّل الخيارين دول:
   - **Script for Server Version** -> اختار `SQL Server 2019`
   - **Types of data to script** -> اختار `Schema only` (أو `Schema and data` لو عايز تصدّر البيانات كمان).
4. اضغط **OK**، اختار **Save to single file** واحفظه جوه فولدر `Database/` في المشروع.
