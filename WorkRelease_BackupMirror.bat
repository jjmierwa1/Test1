
rem robocopy \\nt1s60\d$\ApplicationDataStorage\Systemsinv D:\ApplicationDataStorage\Systemsinv\*.* /mir
rem :: https:://ss64.com/nt/robocopy.html

@echo Off
SETLOCAL

SET _source="\\wh-fcgwebint\FCGInt\WorkRelease\1Backup"

SET _dest="\\wh-softrep\Repository\Production\FCG\WorkRelease"

Set _what=/COPYALL /B /MIR
:: /COPYALL ::Copy All file info
:: /B :: copy files in backup mode.
:: /MIR ::MIRror a directory tree

SET _Options=/R:0 /W:0 /LOG:\\wh-fcgwebint\FCGInt\WorkRelease\WorkReleaseBackupLog1.txt /NFL /NDL
:: /R:n :: number of retries
:: /W:n :: Wait time between retires
:: /LOG :: Output log Files
:: /NFL :: No file logging
:: /NDL :: No Dir logging

Robocopy %_source% %_dest% %_what% %_options%