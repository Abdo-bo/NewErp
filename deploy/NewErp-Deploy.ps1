# =====================================================================
#  NewErp — سكريبت النشر الكامل على IIS
#  يعمل كل شيء: فحص وتثبيت IIS → فكّ الضغط → إنشاء الموقع
#  والـ Application Pool → الصلاحيات → التشغيل → فتح المتصفح
#  الاستخدام: شغّل NewErp-Deploy.cmd كمسؤول (نقرة مزدوجة)
# =====================================================================

#Requires -Version 5.1
param(
    [string]$ZipPath = "",
    [string]$Destination = "C:\NewErp",
    [int]$Port =8080,
    [string]$SiteName = "AlmotkamlERP"
)

$ErrorActionPreference = "Stop"
try { chcp65001 | Out-Null } catch {}
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$script:LogPath = Join-Path $env:TEMP "NewErp-Deploy-Log.txt"
function Log([string]$line) {
    try { "$(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')  $line" | Add-Content -Path $script:LogPath -Encoding UTF8 } catch {}
}
function Step([int]$n, [string]$msg) { Log "[步骤 $n] $msg"; Write-Host "" ; Write-Host "[$n] $msg" -ForegroundColor Cyan }
function Ok([string]$msg)  { Log "OK   $msg"; Write-Host "     OK  $msg" -ForegroundColor Green }
function Warn([string]$msg){ Log "WARN $msg"; Write-Host "     !   $msg" -ForegroundColor Yellow }
function Fail([string]$msg){ Log "FAIL $msg"; Write-Host "     X   $msg" -ForegroundColor Red }

# فخ أي خطأ غير متوقع: يُسجَّل ويُعرض ولا تختفي النافذة أبدًا صامتة
trap {
    Write-Host ""
    Fail "خطأ غير متوقع: $($_.Exception.Message)"
    Warn "التفاصيل: $_"
    Warn "حُفظ سجل كامل في: $script:LogPath"
    Read-Host "اضغط Enter للإغلاق"
    exit 1
}

# ----------0) صلاحية المسؤول ----------
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole(
    [Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) {
    Fail "يجب تشغيل هذا السكريبت كمسؤول (Run as administrator)."
    Read-Host "اضغط Enter للإغلاق"
    exit 1
}

Write-Host "======================================================" -ForegroundColor White
Write-Host "       NewErp — النشر الكامل على IIS" -ForegroundColor Cyan
Write-Host "======================================================" -ForegroundColor White

# ----------1) تحديد مسار الحزمة ----------
Step 1 "فحص ملف الحزمة (NewErp-publish.zip)"
if (-not $ZipPath) { $ZipPath = Join-Path $PSScriptRoot "NewErp-publish.zip" }
if (-not (Test-Path $ZipPath)) {
    Fail "لم يُعثر على الملف:"
    Fail "  $ZipPath"
    Warn "حمّل NewErp-publish.zip من صفحة الإصدارات وضعه بجانب هذا السكريبت:"
    Warn "  https://github.com/Abdo-bo/NewErp/releases/tag/latest-build"
    Read-Host "اضغط Enter للإغلاق"; exit 1
}
Ok "الحزمة موجودة: $ZipPath"
$script:LogPath = Join-Path (Split-Path -Parent $ZipPath) "NewErp-Deploy-Log.txt"
Log "===== بدء النشر $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss') ====="

# ----------2) IIS ----------
Step 2 "فحص IIS (خادم الويب)"
$svc = Get-Service W3SVC -ErrorAction SilentlyContinue
if (-not $svc) {
    Warn "IIS غير مثبت — سيتم تثبيته الآن (قد يستغرق دقيقة أو دقيقتين)..."
    try {
        if ($env:OS -like "*Server*") {
            Install-WindowsFeature Web-Server, Web-Asp-Net45, Web-Mgmt-Tools -IncludeManagementTools | Out-Null
        } else {
            Enable-WindowsOptionalFeature -Online -FeatureName `
                IIS-WebServerRole,IIS-WebServer,IIS-CommonHttpFeatures,IIS-StaticContent,IIS-DefaultDocument,`
                IIS-HttpErrors,IIS-ApplicationDevelopment,IIS-NetFxExtensibility45,IIS-ASPNET45,`
                IIS-ISAPIExtensions,IIS-ISAPIFilter,IIS-Metabase,IIS-ManagementConsole `
                -All -NoRestart | Out-Null
        }
    } catch { Fail "فشل تثبيت IIS: $_"; Read-Host "اضغط Enter للإغلاق"; exit 1 }
    for ($i =0; $i -lt 40; $i++) {
        Start-Sleep -Seconds 3
        $svc = Get-Service W3SVC -ErrorAction SilentlyContinue
        if ($svc) { break }
    }
    if (-not $svc) { Fail "لم يثبت IIS — ثبته يدويًا من: lpksetup / ميزات ويندوز"; Read-Host "اضغط Enter للإغلاق"; exit 1 }
}
if ((Get-Service W3SVC).Status -ne 'Running') { Start-Service W3SVC }
Ok "IIS جاهز"

# ----------3) NET Framework4.8 ----------
Step 3 "فحص NET Framework4.8"
$rel = (Get-ItemProperty 'HKLM:\SOFTWARE\Microsoft\.NET Framework\v4\Full' -ErrorAction SilentlyContinue).Release
if ($rel -and $rel -ge 528040) { Ok ".NET Framework4.8 مثبت" }
else {
    Warn ".NET4.8 غير مثبت — ثبته أولًا من:"
    Warn "  https://dotnet.microsoft.com/download/dotnet-framework/net48"
    Warn "ثم أعد تشغيل هذا السكريبت."
    Read-Host "اضغط Enter للإغلاق"; exit 1
}

# ----------4) إيقاف الموقع القديم (إن وجد) لاستبدال الملفات ----------
Import-Module WebAdministration -ErrorAction Stop
if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) {
    Write-Host "" ; Write-Host "     يوجد موقع سابق بنفس الاسم — سيتم تحديثه..." -ForegroundColor Yellow
    try { Stop-Website $SiteName } catch {}
}
if (Test-Path "IIS:\AppPools\$SiteName") {
    try { Stop-WebAppPool $SiteName } catch {}
}

