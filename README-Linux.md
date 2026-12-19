# v2rayN · v2 Tun UI — نسخه لینوکس (Debian / Ubuntu / Kali)

نسخه لینوکسی رابط **v2 Tun** با همان ظاهر تیره و همان امکانات نسخه ویندوز، بر پایه پروژه کراس‌پلتفرم Avalonia (`v2rayN.Desktop`) و هسته کامل v2rayN 7.25.4.

## امکانات (دقیقاً هم‌ارز نسخه ویندوز)

- پوسته تیره v2 Tun با ناوبری پایین: **Connection** و **Settings**
- صفحه اتصال: تایمر اتصال، دکمه روشن/قطع اتصال (System Proxy)، وضعیت Connected / Not connected، کارت اشتراک/گروه، لیست کانفیگ‌ها با پرچم کشور، پروتکل/ترنسپورت، تاخیر رنگی، QR/اشتراک‌گذاری و ویرایش
- انتخاب سرور با کلیک روی هر ردیف (تنظیم سرور پیش‌فرض)
- منوی `+`: ایمپورت از کلیپ‌بورد، افزودن دستی (VMess، VLESS، Shadowsocks، Trojan، Hysteria2، TUIC، WireGuard، SOCKS، HTTP، AnyTLS، Naive)، ایمپورت از فایل، اسکن QR (تصویر یا صفحه‌نمایش)، کانفیگ سفارشی (Custom server / Policy group / Proxy chain / Custom outbound)، افزودن اشتراک
- منوی `⋮`: ری‌استارت سرویس، حذف همه/تکراری‌ها/نامعتبرـها، خروجی Base64 از کانفیگ‌ها، TCP ping و Real delay برای همه، مرتب‌سازی بر اساس تست، پاک‌کردن نتایج تست، آپدیت اشتراک‌ها
- منوی گروه‌های اشتراک: جابه‌جایی بین گروه‌ها و مدیریت اشتراک‌ها
- صفحه تنظیمات: سوییچ **TUN mode** (در لینوکس رمز sudo را در دیالوگ می‌پرسد)، Subscriptions، Routing، DNS، Core & app settings، Full config template، Global hotkeys، Appearance، Backup and restore، Messages & logs، Check update، Open data folder، Clear traffic statistics، Exit
- بخش **DEVELOPER** در پایین صفحه تنظیمات: دکمه **Connection with Developer** که حساب گیت‌هاب توسعه‌دهنده (`github.com/saee87d`) را باز می‌کند
- واتر مارک **Build by saeed.samad.motlagh** با آیدی **@saee87d** در زیر آن (در نوار بالا و پایین صفحه‌های Connection و Settings)
- هسته‌ها: **Xray**، **sing-box** و **mihomo** به‌همراه دیتابیس‌های Geo و rule-set های `srss`
- پروتکل‌ها: VLESS، VMess، Shadowsocks، Trojan، Hysteria2، TUIC، WireGuard، SOCKS، HTTP، AnyTLS، Naive، Outbound/PolicyGroup/ProxyChain سفارشی
- System Proxy روی لینوکس: اسکریپت داخلی برای GNOME/XFCE/Cinnamon/MATE/UKUI/DDE و KDE
- TUN mode روی لینوکس: از طریق همان هسته و رمز sudo (مثل نسخه اصلی v2rayN)
- داده‌های کاربر در حالت نصب: `~/.local/share/v2rayN` (به‌خاطر فایل نشانگر `NotStoreConfigHere.txt` در کنار برنامه)

> تفاوت‌های منطقی پلتفرم: ردیف «Restart as administrator» فقط در ویندوز نمایش داده می‌شود (در لینوکس TUN از رمز sudo استفاده می‌کند). Global hotkeys در لینوکس فقط ذخیره می‌شود و ثبت سراسری کلیدها محدود به ویندوز است (مثل خود v2rayN).

## ساخت از سورس

پیش‌نیاز: .NET 10 SDK (`10.0.1xx` یا جدیدتر)، `git`، `curl`، `unzip`.

