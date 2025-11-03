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

TODO - see specification for details

## Shaders and Special Effects

TODO - see specification for details

## Summary of Contributions

Adam Chen — Personal Contribution

I was primarily responsible for the entire scripting and system implementation of our game project. I developed all the core gameplay and management scripts, including the FPS controller, health and damage system, enemy and enemy AI behavior, weapon system, UIManager, BGMManager, and all spawning and teleportation logic.

I implemented the first-person shooting mechanics, health system, background music playback and transitions, scene teleportation, robot interaction, and the tutorial transfer logic. These formed the foundation of the overall gameplay experience and system flow.

I independently designed and built the entire tutorial map, including the layout, interactive prompts, player spawn points, trigger events, and the return mechanism to the main map. I also participated in designing and adjusting the main map, particularly the teleportation points that connect different areas.

I handled all aspects of the sound system, from sourcing to implementation, including gunfire sounds, damage feedback, background music transitions, and victory music. In addition, I created all the in-game menus, such as the start menu, pause menu, tutorial menu, and hit-effect screen, and implemented all button interaction logic.

I was also responsible for scene organization and prefab management, preparing the enemy and ally bot prefabs used throughout the game. Furthermore, I handled the WebGL build process and deployment, ensuring the project could be successfully built and played in a web environment.

Finally, I participated in the visual design of the menu background and took charge of implementing the overall UI layout and integration in Unity.

Yujian Wang — Personal Contribution

I was mainly responsible for the map design of the earliest main levels of the game. I completed the modeling of the ground, the design of the village, the design of the heart, and the particle effects of the initial blood lake (but in the end, it was changed to a shader effect). I also designed the background story, the design of the lung-leaf forest, and its models (all the models in this project were found and imported by me). I updated the GDD, coordinated the work of team members (setting timelines for each person), conducted post-production testing (finding bugs, etc.) and tested the game, and also searched for test personnel.I also created the earliest concept diagram to help the team members better understand what we should produce.The main menu, pause and end icons were also provided by me.

## References and External Resources

TODO - see specification for details


