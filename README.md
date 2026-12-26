# DXLogCustom - custom forms and scripts for DxLog Contest Logger

This is a collection of custom forms and user scripts for DXLog.net, the contest logger. 
I am YO3HEX / YP3X and I wrote them because I needed them in my own station and friends stations.
I am sharing them here in the hope that other contesters will find them useful too.

A custom form is an extra window that opens inside DXLog and works together with it. 
A user script is a small command that you can assign to a key. You do not need to install all of them. Each one works on its own, so take only what you need.

## What is inside

The folder CUSTOM FORMS has one folder for each form. In it you will find the DLL file and a separate readme that explains how to set up and use that form.
The folder SCRIPTS has the user scripts, as source files that DXLog can load directly.
Based on the spare time that I will have available, each custom form will receive also a short clip on how to use it and how to configure it and the link will be available inside the individual README of each custom form.

## The custom forms

### Bandmap

A bandmap that uses DXLog's own spots. It can show VFO A and VFO B side by side, only the active VFO, or a horizontal map. There is one window for each radio. 
If you have a Yaesu FTDX10 and my spectrum adapter, it can also show the spectrum and the waterfall next to the calls.

### Check Partial

Check partial and N+1 together in one window. 
You can use one window for each radio, or a single window that follows the radio in focus. It can also mark the calls that would be new multipliers.

### Operating Info

Shows what each radio is doing at a glance: transmit or receive, run or search and pounce, mode and CW speed. 
You can also change the listening, the CW speed and a few other options from the same window.

### RBN Real Time Monitor

Shows where your CQ is heard while you are running in CW, based on the Reverse Beacon Network. 
You can see how many skimmers hear you, from which regions and how strong your signal is. 
Please check the rules of your contest before you use it, because looking up your own spots may not be allowed in your category.

### Antenna Genius

Controls an antenna switch compatible with the 4O3A Antenna Genius 8x2 over the network. 
It follows the band of each radio in DXLog. You can let the switch choose the antenna, or choose the transmit and receive antennas yourself.

### Rotator Controller

Controls up to four rotators, each in its own window with a compass that you can click. 
It supports controllers compatible with Yaesu GS-232 and Prosistel, over a serial port or the network, and IP-rotator over HTTP (experimental).

### ACOM 2000A Controller

Controls up to two ACOM 2000A amplifiers, one for each radio, over a serial port. 
It can switch the amplifier on and off, change between standby and operate, and show power, readings and faults.

### PTT Audio Router

Changes what you hear in your headphones when you transmit, for SO2R stations with an OTRSP controller - mainly for SSB because DXLog cannot map PTT pedals assigned for PTT R1 and R2 to SO2R scenarios - now you can define your own basic behaviour for SSB operation -  if you are using a DVK (external or internal) the Adv SO2R scenarios will work ok - but for PTT pedals connected to DXLog you will need this PTT router for basic SO2R operation. Ex: for example, while you transmit on one radio you can hear the other one in both ears - thing that was not possible by default.

### Ulanzi D100H

Lets you use the Ulanzi D100H dial with DXLog, by USB cable or Bluetooth. You do not need the Ulanzi Studio software or any other supplementary software installed.

## The scripts

## HoldToTalkPtt.cs 
  Turns a key into a push to talk button. The radio transmits while you hold the key and goes back to receive when you release it - more safer and more reliable than the original    sample implementation.

## ToggleActiveVfo.cs 
  Switches between VFO A and VFO B on your current radio. If you use two keyboards, each keyboard switches its own radio.

## OppositeRadioEnter.cs 
  Presses Enter on the other radio. It is for SO2R with two keyboards. With ESM on it sends the next message, and with ESM off it logs the QSO.

## OppositeRadioSendFKey.cs 
  Sends F1 on the other radio (or other F key), also for SO2R with two keyboards. If you want a different function key, you can change it in the file.

## What you need
Some forms need extra hardware, such as an amplifier, a rotator or an antenna switch. The readme of each form tells you what is needed.

## How to install a custom form

1. Close DXLog.
2. Copy the DLL file of the form into the CustomForms folder of DXLog - File -> Open Configuration Folder where you will find CustomForms directory
3. Start DXLog and open the form from the list of custom windows.
4. Open the setup of the form and check the settings before you use it.

If DXLog shows a load error for a file you have downloaded, Windows may have blocked it. Close DXLog, right click the DLL file, choose Properties, tick Unblock and press OK. Then start DXLog again.

To update a form, close DXLog and replace the old DLL file with the new one. Your settings are kept. To remove a form, close DXLog and delete its DLL file.

## How to install a script

1. Save the script file in a folder where you want to keep it.
2. In DXLog, open Scripts Manager from the Tools menu.
3. Add the script file and assign a key to it.

Some scripts can put your radio on the air. Try them first with low power or into a dummy load.

## Settings

The forms keep their settings in the folder %APPDATA%\DXLog.net\CustomForms. You can type this path directly in the address bar of Windows Explorer. Make a copy of this folder if you want to keep your settings safe or move them to another computer. Some forms also write a log file there when something goes wrong.

## Before a contest

Please try everything at home before you use it in a contest, with your own radios and your own configuration. Every station is different and I can only test with the equipment I have. You use these forms and scripts at your own risk.

## Problems and ideas

If something does not work, or if you have an idea for an improvement, please open an issue on the GitHub page of this project. Tell me which form you use, your DXLog version and what you did before the problem appeared. If the form has written a log file, please attach it, but have a look inside first and remove anything you do not want to make public.

## License

The scripts are under the MIT License. You can use them, change them, share them and take them as samples for your own scripts. Please keep the copyright notice.
The custom forms are freeware. You can use them free of any charge and share the unchanged files, but you may not sell them or publish changed versions.
The full text is in the LICENSE.txt file in each of the two folders.

## Thanks

Thank you to the DXLog team for a great contest logger and for making custom forms and scripts possible.

This is a personal project. It is not an official part of DXLog.net and it is not connected with the companies whose products are mentioned here. All product names belong to their owners.

73 and good luck in the contests,
YO3HEX / YP3X
