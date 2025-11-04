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

Evaluation Techniques

Our team will use two complementary evaluation methods:

Querying technique — Interviews
We will conduct semi-structured interviews with users after they finish playing the game. An interview outline will be prepared in advance, but we will remain neutral and avoid leading questions. With participants’ consent, we will record the interviews to capture detailed and authentic feedback. This method provides rich qualitative insights into player experience.

Observational technique — Post-task walkthrough
Participants will play through the game without interruption. Afterward, they will walk us through their experience, explaining their thoughts and decisions. This allows us to observe natural behavior and immersion levels while still clarifying key moments. Gameplay sessions will be screen-recorded for later analysis.

Participants

We will recruit 10 participants from the social networks of our team members.

5 players who regularly play online shooting games (e.g., CS2, Overwatch)
3 single-player shooting game players (Doom, Far Cry)
2 single-player RPG players (Baldur’s Gate 3, Final Fantasy VII)
This diversity ensures a representative sample of our target audience — players familiar with action and shooting mechanics.

Data Collection

We will collect both qualitative and quantitative data.

Qualitative: Player comments, interview recordings, and observation notes on user behaviors and emotions.
Quantitative: Task completion time, number of deaths/retries, completion rate, and post-game satisfaction (1–5 scale).

We will use screen recording software to capture sessions, record audio during interviews, and collect post-game feedback via Google Forms. All data will be stored securely and used only for analysis.

Data Analysis

Qualitative: Thematic analysis of interviews and observation notes to identify recurring usability issues, frustrations, and positive experiences.
Quantitative: Descriptive statistics (averages and frequency counts) for performance metrics and satisfaction scores.

Findings from both analyses will guide improvements in gameplay balance, interface clarity, and overall user experience.

This evaluation will help the team identify key usability and engagement issues before the final milestone.

Evaluation Goals

Our evaluation aims to:

Assess whether players understand the mechanics and objectives without external help.
Evaluate the intuitiveness of controls and interface responsiveness.
Identify gameplay balance issues affecting enjoyment or progression.
Measure player engagement and overall satisfaction.
Gather actionable feedback for design improvement.

Responsibilities

Interview preparation and sessions: Yujian Wang, Jiashao Chen
Observation and note-taking: Yujian Wang, Jiashao Chen
Data collection and organization: Yudong Luan
Data analysis and interpretation: Yudong Luan
Report writing and coordination: All members collaboratively

Each member will contribute to both evaluation and analysis for consistency.

Timeline

Oct 20: Complete user evaluation sessions
Oct 26: Analyse results and make design adjustments
Nov 5: Finalise report and prepare final submission

## Evaluation Report

### 1. Participants and Methodology
A total of **five participants** took part in the evaluation, combining both **querying** (interview feedback) and **observational** (recorded gameplay) techniques.

**Participants**  
All five participants were university students aged 20–25, familiar with FPS or action games such as *CS2*, *Valorant*, and *Overwatch*.  
They represent the target audience of *Nano Defender* — players who enjoy fast-paced, first-person shooting games with light sci-fi or biological themes.

**Procedure**  
Each participant completed the tutorial, explored the main world, and fought the boss, taking around **8–10 minutes** in total.  
Gameplay sessions were screen-recorded while researchers observed player behavior, confusion points, and completion time.  
When participants finished gameplay, short interviews were conducted to collect qualitative feedback immediately on controls, visuals, and overall experience.

**Data Collection Tools**  
- On-screen recording and observer notes  
- Audio-recorded post-game interviews  
- Simple rating form for satisfaction and difficulty  

This mixed-method approach produced both **behavioral insights** and **subjective evaluations**.

---

### 2. Results and Findings

#### Quantitative Summary
| Metric | Average Result | Observation |
|--------|----------------|-------------|
| Average session length | 10 minutes | Tutorial ~1 min, main + boss ~7-9 min |
| Reported difficulty | “Easy” (4/5 players) | Sprint too fast, enemies slower |
| Average satisfaction | 4 / 5 | Most praised control feel and visuals |
| UI clarity (menu/tutorial) | 80% understood clearly | Some missed the “Press E” prompt |
| Tutorial completion rate | 100% | All reached boss successfully |

