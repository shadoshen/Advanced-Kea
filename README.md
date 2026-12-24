# Kea - a webtoons downloader<img align="right" src="https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/logo-kea.png" alt="drawing" width="200"/>  
###### *with GUI and everything!*  
Kea is an appication for downloading comics from https://www.webtoons.com for personal, offline use.
## How To: Download
Download [Advanced-Kea v.1.3.5.6](https://github.com/shadoshen/Advanced-Kea/releases/download/v1.3.5.6/Binaries_Advanced-Kea-v1.3.5.6.zip)
or look at all releases [here](https://github.com/shadoshen/Advanced-Kea/releases).  
After the .zip folder downloaded unzip it and run AdvancedKea.exe.  
*(all files in the Kea folder need to stay in the same directory)*

Installation of the Microsoft .NET Framework 4.8 is required for run and compile the software.

To edit Kea, download everything and open ***Kea.sln*** in Visual Studio.

*Main window Advanced-Kea v1.3.5.5 :*

<img src="https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/Advaced-Kea_v1.3.5.5.png" alt="main window" width="550"/>

*Settings window :*

<img src="https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/Advanced-Kea_Settings.png" alt="main window" width="650"/>

## How To: Use
![enterIntoQueue](https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/exemple-1.gif)
* enter all links of the comics you want to download into the uppermost text field  
	(Links must be seperated by a line break)
>***Note:*** please don't use links of specific chapters  
>This would work: https://www.webtoons.com/en/action/hero-killer/list?title_no=2745  
>But this wouldn't: https://www.webtoons.com/en/action/hero-killer/episode-1/viewer?title_no=2745&episode_no=1  

>***Note2:*** To download Fan translations, add &language=LANGUAGE_CODE to the url
>Replace LANGUAGE_CODE with the language code of the desired translation
>For example:
>The url for dice is: https://www.webtoons.com/en/fantasy/dice/list?title_no=64  
>To download the spanish fan translation, the url becomes: https://www.webtoons.com/en/fantasy/dice/list?title_no=64&language=SPA  
>When multiple translations are found, the translation with highest likes is downloaded.
>If you are interested in downloading the translation of a specific team, add &teamVersion=TEAMVERSION to the url, replace TEAMVERSION with the desired team.

***Language codes ***

| Language | Code |
| :---: | :---: |
| Arabic | ARA |
| Bengali | BEN |
| Czech | CES |
| Danish | DAN |
| German | DEU |
| Greek | GRE |
| English | ENG |
| Spanish | SPA |
| Persian | PER |
| Filipino | FIL |
| French | FRA |
| Hindi | HIN |
| Indonesian | IND |
| Italian | ITA |
| Japanese | JPN |
| Malay | MAY |
| Polish | POL |
| Portuguese(BR) | POR |
| Portuguese(EU) | POT |
| Romanian | RON |
| Russian | RUS |
| Swedish | SWE |
| Thai | THA |
| Turkish | TUR |
| Vietnamese | VIE |
| Chinese 简体 (Simplified) | CMN |
| Chinese 繁體 (Traditional)  | CMT |

>***Note:*** Language code list may be incomplete.

* press the ***add all to queue*** button to, uh... add them to the queue  
	(If a comic does not get added, the link was invalid)
* Use ***remove selected*** and ***remove all*** to delete comics you dont want to download
<!-- end of the list -->
![startEndChapter](https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/exemple-2.gif)
* The default start chapter will always be 1 and the default end chapter 'end'
* These can be changed to any number greater than zero  
	(the start chapter needs to be smaller than the end chapter)
<!-- end of the list -->
![Annotation 2020-08-09 171732](https://raw.githubusercontent.com/shadoshen/Advanced-Kea/refs/heads/master/exemple-3.png)  
* Select a save folder by pressing the ***folder*** button  
* Check ***each catoon*** for the application to save all chapters of a cartoon under a common folder (***each chapter*** works likewise)  
###### There are multible ways chapters can be saved:  
* ***PDF file:***  every image of a given chapter is saved as a page in a PDF document. This results in one PDF file per chapter.
* ***CBZ file:***  chapters are saved as a Comic book archive file. Learn more [here](https://en.wikipedia.org/wiki/Comic_book_archive).
* ***multiple images:***  every image is saved seperately. The number of images per chapter can vary.
* ***one image:***  every image of a given chapter is stitched together verically to create one very tall image per chapter.
###### Warning: if a chapter is so long that the resulting merged image exceeds 30,000 pixels in height it will be down scaled (in some cases even until the text isn't readable anymore). In those cases the PDF option may be better.   
* Now you can click the ***start*** button and wait (all controls should be deactivated until the download is done)  

## used packages
- **HtmlAgilityPack** - for parsing HTML
- **itext** - for converting images to a PDF file
- **Newtonsoft.Json** - for parsing JSON
