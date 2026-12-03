<p align="center"><img src="docs/images/title.png" alt="Lucid Flight" width="520"></p>

<p align="center"><b>▶ <a href="https://youtu.be/yJJBldHnrrw">Watch the gameplay trailer (46 s)</a></b></p>

A 2D side-scrolling roguelite made in **Unity** by **Team Balanced**, a 6-person
student team at **Drexel University** (GMAP 377, Game Development Workshop I, Fall 2020).

A boy named Jacob is trapped in his own nightmare. To wake up, he must fight
through two levels and defeat the bosses that embody his fears: the fear of
darkness and the fear of heights. After each cleared area the player picks a
power-up to build their run.

## My Role

I was one of the team's three programmers. My work:

- **Enemy AI**: the shared enemy controller (health, aggro, damage, respawn) and the melee enemy
- **Bosses**: the bird boss (boss trigger, raising the platform, chase-and-charge attacks), and the first boss together with the programming team
- **Power-up system UI**: pick-one-of-three panel when an area is cleared, pausing the game until the player chooses
- **Level systems**: doors between levels, heart pickups, moving and cloud platforms, checkpoints
- **Menus and UI**: start menu with hover effects, heart health bar, ending scene
- **Player**: player controller work, plus all player animation clips and the animator
- **Team setup**: created the team's GitHub repository

All art was made by the team's artists.

## Enemy AI & Bosses

<img src="docs/images/dark-boss.gif" width="49%" alt="First boss fight"> <img src="docs/images/bird-boss.gif" width="49%" alt="Bird boss">

*Left: the first boss, built by the programming team. It teleports, summons minions and fires projectiles.
Right: the bird boss I built. It lifts the player's platform into the sky, then chases and charges.*

Code: [`Scripts/Enemies`](Scripts/Enemies) · [`Scripts/Bosses`](Scripts/Bosses)

## Power-Up Choice

<img src="docs/images/power-up.gif" width="60%" alt="Power-up selection">

When every enemy in an area is defeated, the game pauses and offers three
power-ups, such as Attack Boost, Attack Speed Up, Max HP or Double Jump.

Code: [`PowerUpButtonControl.cs`](Scripts/UI/PowerUpButtonControl.cs) · [`CanvasManagement.cs`](Scripts/UI/CanvasManagement.cs)

## Levels & Platforms

<img src="docs/images/platforms.gif" width="60%" alt="Moving platforms in level 2">

Moving platforms carry the player across the city level. After playtesters found
the game too hard, I added **checkpoints**: reaching one after the first boss
restores full health, and dying respawns the player there instead of at the
start.

Code: [`Scripts/Systems`](Scripts/Systems)

## Menus & Ending

<img src="docs/images/menu-hover.gif" width="49%" alt="Start menu hover"> <img src="docs/images/ending.gif" width="49%" alt="Ending scene">

Code: [`Scripts/UI`](Scripts/UI) · [`Scripts/Player`](Scripts/Player)

## Development Log

I documented my work every week on the team blog:
[lucidflightgame.wordpress.com](https://lucidflightgame.wordpress.com/author/daweichi/) (PPJ 1–10, Oct–Dec 2020).

## Team

Team Balanced: Jay Wahla (lead, art), Tara Boonngamanon (art), Robert Battle (art),
Peng Chen (programming), Minghang Chen (programming), **Dawei Chi (me, programming)**

## About This Repository

This repo highlights my part of the project. The team's original Unity project is
not available, so the scripts in `Scripts/` were recovered from the final Windows
build (December 2020). Only scripts I wrote are included. The game has no audio.

Unity (C#) · 2D · Windows