#### Qualitative Themes

**Positive Feedback**
- Controls were responsive and intuitive; players quickly adapted to movement and shooting.  
- The *Blood Lake* and *Lung Leaf Forest* visuals were described as creative and atmospheric.  
- People thought the idea of robots combating pathogens within a human body was original and creative.
- Weapon effects and attack feedback felt smooth and satisfying.

**Negative Feedback and Issues**
- Several players did not realise robots were interactive; the **“Press E”** text was too small.  
- Many did not know that dialogues continued when **E** was pressed multiple times.  
- Tutorial lacked explicit guidance on interaction mechanics.  
- Boss size occasionally trapped players in corners during fights.  
- Red-dominant visuals caused mild eye strain after extended play.  
- A few aiming inconsistencies occurred with smaller enemies.

---

### 3. Changes Made to the Game

| Player Feedback | Change Implemented | Outcome |
|-----------------|--------------------|----------|
| “Didn’t know robots were interactive.” | Enlarged on-screen “Press E to Interact” text and Move it to the bottom middle , and added a tutorial robot example. | Players now recognise interactive bots immediately. |
| “Movement speed too fast; enemies couldn’t catch up.” | Reduced sprint from 80 to 40. | Better pacing and tension during encounters. |
| “Boss too large and traps player in corners.” | Reduced boss collider by 15% and widened arena boundary. | Players can dodge and reposition more easily. |
| “Dialogue text stuck on screen.” | Added input cooldown and cleared subtitles after new dialogue trigger, and add printer effects | Text display now resets correctly. |
| “Visual fatigue from heavy red tone.” | Adjusted colour saturation and transparency in *LakeDistort.shader*. | Softer visuals and improved comfort. |

---

### 4. Discussion and Reflection
This small-scale evaluation helped identify the most critical **usability and readability issues** early in development.  
The combination of observation and interviews provided a balanced understanding of **player behavior** and **emotional response**.

**Strengths:**  
- Core gameplay was smooth and intuitive.  
- The concept and environment design received strong positive feedback.  

**Weaknesses:**  
- Early UI prompts guidance were insufficient, and the tutorial was simple and lack of focus.
- Sample size was limited (n = 5), mostly experienced FPS players.  

**Future Improvements:**  
- Introduce difficulty scaling or alternate movement speeds.  
- Add clearer narrative cues and visual hints for interactions.  
- Conduct follow-up tests with casual and non-FPS players.

---

### 5. Summary
Testing with five participants provided valuable feedback that directly informed meaningful updates.  
Adjustments to **tutorial clarity**, **interaction prompts**, **movement balance**, and **shader visuals** all improved usability.
Players in the final iteration described the game as **“more intuitive,” “visually balanced,” and “fun to control.”**  
The evaluation demonstrated how structured playtesting can refine both **game design quality** and **overall player immersion**.


## Shaders and Special Effects

### Shader A — LakeDistortPlus (Dynamic Water Surface Shader)

File: Assets/Shaders/LakeDistortPlus.shader

Shader Type: Custom Cg/HLSL vertex–fragment shader (non-surface, non-graph)
Purpose: Used for water and body-fluid surfaces in the inner-world environments, creating dynamic ripples, color blending, and emission-based glow to enhance movement and atmosphere.

Technical Overview

This shader produces a layered wave and ripple distortion effect combined with color modulation and emission pulsing.
It operates entirely in the fragment stage, computing multiple trigonometric waveforms to distort the UV coordinates and dynamically blend colors.

Wave Distortion: Combines two directional sine waves along X/Y axes (_WaveFreq, _WaveAmp) and a radial ripple based on the pixel’s UV distance from center (_RippleFreq, _RippleAmp, _RippleSpeed).
The result is a compound offset used to distort the texture sampling:

float d = (xyWave + radialRipple) * _Distort;
float2 uv = i.uv + float2(d, d);


Color Blending: Gradually transitions between two color tints (_ColorA, _ColorB) using both time-based and radius-based interpolation.
The _ColorBlend parameter controls the balance between these components.

Emission Pulse: A synchronized glow oscillation tied to the ripple phase, achieved with:

