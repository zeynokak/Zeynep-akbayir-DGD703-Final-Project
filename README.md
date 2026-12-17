# Dodge Sweets

> A tiny pastel arcade game where you dodge a rain of falling sweets for 40 seconds.

**Name:** Zeynep Akbayir · **Student No:** 240404038 · **GitHub:** zeynokak  
**Unity version:** 6000.3.9f1  
**Figma board:** https://www.figma.com/design/llwY4BBXAHI3GcRKJmThR5/Untitled

---

## 1. Concept

Dodge Sweets is a short, cozy arcade game. You play a little pink cube who is trying very hard not to eat any more sugar. Sweets fall from the sky and get faster over time, and you slide left and right at the bottom of the screen to avoid them. The goal is to survive 40 seconds without losing all your hearts.

## 2. Core Mechanic

- **The player:** moves left/right along the ground and dodges falling sweets (candy, donut, lollipop, gumdrop, macaron). Every sweet that falls past you gives +1 score. Sweets fall faster and more often as the round goes on. The player is a very chubby jelly cube at the start: every dodged sweet makes it slimmer (and easier to steer through gaps), every sweet that hits it makes it fatter again. Every few seconds a gold coin falls: catching it gives +5 and changes the jelly's colour (pink → mint → blue → lavender → lemon → peach).
- **Win when:** you survive the full 40 seconds. Each heart you still have gives a +10 bonus.
- **Lose when:** you get hit 3 times and all hearts are gone.

## 3. Controls

| Key / Input | Action |
|---------------|----------|
| A / D or ← / → | Move |
| Mouse drag / touch drag | Move towards the pointer |
| ESC or P | Pause / resume |
| Mouse click / tap | Use UI buttons |

## 4. UI Vision

- **Feel:** cozy, soft and bouncy. Everything is pastel and rounded, and every interaction answers with a small pop, punch or slide so the game feels alive even though it is very simple.
- **Inspiration:** my moodboard is mostly cozy pastel UI kits and pastel pixel-style button sets. From the UI kits I took the rounded panels with a soft border and the limited pastel palette. From the button sets I took the chunky pill buttons with a slightly darker bottom edge so they look pressable. Cozy pastel mobile games in general inspired the bouncy animations.
- **How it helps the player:** the HUD shows only what matters: hearts on the left, time in the middle, score on the right and a pause button in the corner. In the last 10 seconds the timer turns pink and pulses, so you know the end is close without reading numbers. When you get hit, the screen shakes, a heart pops away and the player blinks, so you always know what happened.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Fredoka (titles, buttons), Nunito (body text) |
| Colours | #F6F1E7 (background / panels), #DC90B7 (pink, main buttons), #9ECDBB (mint), #ADC4DB (blue), #7A6A8A (text) |
| Button style | rounded pill, soft border, darker bottom lip, 9-sliced, white Fredoka label with soft shadow |
| Reference resolution | 1920 × 1080, Match 0.5 |

## 6. Project Structure

```
Assets/
  Scenes/       Splash, MainMenu, Game
  Scripts/
    Core/       AudioManager, SceneFader
    UI/         ButtonPunch, TitleBreathing, FloatingDecor, ScaleToFit, ToggleSwitch,
                PopupPanel, SettingsPanel, MainMenuController, SplashController,
                HudController, PauseMenu, GameOverPanel
    Gameplay/   GameManager, PlayerController, Sweet, SweetSpawner
  Art/
    UI/         UI_Button_Rounded, UI_Panel_Window, UI_Panel_Shadow, UI_Bar_Pill,
                UI_Icon_Heart, UI_Icon_Star, UI_Icon_Pause, UI_Player_Body, ...
    Sweets/     UI_Sweet_Candy, UI_Sweet_Donut, UI_Sweet_Lollipop, UI_Sweet_Gumdrop, UI_Sweet_Macaron
  Fonts/        Fredoka, Nunito + Fredoka_SDF, Nunito_SDF (incl. ç ğ ı ö ş ü)
  Prefabs/      StyledButton, SettingsPanel, Sweet, AudioManager, SceneFader
  Audio/
    Music/
    Sfx/
  Plugins/Demigiant/DOTween   (left where it installs)
```

- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_Rounded.png`, `PauseMenu.cs`). One class per script, file name = class name.
- **Import settings:** UI images are Sprite (2D and UI), PNG, no mipmaps, Max Size fitted to the image. Buttons, panels and bars have 9-slice borders and use Image Type → Sliced.

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|------------------|------------|----------|----------|
| 1 | Splash | Logo, loading bar with a rolling candy, "ready!" | Main Menu (auto) | Done |
| 2 | Main Menu | Title, Play, Settings, Quit, best score, floating sweets | Game, Settings | Done |
| 3 | Settings | Volume slider, music toggle switch, quality dropdown, Back | Main Menu / Pause | Done |
| 4 | Game HUD | Hearts, time, score, Pause button, 3-2-1 countdown | Pause, Game Over | Done |
| 5 | Pause | Resume, Settings, Main Menu | Game, Settings, Main Menu | Done |
| 6 | Game Over / Win | Result, message, score, best, Restart, Main Menu | Game, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|----------|---------|-----------|---------------|----------|
| 1 | All buttons | Punch scale + hover grow | Click / hover | DOPunchScale, DOScale | Done |
| 2 | Main Menu title | Drops in with a bounce, then breathes and tilts | Scene start, loop | DOAnchorPos (OutBounce), DOScale + Yoyo, DOLocalRotate | Done |
| 3 | Main Menu buttons | Pop in one after another | Scene start | DOScale (OutBack) + SetDelay | Done |
| 4 | Main Menu background | Floating sweets drift and wobble | Always (loop) | DOAnchorPosY, DOLocalRotate + Yoyo | Done |
| 5 | Splash logo | Scales up and fades in, punches at the end | Scene start / bar full | DOScale, DOFade, DOPunchScale | Done |
| 6 | Splash bar | Fills up, candy rolls along it, then punch | Scene start | DOFillAmount, DOLocalRotate, DOPunchScale | Done |
| 7 | Scene transitions | Fade to cream and back | Scene change | DOFade (CanvasGroup) | Done |
| 8 | Settings / Pause / Game Over panels | Pop + fade in, faster shrink on close | Open / close | DOScale (OutBack / InBack), DOFade | Done |
| 9 | Music toggle | Knob slides with a squish, track changes colour | Toggle | DOAnchorPosX, DOPunchScale, DOColor | Done |
| 10 | Countdown | 3-2-1-Go! scales down and fades | Round start | DOScale, DOFade | Done |
| 11 | Score text | Pop | Score changes | DOPunchScale | Done |
| 12 | Hearts | Lost heart grows, spins and shrinks away | Player hit | DOScale, DOLocalRotate | Done |
| 13 | Timer | Pink pulse every second | Last 10 seconds | DOPunchScale | Done |
| 14 | Game screen | Screen shake | Player hit | DOShakeAnchorPos | Done |
| 15 | Player | Big jelly squish + blink while invincible | Player hit | Spring squash (code), DOFade (loops) | Done |
| 16 | Game Over panel | Score counts up, stars pop and spin on win | Game ends | DOTween.To, DOScale, DOLocalRotate | Done |
| 17 | Player | Chubby jelly: starts very fat and slims down with every dodged sweet, gets fatter when hit; wobbles like jelly and is slightly see-through | Move / dodge / hit | Spring squash & lean (code), DOJumpAnchorPos on win | Done |
| 18 | Coins | Coin flips while falling, jumps up and pops when caught; jelly fades to a new colour | Coin caught | DOAnchorPos, DOScale, DOFade, DOColor | Done |

## 9. Playtest

*(in class, 17 December)*

- **Testers:** Doruk and Cemal
- **What confused them:**
  - They didn't understand that they had to dodge the sweets.
  - They didn't like the music button.
- **Feedback / what felt missing:**
  - The character should be a lot chubbier, so the "too many sweets" idea comes through.
  - There was nothing to collect, only things to avoid. They wanted coins to grab as a reward.
- **What they liked:** They said the game is cute, playable and turned out really nice.
- **What I changed after the test:**
  - The player now starts very chubby (about 2.3× wider) and slims down a bit with every dodged sweet. Getting hit makes it fatter again, so being fat is also a disadvantage (a bigger target). Because the character visibly gets thinner as you dodge, it is now clear that the goal is to avoid the sweets.
  - The player became a slightly see-through jelly that wobbles and squishes when it moves, gets hit or slims down.
  - Added gold coins that fall every few seconds. Catching one gives +5 score, plays a "ding" and changes the jelly's colour (pink → mint → blue → lavender → lemon → peach).

## 10. AI Use

Claude (Anthropic) – help with C# scripts, DOTween animations and scene setup; procedurally generated UI sprites and sound effects.

## 11. Credits & Licences

| Asset | Source | Licence |
|---|---|---|
| DOTween (free version) by Demigiant | http://dotween.demigiant.com | DOTween free licence (free for personal and commercial use) |
| Fredoka font | https://fonts.google.com/specimen/Fredoka | SIL Open Font License 1.1 |
| Nunito font | https://fonts.google.com/specimen/Nunito | SIL Open Font License 1.1 |
| All sprites, music and sound effects | Made for this project | – |
