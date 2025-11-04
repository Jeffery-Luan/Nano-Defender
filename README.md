# Game Design Document (GDD)

## Table of contents

- [Introduction](#introduction)
- [Game Overview](#game-overview)
- [Genre](#genre)
- [Story and Narrative](#story-and-narrative)
- [Gameplay and Mechanics](#gameplay-and-mechanics)
- [Art and Audio](#art-and-audio)
- [User Interface](#user-interface)
- [Tools and Timeline](#tools)

### Introduction

#### Title: Nano Defender

##### Microscope: A 3D First-Person-Shooting(FPS) game inside the human body

The player will take on the role of a member of the nanobot army and conduct exploration within the human body. They will find allies, collect resources, defeat viruses and the final boss.

### Game Overview

#### Core Concept

A 3D First-Person-Shooting(FPS) game where the player controls a microscopic medical robot travelling inside the human body. The robot Search for same robot in order to receive responses and enhance ammunition to fight viruses.

## Genre

First-Person Shooter (similar to Far cry, Atomic Heart).

### Target Audience

FPS players (13–30 years), students interested in science/biology themes, fans of 3D FPS games.

#### Unique Selling Points (USPs)

-Fantasy theme(Players can explore the human body world, e.g., the Blood Lake, the Lung Forest, and the Heart Lake.)

-Character growth (Players can get weapon upgrades by talking to other robots on the map.)

## Story and Narrative

### Backstory

A patient was seriously ill. This patient couldn't stop eating candies and sweet foods. The doctor gave him a pill containing nanobots. The player is a nanobot that finally woke up among the nanobots. He saw numerous defeated and injured nanobot soldiers who couldn't move. He learned the details of the situation and received enhanced equipment. Finally, he defeated the culprit that caused the patient's illness.

#### Characters

Player Character: Nano Defender – a tiny autonomous robot with modular weapons.
enemy Character: Virvs - Viruses of different colors are all minions of the boss. They will attack the nanobots.
The injured robot: injuredbot - The comrades of the Nano Army were injured and unable to move during the battle against the virus. Players can interact with them to receive treatment and buffs.
![injured bot 1](image/injuredbot(1).png)
![injured bot 2](image/injuredbot(2).png)

#### Enemies

- Standard viruses but wtih different colour (swarms, weak but numerous).
![enemy 1](image/enemy1.png)
![enemy 2](image/enemy2.png)
![enemy 3](image/enemy3.png)
![enemy 4](image/enemy4.png)
![enemy group](image/emygroup.png)

#### Bosses

- Candy Monster (at the heart area).
![Candy Monster](image/Candymonster.png)

#### Narrative Progression

-After completing the teaching in the laboratory, the protagonist will be dropped by air onto the capsule landing site and communicate with the injured robot nearby to learn that the boss before reaching the heartland is the culprit. The protagonist decides to explore further. Along the road beside the blood lake, after clearing the viruses on the way, the player arrives at the lighthouse village. This was originally the place where the cells lived, but now it has been occupied by the virus. After defeating the virus in the lighthouse village, the protagonist learns about the sacred place of the cells, the lung forest, has also been invaded. The lung forest is the only path to reach the heart. It is said that as long as you go close enough to the world tree in the lung forest, you can reach the heart. The protagonist immediately sets off. Under the world tree, the protagonist first found a teammate and with the help of the teammate, successfully reached the heart. Then a fierce battle with the boss began.

## Gameplay and Mechanics

| Action                | Default Key
| --------              | --------
| Move left/righT       | A/D
| Move for/backward     | w/s
| Jump                  | Space
| Shoot pill            | left ctrl/Left Click
| RUN                   | Shift

### Progression

In the teaching process, teaching about the operation and firing of nanorobots in the laboratory.
![Tutorial1](image/Tutorial1.png)
![Tutorial2](image/Tutorial2.png)
In each level, there will be a surface-type building. At the capsule landing point, the player will learn that the monster in front of the heart is the culprit of the disease. Walk along the path beside the blood lake and search for supplies and ways to move forward in the Lighthouse Village. Pass through the forest of lungs, defeat the viruses along the way, and finally head to the heartland to defeat the Candy Monster.
![blood lake](image/bloodlake.png)
![LighthouseVillage1](image/LighthouseVillage1.png)
![LighthouseVillage2](image/LighthouseVillage2.png)
![forestoflungs1](image/forestoflungs1.png)
![forestoflungs2](image/forestoflungs2.png)
![forestoflungs3](image/forestoflungs3.png)
![heartland](image/heartland.png)

tutorial -> blood lake -> lighthouse village -> lung forest -> heart boss

#### Gameplay Mechanics

- Combat: The player is shooting at the virus that is on patrol. If the player is within the virus's patrol range, the virus will collide with the player. If the virus hits the player, the player will lose health.

- The logic of the enemy's attack:
Standard viruses:
It will detect players within a certain radius from its location. If it detects a player, it will follow the player. Players can try to escape. If the player goes beyond the radius within which the virus is pursuing them, the virus will stop chasing them. The virus will stop.
Candy Monster:
At the beginning, the boss will pause for five seconds to allow the player to complete the dialogue and obtain the buff that increases the shooting speed. Then the boss will detect the players within the radius and apply the armor upgrade to them. The boss will rush towards the player at high speed. If the player is hit by the boss, they will lose health. After the collision is completed, the boss will return to its original position and prepare for the next collision.

- collect: The player searches for their allies scattered across the map to learn the details and receive responses and benefits.

- Health system: The player's health system has 10 points and can withstand 10 attacks.Each time you recover health from an ally, you will regain a small amount ( 1/10) of health points
                 When the enemy's health bar is completely depleted, the enemy will disappear (die)

## Art and Audio

### Art Style

The cartoon style is semi-realistic, with glowing viruses and organs featuring organic textures. The contrast between the enemy and the environment is strong. The colors are bright and the contrast is high, making the picture not seem overly bloody. At the birth point, we call it a capsule landing point. It is where the robot army lands. The setting is somewhat like that in "StarCraft", where everyone lands from high up. The lake next to the landing point is blood, adding to the players' sense of calm. When designing the forest, we designed the bronchi as a world tree and smoothed out the material and model of the tree to make it look less bloody and scary. Additionally, we added particle effects in the forest. These bubbles simulate the air in the lungs and also simulate the fog in the forest, making the forest more realistic. In the design of the virus, we presented them in a cartoon-like form and changed their colors through the effect of the shader. Finally, the Heartland is mainly a place for players to fight against the boss, so no decorations were added.

![blood lake](image/bloodlake.png)
![forestoflungs1](image/forestoflungs1.png)
![heartland](image/heartland.png)

![enemy 1](image/enemy1.png)
![enemy 2](image/enemy2.png)
![enemy 3](image/enemy3.png)
![enemy 4](image/enemy4.png)
![enemy group](image/emygroup.png)

### Colours

- Darkreds for the main world: Because it is within the human body, our world is mostly filled with red. At the beginning of the design, we were worried that all the colors would be red and it would be very boring. So we added a medieval village of humans to simulate that this was the village of the cells but it had been occupied by viruses. In the second level, the lung-leaf forest, we added white fog and a flesh-colored world tree as well, in order to prevent the entire world from looking all red.
![Ground](image/Ground.png)
- white room for the Tutorial: The white color of the tutorial is based on the fact that laboratories in the real world are all white.
![Tutorial1](image/Tutorial1.png)
![Tutorial2](image/Tutorial2.png)

### Sound & Music

The game’s audio design aims to enhance immersion within the microscopic biological world while maintaining a sense of futuristic technology.

Background Music (BGM)

- Intro Theme: From Pixabay – Kevin MacLeod Collection.
- Used during the start menu and tutorial to create a calm, scientific atmosphere.
- Battle Theme: Pixabay – Battle of the Dragons.
- Plays when enemies appear or combat begins, increasing player tension and engagement.
- Victory Theme: Pixabay – Level Up Success.
A custom BGMManager script handles automatic transitions between these tracks based on scene state, such as entering combat or finishing the tutorial.

Sound Effects

- Gunfire: From Envato Elements, Triggered by player shooting events, synchronized with the weapon’s muzzle flash.
- Damage Feedback: Short impact and electronic distortion sounds indicate the player being hit, paired with a red overlay visual cue.

Implementation

All sounds were managed through Unity’s AudioSource components, controlled by scripts to:
Adjust volume and priority dynamically.

Prevent overlapping through single-channel playback.

Transition seamlessly across different game states (tutorial, battle, victory).

Volume balancing and fade-in/out effects were fine-tuned for clarity and immersion.

## User Interface

### In-game UI

- Health Point (robot durability).

![healthUI](image/healthUI.png)

### Menus

- Start
![Start](image/start.png)
- Pause
![Paused](image/paused.png)
- win
![end](image/end.png)

## Tools

Communication: Discord for daily chat

Version Control: GitHub

### **Timeline**

| Week | Major Tasks | Details and Responsible Members
|------|--------------|----------------------------------
| **Week 7** | **Game Design Document (GDD)** | Finalised the initial concept of *Nano Defender*. Defined core gameplay loop, story outline, and target audience. Drafted preliminary map structure and game flow. *(All members collaboratively)*
| **Week 8** | **Project Setup and Core Systems** | Established Unity project, GitHub version control, and initial prefabs. Implemented first-person controller using Unity Starter Assets. Created prototype scripts for shooting, enemy, and health systems. *(Adam Chen — system logic & scripts; YUJIAN WANG -Game concept design; Yudong Luan - scripts)*
| **Week 9** | **Gameplay Development** | Implemented enemy AI behavior, player-enemy interaction logic, and health system. Built the tutorial area with interactive prompts and event triggers. Created and tested spawn and teleportation logic. *(Adam Chen — programming & tutorial map; Yujian Wang — environment setup; Yudong Luan — enemy design)*
| **Week 10** | **Art, Sound, and UI Implementation** | Integrated sound effects and background music; developed BGMManager and sound controller scripts. Designed and implemented start, pause, and end menus with working buttons. Added in-game UI such as health bar and hit overlay. *(Adam Chen — full implementation of sound and UI systems; Yujian Wang - Map editing, level design; Yudong Luan - Shaders and Particle Systems)*
| **Week 11** | **Testing and Balancing** | Conducted internal testing of player control, shooting mechanics, and enemy AI. Adjusted BGM transitions, fixed teleportation and tutorial bugs, and optimized overall performance. *(Adam Chen — debugging & optimization; Yujian Wang — hold the evaluation take the note and data; Yudong Luan - wrote the evaluation plan)*
| **Week 12** | **Finalization and Deployment** | Polished environment visuals, added final dialogue and boss sequence. Configured and deployed the WebGL build. Verified functionality of all scenes and menus for final submission. *(Adam Chen — build & deployment; Yujian Wang — finish uploud GDD and check the team doc; Yudong Luan - wrote the evaluation report and shader part in report)*

#### Team submissions

- [x] Milestone 1 | Team Declaration ... due Monday 1 September, 5.00 pm Melbourne time
- [x] Milestone 2 | Game Design Document ... due Monday 15 September, 5.00 pm Melbourne time
- [x] Milestone 4 | Evaluation Demo ... due Monday 13 October, 5.00 pm Melbourne time
- [x] Milestone 5 | Gameplay Video ... due Monday 20 October, 5.00 pm Melbourne time
- [x] Milestone 6 | Final Submission ... due Wednesday 5 November, 5.00 pm Melbourne time

#### Individual submissions

- [x] Milestone 3 | Team Member Evaluation 1 ... due Thursday 25 September, 5.00 pm Melbourne time
- [x] Milestone 7 | Team Member Evaluation 2 ... due Friday 7 November, 5.00 pm Melbourne time
- [ ] Milestone 8 | Team Feedback Reflection ... due Sunday 9 November, 5.00 pm Melbourne time
