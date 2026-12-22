@echo off
rem Arac Kiralama - "01 - Gorsel Tasarim.png" dosyasini C# programiyla yeniden uretir
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0TasarimiUret.ps1"
if errorlevel 1 pause