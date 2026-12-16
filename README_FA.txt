ULTIMATE UNO — Windows x86 Desktop Edition
==========================================

این پوشه سورس کامل نسخه دسکتاپ ویندوز است. بازی اصلی در Game\index.html قرار دارد.
قوانین، هوش مصنوعی، حالت مراحل، تنظیمات، صداها و ذخیره‌سازی محلی از فایل اصلی بازی استفاده می‌کنند.
نسخه ویندوز از LAN استفاده نمی‌کند و دکمه شبکه محلی از منو حذف شده است.

ساخت فایل EXE
-------------
این پروژه برای Windows 10/11 و خروجی 32-bit (x86) تنظیم شده است.

روش پیشنهادی (بدون نیاز به Visual Studio روی کامپیوتر):
1) کل پوشه را در یک مخزن GitHub آپلود کن.
2) وارد تب Actions شو.
3) گردش‌کار «Build ULTIMATE UNO for Windows x86» را انتخاب کن.
4) روی Run workflow بزن.
5) پس از پایان موفق، Artifact با نام ULTIMATE_UNO_Windows_x86 را دریافت کن.
6) ZIP خروجی را در ویندوز Extract کن و Play-ULTIMATE-UNO.bat را اجرا کن.

روش ساخت روی ویندوز:
- Visual Studio 2022 با .NET desktop build tools و .NET Framework 4.8 targeting pack
- Restore کردن NuGet packages
- Build با Configuration=Release و Platform=x86

نیازمندی اجرای بازی:
- Windows 10 نسخه 32-bit
- Microsoft Edge WebView2 Runtime نسخه x86 (Evergreen)
- فایل UltimateUNO.exe و پوشه Game باید کنار هم بمانند.

ذخیره‌ها:
تنظیمات و پیشرفت در پروفایل محلی ویندوز و پوشه WebView2 کاربر نگهداری می‌شوند.
پاک کردن آن پوشه باعث از دست رفتن ذخیره‌های محلی می‌شود؛ آن را حذف نکن.

کلیدها:
- F11: ورود/خروج از تمام‌صفحه
- Esc: خروج از تمام‌صفحه
- ماوس: کلیک عادی برای انتخاب کارت‌ها و دکمه‌ها

محدودیت تست:
این محیط امکان اجرای Windows x86 و تست واقعی WebView2 را ندارد؛ بنابراین سورس و گردش‌کار ساخت آماده شده‌اند، اما EXE نهایی تا اجرای موفق GitHub Actions ساخته و آزمایش نشده است.