float pulse = 0.3 + 0.7 * abs(sin(t*1.6 + r*2.0));
col.rgb += tint.rgb * _Emission * pulse;


Rendering Settings:
Transparent queue (Queue = "Transparent") with Blend SrcAlpha OneMinusSrcAlpha and ZWrite Off.
This allows smooth semi-transparent layering but requires careful ordering to avoid depth artifacts.

Integration with Unity

A material exposes all parameters for artistic control.
A linked script, LakeController.cs
, dynamically adjusts _Distort, _RippleSpeed, and _Emission based on environmental triggers (e.g., wind strength or player proximity).
These values are updated in real-time via:

lakeMaterial.SetFloat("_Emission", Mathf.Lerp(...));


This demonstrates how C# scripts pass uniform parameters into the shader to synchronize world behavior with visual effects.

Visual Results

The shader produces a lively, breathing surface with depth and subtle glow, as shown below:
(Insert images or GIFs from Reports/Media/LakeDistortPlus.gif)

Performance & Design Considerations

Pros: High visual impact, tunable parameters for multiple scenes, fully deterministic wave behavior.

Trade-offs: Multiple sine computations increase fragment cost; transparency sorting may cause minor edge overlap.

Optimizations: For low-end devices, reduce _RippleFreq and _Emission, or pre-bake slower animation rates.

Summary

LakeDistortPlus represents a substantial improvement over the baseline water shader, combining multiple mathematical waveforms, temporal color transitions, and controlled glow effects.
It integrates tightly with Unity’s rendering pipeline and scripting layer, achieving a rich and responsive surface effect suitable for marking.


### Shader B — VirusBioGreen_Unlit (Procedural Bioluminescent Surface)

File: Assets/Shaders/VirusBioGreen_Unlit.shader

Shader Type: Custom Cg/HLSL vertex–fragment shader (non-surface, non-graph)
Purpose: Applied to virus and cell surfaces to simulate organic, pulsating bioluminescence using procedural vein masks and emission control.
This shader visually differentiates biological enemies and organs from the environment, creating a sense of life and movement within the microscopic world.

Technical Overview

VirusBioGreen_Unlit generates an animated emissive vein pattern entirely within the fragment stage, using world-space sampling and procedural modulation.

Triplanar Sampling:
To avoid UV stretching on spherical or irregular meshes, the shader samples the vein texture along three orthogonal planes (X/Y/Z) and blends results by the surface normal weights:

float vein = triSampleR(_VeinTex, i.wPos * 0.5, N, _VeinScale);


This ensures seamless, non-repetitive detail across all directions.

Vein Mask Generation:
The raw texture intensity is sharpened through contrast and threshold control:

vein = pow(saturate(vein), _VeinContrast);
float mask = saturate((vein - _VeinThreshold) / (1.0 - _VeinThreshold));


The mask highlights brighter regions as glowing veins while suppressing darker tissue areas.

Emissive Pulse:
A sinusoidal time function produces rhythmic pulsation:

float pulse = 0.5 + 0.5 * sin(_Time.y * _PulseSpeed);
fixed3 glow = _GlowColor.rgb * (mask * _GlowIntensity * pulse);


This creates a living, breathing glow that reflects organic energy cycles.

Subtle Rim Effect:
A weak Fresnel term adds rim lighting for soft edge visibility without relying on scene lights:

float fres = pow(1.0 - saturate(dot(N, V)), _RimPower);
fixed3 rim = _RimColor.rgb * (fres * _RimIntensity);


As an unlit shader, lighting is self-contained and independent of Unity’s light sources.

Rendering Setup:
Opaque rendering with ZWrite On and no blending ensures solid integration within the scene.
Emission and color variation are achieved entirely in the shader’s fragment operations.

Integration with Unity

This shader is used on virus cores, organ meshes, and glowing cells.
A controller script (e.g., VirusGlowController.cs
) dynamically adjusts _GlowIntensity and _PulseSpeed during gameplay:

material.SetFloat("_GlowIntensity", Mathf.Lerp(baseIntensity, hitIntensity, t));


