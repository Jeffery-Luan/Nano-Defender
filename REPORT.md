# Project 2 Report

Read the [project 2
specification](https://github.com/feit-comp30019/project-2-specification) for
details on what needs to be covered here. You may modify this template as you
see fit, but please keep the same general structure and headings.

Remember that you should maintain the Game Design Document (GDD) in the
`README.md` file (as discussed in the specification). We've provided a
placeholder for it [here](README.md).

## Table of Contents

- [Evaluation Plan](#evaluation-plan)
- [Evaluation Report](#evaluation-report)
- [Shaders and Special Effects](#shaders-and-special-effects)
- [Summary of Contributions](#summary-of-contributions)
- [References and External Resources](#references-and-external-resources)

## Evaluation Plan

### Evaluation Techniques

Our team will use two complementary evaluation methods:

**Querying technique — Interviews**  
We will make interviews with users after they finish playing *Nano-Defender*. An interview outline will be prepared in advance, but we will remain neutral and avoid leading questions. We will record the interviews to get detailed feedback. This method provides rich qualitative insights into player experience with participants’ consent.

**Observational technique — Post-task walkthrough**  
Participants will play through the game without interruption. After that, they will share their experience with us, explaining their thoughts. We will also note players’ nonverbal reactions such as hesitation or confusion during the gameplay. Gameplay sessions will be screen-recorded for later analysis.

---

### Participants

We will recruit **10 participants** from the social networks of our team members, aged **18–25**, each with at least **3 years of gaming experience**.

- 5 players who regularly play online shooting games (*CS2, Overwatch*)  
- 3 single-player shooting game players (*Doom, Far Cry*)  
- 2 single-player RPG players (*Baldur’s Gate 3, Final Fantasy VII*)  

This diversity ensures a representative sample of our target audience — players familiar with action and shooting mechanics.

---

### Data Collection

We will collect both **qualitative** and **quantitative** data.

- **Qualitative:** Player comments, interview recordings, and observation notes on user behaviors and emotions.  
- **Quantitative:** Task completion time, number of deaths/retries, completion rate, and post-game satisfaction (1–5 scale).

We will use screen recording software to capture sessions, record audio during interviews, and collect post-game feedback via Google Forms. All data will be stored securely and used only for analysis.

---

### Data Analysis

- **Qualitative:** Thematic analysis of interviews and observation notes to identify recurring usability issues, frustrations, and positive experiences.  
- **Quantitative:** Descriptive statistics (averages and frequency counts) for performance metrics and satisfaction scores.

Findings from both analyses will guide improvements in gameplay balance, interface clarity, and overall user experience.

This evaluation will help us identify key usability issues and gameplay bugs before the final submission.

---

### Evaluation Goals

Our evaluation aims to:

- Assess whether players understand the mechanics and objectives without external help.  
- Evaluate the intuitiveness of controls and interface responsiveness.  
- Identify gameplay balance issues.  
- Measure player engagement and overall satisfaction.  
- Collect feedback for design improvement.

---

### Timeline

- **Oct 20:** Complete user evaluation sessions  
- **Oct 26:** Analyse results and make design adjustments  
- **Nov 5:** Finalise report and prepare final submission  

---

### Responsibilities

- **Interview preparation and sessions:** Yujian Wang, Jiashao Chen  
- **Observation and note-taking:** Yujian Wang, Jiashao Chen  
- **Data collection and organization:** Yudong Luan  
- **Data analysis and interpretation:** Yudong Luan  
- **Report writing and coordination:** Yudong Luan  

## Evaluation Report

### Evaluation Overview
To evaluate **Nano-Defender**, we followed the plan outlined in Milestone 4 using two methods, **interviews** (querying) and **post-task walkthroughs** (observational). Each method recruited five different participants, giving us a total of ten players aged 18–25, all with at least three years of gaming experience. Most were familiar with FPS or RPG titles such as *CS2*, *Overwatch*, and *Final Fantasy VII*.

The main objectives were to understand how easily players could learn the controls, whether they felt immersed in the environment, and how well the gameplay mechanics and balance supported engagement.

---

### Methodology

**Querying — Interviews**  
After playing the game, participants joined short semi-structured interviews. Questions covered first impressions, gameplay, environment, immersion, and suggestions for improvement. Conversations were recorded (with consent) and later transcribed for analysis with sepcific themes.

**Observational — Post-Task Walkthroughs**  
Five other participants were observed while playing from the tutorial, the spawn to the boss stage. We took notes on confusion points, repeated mistakes (bugs), body language, and nonverbal cues such as hesitation or frustration. Each session was screen-recorded for later review.

---

### Key Findings

#### 1. Tutorial and Guidance
Across both methods, players reported that the **tutorial was helpful** for understanding shooting and movement but **lacked clarity on interaction mechanics**.  
- Several players didn’t realise that robots could be interacted with or that pressing **E** multiple times continued the dialogue.  
- Some missed the back-spawn robot entirely and therefore lost access to early buffs.  
- A few participants mentioned that the **“Interact” prompt text was too small** and easy to overlook.

**Improvements made:**  
- Increased the on-screen prompt size and contrast.  
- Added an early pop-up hint about repeated **E** presses, also emphasize **E** press at the tutorial.
- Adjusted tutorial flow.

#### 2. Controls and Difficulty
Most players found the **controls intuitive** and similar to common FPS titles. However, several noted that the **movement speed when holding Shift was too fast**, allowing them to outrun viruses easily.  

**Improvement made:** Reduced sprint speed by 15% and slightly increased enemy pursuit range.

#### 3. Environment and Level Design
Feedback showed that the **map layout was mostly clear**, though one participant was confused by an open path without fences and assumed it was a valid route.  
- Some noticed minor clipping or surface gaps.  
- A few mentioned that the **predominant red color tone** caused a little unconfortable.

**Improvements made:** Added invisible colliders to block unintended paths, softened color saturation in the Lung Forest, and refined terrain collisions.

#### 4. Combat Feedback and Enemies
Participants generally liked the **shooting feel and effects**, but several mentioned that **enemy reactions lacked impact** or that **hit detection sometimes failed** in the lung forest.

**Improvements made:** Modified particle impact feedback and improved collider alignment for enemies.

#### 5. Immersion and Theme
Most players praised the **concept of fighting viruses inside the human body**, calling it “unique” and “interesting.”  
However, a few felt that certain **village assets didn’t visually match the human-body theme**, which slightly broke immersion.

**Improvements made:** Adjusted lighting and added more bio-inspired assets (e.g., vein-like textures and animated organ props) to strengthen thematic coherence.

---

### Quantitative Summary

| Metric | Average | Notable Range |
|:--|:--|:--|
| Tutorial completion time | 3 min 15 s | 2 min 30 s – 5 min 30 s |
| Deaths per run | 2–3 | Some none, some 5+ |
| Overall satisfaction (1–5 scale) | 4.2 | 3.5 – 4.8 |
| Reported difficulty | “Easy – Moderate” | 7/10 players said “easy” |
| Major confusion rate (missed tutorial interaction) | 60% before fix → 10% after fix |

---

### Outcomes and Reflection
After applying these adjustments, internal re-testing showed smoother tutorial progression and clearer feedback loops. Players in the second round of mini-tests could consistently complete the tutorial without external help.

This evaluation process helped us uncover several small but impactful usability issues, mainly around **interaction clarity and movement balance**, which we successfully fixed before the final submission.

---

### Conclusion
Through a mix of interviews and observational walkthroughs, we gained valuable insights about how players perceive **Nano-Defender**. Most participants found it interesting, visually distinctive, and easy to control, while highlighting improvement areas in **interaction prompts, pacing, and immersion**. The iterative changes made based on this feedback significantly improved the gameplay and overall polish before the final release.

> Overall, the evaluation confirmed that *Nano-Defender* delivers an engaging and visually coherent experience, and the structured testing cycle helped the team align design and technical refinement effectively.



## Shaders and Special Effects

### Overview

We created two custom Cg/HLSL shaders scripts LakeDistort and VirusBioGreen_Unlit, and a particle system LungForest Spores. All of them are designed to provide a vivid and alive world in the Nano-Defender, while also offloading some visual processing from the CPU to the GPU. These shaders are used in different parts of the game: LakeDistort gives the inner body fluids a dynamic breathing surface, VirusBioGreen_Unlit makes virus entities glow and pulse like living organisms, and Lung Forest Spores simulated a polluted lung.

---

### Shader 1 — LakeDistort

**File:** [`Assets/Shaders/LakeDistort.shader`](./Assets/Shaders/LakeDistort.shader)  
**Used in:** Inner-body lakes and liquid surfaces  


![LakeDistort Shader Preview](./image/bloodlake.png)  
*A ripple and glow effect applied on the body fluid surface.*

This shader creates a **soft water-like distortion** that makes the liquid areas feel more reactive and alive. It distorts UV coordinates using a sine wave combined with time, simulating gentle ripples. The shader also adds a glowing pulse effect to make the surface shimmer as if it’s full of microscopic energy.

---

#### Technique

**Vertex Stage:** Standard vertex transformation using (`UnityObjectToClipPos`).

**Fragment Stage:** Applies sinusoidal UV distortion:

float w = sin((i.uv.x + _Time.y * _Speed) * 10) * 0.02;
float2 uv = i.uv + float2(w, w) * _Distort;

Then multiplies by a tint color and adds a time-based emission pulse using:

float pulse = abs(sin(_Time.y * 1.5));
col.rgb += col.rgb * _Emission * pulse * 0.5;

---

#### Parameters and Usage

_Speed controls wave speed

_Distort changes distortion strength

_Emission and _Alpha adjust glow and transparency

These properties are tuned in the material editor, and can be adjusted dynamically through C# if we want to sync with gameplay states (e.g. boss phases or player damage).

---

#### Result

The shader makes static textures move and glow smoothly without using animated textures or extra CPU logic. It gives the player the sense that the environment itself is real and alive, which fits our microscopic world theme.

### Shader 2 — VirusBioGreen_Unlit

**File:** [`Assets/Shaders/VirusBioGreen_Unlit.shader`](./Assets/Shaders/VirusBioGreen_Unlit.shader)  
**Used in:** Virus enemies

![VirusBioGreen Shader Preview](./image/enemy4.png)  

This shader focuses on biological glowing veins and pulsing lights, inspired by bioluminescent cells. It uses triplanar mapping to project a tileable vein texture on any surface without needing specific UVs, which works well for irregular virus models.

---

#### Technique

Triplanar vein sampling: Projects a texture from three axes and blends them by surface normal.

**Glow effect:** Adds a rhythmic pulse controlled by _Time and _PulseSpeed, giving a breathing look.

**Rim lighting:** Adds a soft unlit rim around edges for readability and depth.

The core of the vein calculation:

float vein = triSampleR(_VeinTex, i.wPos * 0.5, N, _VeinScale);
vein = pow(saturate(vein), _VeinContrast);
float mask = saturate((vein - _VeinThreshold) / max(1e-3, 1.0 - _VeinThreshold));

---

#### Parameters and Usage

_GlowIntensity, _PulseSpeed control the rhythm and brightness

_RimPower, _RimIntensity define the edge glow softness

_VeinScale and _VeinContrast adjust texture sharpness

These are exposed as material sliders so designers can easily tweak per-enemy looks.

---

#### Result

The result is a glowing, pulsating green organism that feels reactive and threatening. Because it’s unlit, the shader renders efficiently, which helps maintain frame rate during scenes with many enemies.

---

### Particle System — LungForest Spores

**Locate:** `Assets/Scenes/GameScene.unity → LungForest/ForestFog (10)`


![LungForest Spores Preview](./image/forestoflungs3.png)  

This particle system creates a soft floating mist that spreads through the Lung Forest area. It represents microscopic spores drifting slowly in the air, helping the scene feel more humid and alive. The effect is subtle but constant, forming a calm “breathing” motion around the red trees and fences.

---

### Key Attributes

**Shape:** Box emitter (1 × 0.02 × 1), emitting from the Volume to fill a thin layer close to the ground.
A small random position offset (0.3) avoids perfect repetition.

**Emission:** Steady emission rate of 5 particles per second, no bursts.

**Particle Lifetime:** Around 8 seconds per particle, giving a continuous and gentle flow.

**Speed & Size:** Very slow movement (0.05) and small start size (0.3), matching the low-gravity atmosphere of the lung interior.

**Noise:** Low-frequency noise (0.5) with soft damping makes each particle slightly drift and sway, like being carried by invisible air currents.

**Renderer:** Billboard mode using an Unlit translucent material (ParticlesUnlit), which keeps lighting simple and consistent under all camera angles.

---

#### Design Rationale

The system aims for light, organic motion, like pollen or spores floating under red lung trees.
The slow random drift makes the area feel deeper and more atmospheric, without distracting the player.
Because the system loops and runs entirely on the GPU, it gives a rich ambient effect with minimal CPU cost.

---

#### Result

When viewed in-game, the spores gently move across the slopes, catching the soft lighting from nearby shaders.
They blend smoothly with the LakeDistort reflections and the glowing VirusBioGreen enemies, tying the whole microscopic world together into one continuous environment.

---

## Summary of Contributions

Adam Chen — Personal Contribution

I was primarily responsible for the entire scripting and system implementation of our game project. I developed all the core gameplay and management scripts, including the FPS controller, health and damage system, enemy and enemy AI behavior, weapon system, UIManager, BGMManager, and all spawning and teleportation logic.

I implemented the first-person shooting mechanics, health system, background music playback and transitions, scene teleportation, robot interaction, and the tutorial transfer logic. These formed the foundation of the overall gameplay experience and system flow.

I independently designed and built the entire tutorial map, including the layout, interactive prompts, player spawn points, trigger events, and the return mechanism to the main map. I also participated in designing and adjusting the main map, particularly the teleportation points that connect different areas.

I handled all aspects of the sound system, from sourcing to implementation, including gunfire sounds, damage feedback, background music transitions, and victory music. In addition, I created all the in-game menus, such as the start menu, pause menu, tutorial menu, and hit-effect screen, and implemented all button interaction logic.

I was also responsible for scene organization and prefab management, preparing the enemy and ally bot prefabs used throughout the game. Furthermore, I handled the WebGL build process and deployment, ensuring the project could be successfully built and played in a web environment.

Finally, I participated in the visual design of the menu background and took charge of implementing the overall UI layout and integration in Unity.

Yujian Wang — Personal Contribution

I was mainly responsible for the map design of the earliest main levels of the game. I completed the modeling of the ground, the design of the village, the design of the heart, and the particle effects of the initial blood lake (but in the end, it was changed to a shader effect). I also designed the background story, the design of the lung-leaf forest, and its models (all the models in this project were found and imported by me). I updated the GDD, coordinated the work of team members (setting timelines for each person), conducted post-production testing (finding bugs, etc.) and tested the game, and also searched for test personnel. I also created the earliest concept diagram to help the team members better understand what we should produce.The main menu, pause and end icons were also provided by me.

Yudong Luan — Personal Contribution

During the Nano-Defender project, I mainly contributed to game mechanics, technical implementation, visual effects, gameplay video editing and report evaluation.
 
I implemented and optimised several core scripts, including Boss logic, interactinTrigger, and GunRayCast, to ensure the overall battlefield system was more natural and well-balanced. I added the whole world collider for deadbots, fences, and village objects to prevent clipping and abnormal interactions.
 
In the Interaction module, I wrote the scripts and dialogue with deadbots to make the player link with the Nano-Defender immersively.
 
At the visual design part, I wrote the shaders and designed the particle system at the Lung Forest independently.
 
Additionally, I led the writing of the Evaluation Report and compiled the data and observation records of 10 participants.
 
To summarise, I combined technical implementation and aesthetic design to strengthen the functionality and overall artistry of the Nano-Defender.

## References and External Resources

The following external assets and resources were used in the development of the project:
Robot Model: “360 Sphere Robot” — downloaded from [Sketchfab](https://sketchfab.com/3d-models/360-sphere-robot-a0bd28b7133648848427a5c27975611b).
This model was used as the main player character (nanobot) in the game.

Background Music (BGM):

Intro Theme: from [Pixabay – Kevin MacLeod Collection](https://pixabay.com/music/search/kevin%20macleod)

Battle Theme: [Pixabay – Battle of the Dragons](https://pixabay.com/music/search/battle%20of%20the%20dragons/?content_type=authentic)

Victory Theme: [Pixabay – Level Up Success](https://pixabay.com/music/search/level%20up%20success/?content_type=authentic)

These tracks were used for scene-based music transitions.

Sound Effects:
Gunfire sound effect sourced from [Envato Elements](https://elements.envato.com/gun-59PZ3QP?utm_source=mixkit&utm_medium=referral&utm_campaign=elements_mixkit_cs_sfx_tag_31JULY2024).

FPS Controller Package:
Unity’s official Starter Assets – [First Person Character Controller](:https://assetstore.unity.com/packages/essentials/starter-assets-firstperson-updates-in-new-charactercontroller-pa-196525#content)

model:
ground - [snow mountain](https://www.blenderkit.com/get-blenderkit/5032d11f-139e-4eee-bbd7-c741e4f15e30/)
Village - [Medieval Village](https://www.blenderkit.com/asset-gallery-detail/e726d35b-0666-4b84-b2ce-888edd481762/?query=category_subtree:scene+village+order:_score)
Bronchi - [Bronchi](https://sketchfab.com/3d-models/bronchi-collection-of-thunthu-ec147b3fe06a41689711710024c1342a)
tower - [tower](https://sketchfab.com/3d-models/kickelhahn-tower-weyeuTkdMADFF53EZq4U38mmx3P)
CountrySideFence - [CountrySideFence](https://sketchfab.com/3d-models/country-side-fence-8585e102c6104a6d90e823de83e73bbc)
Placebo Pill - [Pill](https://sketchfab.com/3d-models/placebo-pill-0fdcb7df01d34aeea01ed1758d629f34)
FenceandGate - [gate](https://sketchfab.com/3d-models/fence-and-gate-wood-20e6b190adaa47aa883c93b490bda791)
Campfire - [camp](https://sketchfab.com/3d-models/campfire-1f6834effb514d4c8a0fd34accb88251)
Om Nom - [candymonster](https://sketchfab.com/3d-models/om-nom-bc5863dfedb74e3c96c64962a622fbbd)
heart - [heart](https://sketchfab.com/3d-models/realistic-human-heart-3f8072336ce94d18b3d0d055a1ece089)


Materials:
ground - [bloodly](https://www.texturecan.com/details/137/) (materials for the ground)


Since none of our team members have any artistic background, all the pictures we used for the start and end of the project were generated by AI.

![Start](image/start.png)
![Paused](image/paused.png)
![end](image/end.png)


I simply made a request for the picture through AI, made a few minor adjustments, and obtained the photo.
![AI](image/AI.png)


After obtaining the images, I added them to the "UI Image" folder in Aeests.

and change their texture from default to the sprite(2D and UI)

finally, I put it into start, pause and gameover (children of the Canvas) in the Hierarchy  to be the UI image 
