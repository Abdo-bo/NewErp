# دليل النشر اليدوي الكامل على IIS — NewErp (بدون أي سكريبت)

> خطوة بخطوة، كل نقرة مكتوبة. تاريخ الإصدار: https://github.com/Abdo-bo/NewErp/releases/tag/latest-build

---

## صفر) المتطلبات
- صلاحيات مسؤول على الجهاز
- SQL Server مثبّت وشغّال (فحص: `services.msc` → SQL Server (MSSQLSERVER) → Running؛ إن كان Express فالاسم `SQL Server (SQLEXPRESS)`)
- ملف `NewErp-publish.zip` من صفحة الإصدار أعلاه

---

## 1) تثبيت IIS (إن لم يكن مثبتًا)
1. مفتاح Windows → اكتب `Turn Windows features on or off` → افتحه
2. وسّع `Internet Information Services` (+):
   - `World Wide Web Services` → `Application Development Features` → ☑ `ASP.NET4.8` (أو 4.x)
   - `World Wide Web Services` → `Common HTTP Features` → ☑ Default Document / Static Content
   - `Web Management Tools` → ☑ `IIS Management Console`
3. موافق → انتظر → أعد التشغيل إن طُلب
4. اختبار: المتصفح → `http://localhost` → صفحة IIS الزرقاء = نجاح ✅

## 2) فحص .NET4.8
1. `Win+R` → `cmd` → Enter
2. `reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full" /v Release`
3. الرقم ≥ 528040 = سليم ✅ (أصغر → حمّل .NET4.8 وأعد التشغيل)

## 3) الاستخراج
1. تنزيل `NewErp-publish.zip` → كليك يمين → Extract All → اختر **`C:\`**
2. أعد تسمية المجلد الناتج إلى **`NewErp`**
3. المسار المطلوب بالضبط: **`C:\NewErp\AlmotkamlERP\`** (يحتوي Web.config و bin و Areas...)
   - إن ظهر مسار أعمق → انقل مجلد `AlmotkamlERP` للأعلى

## 4) ضبط Web.config (الاتصال بقاعدة البيانات)
1. `C:\NewErp\AlmotkamlERP\Web.config` → كليك يمين → Open with → Notepad
2. `Ctrl+F` → ابحث `database=AlmotkamlERP`
3. في **كل** سطر يظهر فيه:
   - `server=` → `localhost` (أو `.\SQLEXPRESS` لنسخة Express، أو `127.0.0.1`)
   - `password=` → كلمة سر `sa` الحقيقية
4. كرر البحث حتى "انتهى البحث" → `Ctrl+S` → أغلق
- إن نسيت كلمة `sa`: SSMS (Windows Authentication) → Security → Logins → sa → Properties

## 5) إنشاء Application Pool
1. `Win+R` → `inetmgr` → Enter
2. كليك يمين على `Application Pools` → **Add Application Pool...**
   - Name: `AlmotkamlERP`
   - .NET CLR version: **v4.0**
   - Managed pipeline mode: **Integrated**
   - OK
3. كليك يمين على Pool الجديد → **Advanced Settings...**
   - `Start Mode` = **AlwaysRunning**
   - `Idle Timeout (minutes)` = **0**

## 6) إنشاء الموقع
1. كليك يمين على `Sites` → **Add Website...**
   - Site name: `AlmotkamlERP`
   - Application pool: اختر **`AlmotkamlERP`** (ليس DefaultAppPool)
   - Physical path: `C:\NewErp\AlmotkamlERP`
   - Type: http · Port: **8080** · Host name: فارغ
2. OK

## 7) الصلاحيات (إلّا ظهر 403)
1. كليك يمين مجلد `C:\NewErp` → **Properties** → تبويب **Security** → **Edit...**
2. **Add...** → **Locations...** → اختر اسم جهازك → OK
3. اكتب `IIS_IUSRS` → **Check Names** → OK
4. كرر Add... واكتب `IIS AppPool\AlmotkamlERP` → Check Names → OK
5. لكل منهما: فعّل **Modify** → Apply → Yes → OK

## 8) أول تشغيل
1. المتصفح → `http://localhost:8080`
2. انتظر 30 ثانية – دقيقتين (إنشاء `AlmotkamlERP` + الجداول + البيانات)
3. الدخول: **admin / admin**

## 9) قائمة التحقق
- [ ] `http://localhost:8080` يعمل
- [ ] `admin / admin` ينجح
- [ ] منطقتا المحاسبة والموارد البشرية تظهران
- [ ] السنة المالية الحالية موجودة

## 10) تشخيص الأخطاء
- **403/404** → الخطوة 7 (الصلاحيات) + تأكد من المسار الفعلي
- **500** → في Web.config: `<customErrors mode="Off" />` ثم أعد التحميل وصوّر الخطأ
- **خطأ قاعدة** → الخطوة 4 (server/password) + `services.msc` (SQL يعمل؟)
- **سجل الأحداث**: `eventvwr` → Windows Logs → Application → أخطاء حديثة

## 11) التحديث لاحقًا
1. حمّل حزمة جديدة → أوقف الموقع (IIS → Sites → Stop)
2. استبدل المحتوى ماعدا `Web.config` (أو احتفظ بإعداداتك)
3. ابدأ الموقع (Start)