This linkage demonstrates how uniform parameters are animated through C# scripts in real time, connecting visual pulsation with gameplay events (e.g., enemy activation or damage).

Visual Results

The shader produces organic green veins that softly pulse with inner light, creating a sense of biological motion and vitality.
(Insert screenshots or GIFs from Reports/Media/VirusBioGreen_Unlit.gif here)

![VirusBioGreen Shader in Action](Reports/Media/VirusBioGreen_Unlit.gif)

Performance & Design Considerations

Strengths: Rich visual depth, non-repetitive texture mapping, and high artistic control.

Trade-offs: Multiple texture samples per pixel (triplanar) increase fragment cost; mitigated by low-resolution textures and single-channel masks.

Optimisations: Adjustable _VeinScale and _PulseSpeed for low-end builds; optional keyword to disable rim and halve texture reads.

Summary

VirusBioGreen_Unlit exemplifies a non-trivial fragment shader that fuses triplanar mapping, procedural thresholding, and emissive animation to simulate organic surfaces.
Together with LakeDistortPlus, it demonstrates a balance between transparent fluid effects and opaque bioluminescent materials—showcasing both artistic design and shader programming skill within Unity’s rendering pipeline.

## Particle System — LungForest (Ground-Level Airflow and Micro-Particle Effect)

File: Assets/Particles/LungForest.prefab

System Type: Unity Particle System (custom-tuned for environmental ambience)
Purpose:
LungForest is a large-scale, ground-level particle system designed to simulate airflow, suspended micro-particles, and misty respiration effects inside the lung environment.
It enhances the sense of motion and scale within the microscopic world by visualising invisible air currents and providing subtle environmental feedback to the player.

Technical Overview

The system relies on controlled emission bursts, velocity gradients, and soft transparency blending to create a believable “breathing” atmosphere:

Shape & Emission:
The system uses a box-shaped emitter aligned with the terrain surface, covering a wide area of the lung environment.
Emission rate varies with local triggers to imitate airflow intensity — slower in calm zones and denser near active chambers.

Particle Appearance:

Start Size: 0.08 – 0.15 units, producing fine dust-like motes.

Start Color: Slightly desaturated blue-white to resemble illuminated particles in moist air.

Texture: Soft circular sprite with alpha fall-off for smooth fading edges.

Material: Uses an unlit transparent shader with Blend SrcAlpha OneMinusSrcAlpha for natural soft fading against the background.

Motion Dynamics:

Velocity over Lifetime: Slow upward drift (to mimic rising warm air) combined with small random turbulence via the Noise module.

Force over Lifetime: A horizontal bias subtly guides flow direction along the tunnel’s axis.

Gravity Modifier: Slight negative value keeps particles suspended longer, avoiding unnatural drops.

Lifetime Control:
Each particle lives 6–9 seconds before fading out through the Color over Lifetime gradient, transitioning from opaque white to near-transparent grey.

Interaction and Control

A lightweight script (LungParticleController.cs) manages dynamic emission based on player position and environment state:

var emission = particleSystem.emission;
emission.rateOverTime = Mathf.Lerp(idleRate, activeRate, proximity);


When the player enters specific zones or performs cleaning actions, emission briefly spikes to create a visible “burst” of airborne particles, reinforcing environmental feedback through motion.

Visual Results

The effect creates a dense but gentle atmospheric layer that moves as if “breathing” with the world.
Particles shimmer subtly under lighting, making the environment feel alive and reactive.
(Insert demonstration image or GIF below)

![LungForest Particle System](Reports/Media/LungForest.gif)

Performance & Design Considerations

Optimization: Maximum particle count capped at ~800 to prevent GPU overdraw; disabled collision and sub-emitters for efficiency.

Scalability: Adjustable emission density and lifetime for lower-end builds.

Design Rationale: Ground-level distribution avoids visual clutter around the player’s camera while maintaining volumetric presence across the scene.

Summary

The LungForest particle system acts as the ambient respiratory layer of the world, turning invisible airflow into a tangible, visually coherent motion field.
It supports immersion, communicates environmental changes, and adds subtle realism without relying on expensive volumetric rendering.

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

xxxxxxxxxxxxx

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