# ----------5) فكّ الضغط ----------
Step 4 "فكّ الضغط إلى $Destination"
try {
    if (Test-Path $Destination) { Remove-Item $Destination -Recurse -Force }
    Expand-Archive -Path $ZipPath -DestinationPath $Destination -Force
} catch { Fail "فشل فكّ الضغط: $_"; Read-Host "اضغط Enter للإغلاق"; exit 1 }

$siteFolder = Join-Path $Destination $SiteName
if (-not (Test-Path (Join-Path $siteFolder "Web.config"))) {
    # إن لم يكن المجلد الاسم نفسه → ابحث عن Web.config في المستوى الأول
    $found = Get-ChildItem $Destination -Directory | Where-Object {
        Test-Path (Join-Path $_.FullName "Web.config") } | Select-Object -First 1
    if ($found) { $siteFolder = $found.FullName }
}
if (-not (Test-Path (Join-Path $siteFolder "Web.config"))) {
    Fail "ملف Web.config غير موجود بعد فكّ الضغط — الحزمة غير صحيحة."
    Read-Host "اضغط Enter للإغلاق"; exit 1
}
Ok "المجلد الجاهز: $siteFolder"

# ----------6) صلاحيات المجلد لحسابات IIS ----------
Step 5 "منح الصلاحيات لحسابات IIS"
try {
    icacls $siteFolder /grant "*S-1-5-17:(OI)(CI)M" /T /Q | Out-Null          # IIS_IUSRS
    icacls $siteFolder /grant "IIS APPPOOL\$SiteName:(OI)(CI)M" /T /Q | Out-Null
    Ok "الصلاحيات ممنوحة (IIS_IUSRS + حساب التطبيق)"
} catch { Warn "تعذر منح الصلاحيات يدويًا — تأكد من تشغيلك كمسؤول." }

# ----------7) إنشاء Application Pool + الموقع ----------
Step 6 "إنشاء موقع IIS والتطبيق (Application Pool)"
try {
    if (-not (Test-Path "IIS:\AppPools\$SiteName")) { New-WebAppPool -Name $SiteName | Out-Null }
    Set-ItemProperty "IIS:\AppPools\$SiteName" -Name managedRuntimeVersion -Value "v4.0"
    Set-ItemProperty "IIS:\AppPools\$SiteName" -Name managedPipelineMode -Value "Integrated"
    Set-ItemProperty "IIS:\AppPools\$SiteName" -Name startMode -Value "AlwaysRunning"
    Start-WebAppPool $SiteName -ErrorAction SilentlyContinue

    if (Get-Website -Name $SiteName -ErrorAction SilentlyContinue) {
        Set-ItemProperty "IIS:\Sites\$SiteName" -Name physicalPath -Value $siteFolder
    } else {
        New-Website -Name $SiteName -PhysicalPath $siteFolder -Port $Port -ApplicationPool $SiteName | Out-Null
    }
    Start-Website $SiteName -ErrorAction SilentlyContinue
    Ok "الموقع: $SiteName | المنفذ: $Port | المسار: $siteFolder"
} catch { Fail "فشل إنشاء الموقع: $_"; Read-Host "اضغط Enter للإغلاق"; exit 1 }

# ----------8) الاختبار (أول طلب يشغّل إنشاء قاعدة البيانات تلقائيًا) ----------
Step 7 "التشغيل والاختبار — أول زيارة تُنشئ قاعدة AlmotkamlERP تلقائيًا"
$url = "http://localhost:$Port/"
$ok = $false
for ($i =1; $i -le 12; $i++) {
    try {
        $r = Invoke-WebRequest -Uri $url -UseBasicParsing -TimeoutSec 60
        if ($r.StatusCode -eq 200) { $ok = $true; break }
    } catch {
        Warn "محاولة $i من12 — الموقع يستعد (إنشاء القاعدة والجداول يستغرق لحظات)..."
        Start-Sleep -Seconds 5
    }
}

Write-Host ""
Write-Host "======================================================" -ForegroundColor White
if ($ok) {
    Write-Host "  تم النشر بنجاح!" -ForegroundColor Green
} else {
    Write-Host "  الموقع أُنشئ — لكن الاستجابة لم تكتمل بعد." -ForegroundColor Yellow
    Write-Host "  الأسباب المحتملة:" -ForegroundColor Yellow
    Write-Host "   - SQL Server غير مثبت أو كلمة مرور sa في Web.config غير صحيحة" -ForegroundColor Yellow
    Write-Host "   - المسار: $siteFolder\Web.config" -ForegroundColor Yellow
}
Write-Host "======================================================" -ForegroundColor White
Write-Host ""
if ($ok) { Log "SUCCESS  الموقع يعمل: $url" } else { Log "WARNING  الاستجابة لم تكتمل: $url" }
Write-Host "  رابط الموقع : $url" -ForegroundColor Cyan
Write-Host "  الدخول التجريبي : admin / admin" -ForegroundColor Cyan
Write-Host "  سجل هذه العملية : $script:LogPath" -ForegroundColor DarkGray
Write-Host ""

try { Start-Process $url } catch {}
Read-Host "انتهى — اضغط Enter للإغلاق"
