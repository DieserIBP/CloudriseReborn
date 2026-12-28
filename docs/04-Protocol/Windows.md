# Windows messages

[Protocol index](../PROTOCOL.md)

| ID or exchange | Starts at | Meaning |
|---|---|---|
| 467 | Client | RemoteInvokeToServer, allowlisted script and method |
| 714 | Server | RemoteInvokeToClient, exported handler |

RevivePanel.Open uses szNotice and button tables with bIsEnable, szText, dwCD and dwCostMoney. OnPlayerClickReviveButton types 1 here, 3 travel point, 5 leave instance. Reset 300, 253 and 15. Gestures require collection 587 then 85 and scripted buff 30000 (EmotionAct.dwEmotionActTID and qwStartTimeMS). Finger guess uses collection 1454, prompt 656 tag finger_guess, EmotionChooseResponse values 30 paper, 31 scissors, 32 rock.

The 467 registry in Game.Windows accepts only registered script/function pairs. ModifyQuest, OnHomeOperationGuide, OnHomeOpenCraftFrame and OnHomeOpenHotkeyFrame are accepted without changing state. AcceptGuideQuest requires 4875 and exactly the two successors 4876 and 4877. Eligibility is checked separately. See [housing](Housing.md) and [dungeon entry](Finder.md).