```bash
# 1) بیلد و آماده‌سازی خروجی اجرایی (به‌همراه دانلود خودکار هسته‌ها)
./build-v2tun-linux.sh x64

# یا با هسته‌های آفلاین:
./build-v2tun-linux.sh x64 --cores-zip /path/to/v2rayN-linux-64.zip
./build-v2tun-linux.sh x64 --cores-from /path/to/v2rayN-installed

# اجرا (حالت پرتابل؛ داده‌ها کنار برنامه در run-linux/linux-x64 ذخیره می‌شود)
cd run-linux/linux-x64 && ./v2rayN
```

## ساخت بسته Debian (`.deb`)

```bash
./package-debian-v2tun.sh --arch x64
# خروجی:
# dist/v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
```

گزینه‌ها: `--arch x64|arm64|all`، `--version`، `--output DIR`، `--cores-zip FILE`، `--cores-from DIR`.

نصب:

```bash
sudo apt install ./dist/v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
# یا:
sudo dpkg -i ./dist/v2rayn-v2tun_7.25.4+v2tun1_amd64.deb
sudo apt -f install
```

اجرا از منوی برنامه‌ها با نام **v2rayN (v2 Tun UI)** یا از ترمینال:

```bash
v2rayn-v2tun
```

محل نصب: `/opt/v2rayN-v2Tun` — داده‌های کاربر: `~/.local/share/v2rayN`

حذف بسته:

```bash
sudo apt remove v2rayn-v2tun
# داده‌های کاربر (کانفیگ‌ها) باقی می‌ماند؛ برای حذف کامل:
rm -rf ~/.local/share/v2rayN
```

## ساختار تغییرات نسبت به مخزن اصلی

- `v2rayN/v2rayN.Desktop/Views/ConnectionView.axaml(.cs)` — صفحه Connection نسخه v2 Tun برای Avalonia
- `v2rayN/v2rayN.Desktop/Views/SettingsView.axaml(.cs)` — صفحه Settings نسخه v2 Tun
- `v2rayN/v2rayN.Desktop/Views/MainWindow.axaml(.cs)` — پوسته اصلی تیره با ناوبری پایین
- `v2rayN/v2rayN.Desktop/Views/V2AppearanceDialog.axaml(.cs)` — دیالوگ Appearance با تم تیره
- `v2rayN/v2rayN.Desktop/Themes/V2TunTheme.axaml` — پالت رنگ و استایل کنترل‌ها
- `v2rayN/v2rayN.Desktop/Converters/V2TunConverters.cs` و `CountryNameMap.cs` — تبدیل‌کننده‌ها (پرچم، پروتکل، تاخیر، زمان و ...)
- `v2rayN/v2rayN.Desktop/Common/V2Icons.cs` — آیکون‌های Material Design (Pictogrammers، Apache-2.0)
- `v2rayN/v2rayN.Desktop/Common/SmoothScroll.cs` — اسکرول نرم چرخ ماوس
- `v2rayN/v2rayN.Desktop/Assets/Flags/*.png` — پرچم کشورها (hampusborgos/country-flags، public domain)
- `v2rayN/v2rayN.Desktop/Views/BackupAndRestoreView.axaml`، `CheckUpdateView.axaml`، `MsgView.axaml`، `SudoPasswordInputView.axaml` — سازگار با پنجره ۴۶۰ پیکسلی و تم تیره
- `v2rayN/v2rayN.Desktop/Common/QRCodeAvaloniaUtils.cs` — پشتیبانی اسکن QR از صفحه‌نمایش در لینوکس (با ابزارهای رایج دسکتاپ)
- `build-v2tun-linux.sh` و `package-debian-v2tun.sh` — اسکریپت‌های بیلد و بسته‌بندی Debian

## مجوز

GPL-3.0 — برگرفته از [v2rayN](https://github.com/2dust/v2rayN) 7.25.4 و نسخه [v2rayN-v2tun](https://github.com/saee87d/v2rayN-v2tun).
