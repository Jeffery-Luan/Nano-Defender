# Project 2: Game Design and Development
**Participants:** This project is to be completed in groups of 3-4 people.

**Marks:** This project counts towards 60% of your marks for this subject.

**Due date:** Multiple submissions required; see the [schedule](#schedule) below.

## Schedule

This project is split into a number of milestones, each with its own deadline.
Milestones 1, 2, 4, 5 and 6 are team submissions, while Milestones 3, 7 and 8 are
submitted by each team member individually. All group members are expected to
partake fully in all team milestones.

#### Team submissions


- [Milestone 1 | Team Declaration](#milestone-1-team-declaration) ... due **Monday 1 September, 5.00 pm Melbourne time**
- [Milestone 2 | Game Design Document](#milestone-2-game-design-document) ... due **Monday 15 September, 5.00 pm Melbourne time**
- [Milestone 4 | Evaluation Demo](#milestone-4-evaluation-demo) ... due **Monday 13 October, 5.00 pm Melbourne time**
- [Milestone 5 | Gameplay Video](#milestone-5-gameplay-video) ... due **Monday 20 October, 5.00 pm Melbourne time**
- [Milestone 6 | Final Submission](#milestone-6-final-submission) ... due **Wednesday 5 November, 5.00 pm Melbourne time**

#### Individual submissions

- [Milestone 3 | Team Member Evaluation 1](#milestone-3-team-member-evaluation-1) ... due **Thursday 25 September, 5.00 pm Melbourne time**
- [Milestone 7 | Team Member Evaluation 2](#milestone-7-team-member-evaluation-2) ... due **Friday 7 November, 5.00 pm Melbourne time**
- [Milestone 8 | Team Feedback Reflection](#milestone-8-team-feedback-reflection) ... due **Sunday 9 November, 5.00 pm Melbourne time**

## Table of Contents
- [Assignment Brief](#assignment-brief)
  - [Overview](#overview)
  - [Requirements](#requirements)
  - [Development Tools](#development-tools)
  - [Accepting the Assignment](#accepting-the-assignment)
- [Milestones](#milestones)
  - [Milestone 1: Team Declaration](#milestone-1-team-declaration)
  - [Milestone 2: Game Design Document](#milestone-2-game-design-document)
  - [Milestone 3: Team Member Evaluation 1](#milestone-3-team-member-evaluation-1)
  - [Milestone 4: Evaluation Demo](#milestone-4-evaluation-demo)
  - [Milestone 5: Gameplay Video](#milestone-5-gameplay-video)
  - [Milestone 6: Final Submission](#milestone-6-final-submission)
  - [Milestone 7: Team Member Evaluation 2](#milestone-7-team-member-evaluation-2)
  - [Milestone 8: Team Feedback Reflection](#milestone-8-team-feedback-reflection)
- [Assessment](#assessment)
- [Report](#report)
  - [Evaluation plan](#evaluation-plan)
  - [Evaluation report](#evaluation-report)
  - [Shaders and Special Effects](#shaders-and-special-effects)
  - [Summary of Contributions](#summary-of-contributions)
  - [References and External Resources](#references-and-external-resources)
  - [Other Details](#other-details)
- [WebGL Builds](#webgl-builds)
- [Gradescope Submissions](#gradescope-submissions)
- [Late Submission Policy](#late-submission-policy)
    - [Team submissions](#team-submissions-1)
    - [Individual submissions](#individual-submissions-1)
- [Academic Honesty](#academic-honesty)
  - [Use of AI Tools (e.g., ChatGPT)](#use-of-ai-tools-eg-chatgpt)
  - [Unity Asset Store](#unity-asset-store)
  - [Credit where credit is due ...](#credit-where-credit-is-due-)
- [Resources and Help](#resources-and-help)


## Assignment Brief

### Overview

**The theme:** Miniature

This theme invites you to see the world from a much smaller point of view. In a miniature setting, everyday objects become giant landmarks, small spaces feel like huge worlds, and tiny details start to matter. Your game might take place in a tiny room, a bug’s-eye view of a garden, or a handcrafted model town. It could unfold inside a cluttered drawer, within the walls of a house, on the surface of a kitchen table during breakfast, or across the pages of an open pop-up book. You might set your game in a forgotten toy chest, a clockwork world hidden inside a wristwatch, a single leaf drifting through a puddle, or even a bustling micro-world inside a computer chip. Miniature encourages you to play with scale, explore close-up environments, and create simple but rich experiences that feel personal, playful, and full of wonder. Imagine boldly! 

You are tasked with designing a simple game. Your creation should address
the theme above, and be playable in a web browser. 

Some examples of games you could take inspiration from include (but are not limited to):
- Grounded
- Tinykin
- Unravel Two
- It Takes Two
- Little Nightmares 1 & 2
- Metamorphosis
- Toy Story 2
- Superland
- Pikmin Series
- The Room series

In the initial few milestones, your team will focus on the conceptual design
and initial prototype of your game. You'll come up with an initial concept,
design the basic mechanics, and the art style. This allows you to experiment
with and refine your game concept before heading into the more technical
development phase in the latter milestones. 

### Requirements

Although the premise, art style and mechanics of your game are up to your team
and creativity is strongly encouraged, there are some high level requirements
that must be adhered to:

- The game must be designed to address the _X_ theme as described
  previously.
- The game must be _single-player_ and simple enough in scope to be completed
  by the end of the semester. No more than 10 minutes of gameplay should be
  required to complete the game.
- The game must be designed to be played in a computer web browser (as a WebGL
  build).
- The game must be developed using [Unity 6.1.x](https://unity.com/releases/editor/archive) and tracked on GitHub (see
  [Development Tools](#development-tools) below).

This project must be completed in a group of 3-4 people. You can choose your
own team members, but **you must have a team by the first milestone deadline.**
Please attend lectures and workshops in the first couple of weeks to meet
others looking for group members, if you don't already know others in the
subject. 

Developing even a simple game is very challenging and time-consuming, so it's
important to develop a clear vision and a solid plan as a team. You'll need to
work together to ensure that everyone's ideas are heard and that the workload
is distributed fairly _from the start_. We strongly recommend that you seek out
team members who share similar ambitions and work ethics.

> [!IMPORTANT]
> All team members are expected to contribute equally, and you'll be asked to
> evaluate your team members at the end of both projects in this subject. See
> the [Team Member Evaluation](#milestone-4-team-member-evaluation) milestone
> for more details.

Before commencing work on the project, everyone in the team is expected to read
this specification document in full, including the [Assessment](#assessment)
section which provides details on our full set of expectations for this project
and how it will be marked.

### Development Tools

You'll be collaborating with your team via GitHub Classroom. The first workshop
of the semester (week 1) covers the basics of both Git and GitHub Classroom, so
ensure that you've completed it in full before starting work on the project.

Your game must be developed
with [Unity 6.1.x](https://unity.com/releases/editor/archive), using the template
provided in your team's repository as a starting point. A `.gitignore` is also
already included in the repository. All team members are expected to regularly
commit and push their contributions to GitHub. Note that the git commit history
may be used as evidence when considering individual contributions to the
project (i.e. in the event of a dispute).

> [!TIP] 
> Before beginning work on the project you should discuss strategies as a team
> for avoiding and resolving merge conflicts, as these can be a major source of
> frustration and wasted time.


## Milestone 1: Team Declaration
**Due: Monday 1 September, 5.00 pm Melbourne time (team submission)**

After you have formed a team of 3-4 people, set up an initial meeting and
complete the following steps together:
1. Come up with a **team name** and designate a **team leader**. The team
   leader is responsible for setting up the team on GitHub and submitting the
   project on each milestone deadline. We recommend that you choose a team
   leader who is comfortable with Git and GitHub. 
   
   To ensure compatibility with our grading systems, please only pick a team
   name that is alphanumeric characters, spaces, underscores and/or hyphens (no
   other special characters). Names should also be between 3 and 50 characters
   in length.

2. The **team leader** should accept the assignment on GitHub Classroom. The
   invite link can be found on the <a
   href="https://canvas.lms.unimelb.edu.au/courses/211701/assignments/565764">Milestone
   1 LMS page</a>. This creates a new private repository for your team.
3. Once the team has been created, **all other team members** should *join* the
   same team on GitHub Classroom, via the same invite link. This will
   automatically make them collaborators in the repository.
4. On behalf of the team, the **team leader** should add a single
   `metadata.json` file at the root of the template repository following the
   structure below. This file should be modified and committed to the `main` branch.

    ```json
    {
      "repoUrl": "https://github.com/feit-comp30019/2024s2-project-2-<REPLACE_ME>",
      "teamName": "Your Team Name",
      "teamMembers": [
        {
          "name": "Team Leader Name",
          "github": "leader-github-username",
          "email": "<leader_email>@student.unimelb.edu.au"
        },
        {
          "name": "Second Team Member Name",
          "github": "second-github-username",
          "email": "<second_member_email>@student.unimelb.edu.au"
        },
        {
          "name": "Third Team Member Name",
          "github": "third-github-username",
          "email": "<third_member_email>@student.unimelb.edu.au"
        }
      ]
    }
    ```

   If your team has four members, you should add a fourth object to the
   `teamMembers` array. The `repoUrl` field should be the URL of the GitHub
   repository, with `<REPLACE_ME>` replaced with the actual repository name.

5. Once the **team leader** has completed the `metadata.json` template, they
   should **commit and push** the changes, and verify that they are visible on
   GitHub. All team members should **pull** the changes from GitHub to ensure
   that their details inside `metadata.json` have been filled out correctly. 
6. Submit the project repository on Gradescope as per the instructions under
   the [Gradescope Submissions](#gradescope-submissions) section below. To
   launch Gradescope and connect it to Canvas for the first time, click on the
   big button at the end of the <a
   href="https://canvas.lms.unimelb.edu.au/courses/211701/assignments/565764">Milestone
   1 LMS page</a>.
7. Once the submission is complete and the validation tests pass, a commit
   will be automatically pushed to the repository containing a template
   `README.md`, `REPORT.md`, and a bare bones Unity project. This is the starting point for
   your team's game design document and prototype. Please ensure that all team
   members can pull and build the project for WebGL locally. If successful, you
  will see a simple Unity scene with a cube at the origin.

In subsequent milestones, the Unity project in the repository will be
automatically built and deployed to GitHub pages whenever you submit your
project on Gradescope. This allows you to play the latest version of your game
in a web browser, and is a key part of the assessment process.

> [!WARNING] 
> For all milestone deadlines, including this one, **every team member** (not
> just the team leader) is expected to verify that they can see the submission
> on Gradescope, and that all validation test cases pass. Test cases may differ
> between milestones. If you're having issues, please contact the teaching team
> via a private post on the discussion board.

## Milestone 2: Game Design Document
**Due: Monday 15 September, 5.00 pm Melbourne time (team submission)**

> [!CAUTION] 
> Ensure that you have successfully submitted the first milestone via
> Gradescope before starting work on this one. Important template files will
> not be available in your team's repository until all validation tests pass
> for the first time. Continuing without these files will lead to significant
> issues later on.

By this milestone, your team must have **drafted** a Game Design Document (GDD)
in the repository's `README.md` file. The GDD should provide a detailed vision
of your game, allowing any member of your team (and the teaching team!) to
understand exactly what your game will be. **We are expecting this to be a very
visual document**. You should use illustrations, sketches, photos, gifs, etc,
liberally throughout the document.

> [!NOTE] 
> The GDD is intended to be a "living document", meaning that it will be
> updated as your game evolves. You should have a final draft of the GDD ready
> by this milestone, and be ready to start prototyping (as per the third
> milestone). Ensure that you keep the GDD up-to-date as you make changes to
> your game, so that it always reflects the current state.

Below is a suggested structure for your GDD. You are welcome to adapt it as
needed to best convey your team's vision, but either way, ensure that you
comprehensively cover all relevant points outlined below. Make sure that it is
clear how the overarching [theme](#overview) is integrated into the various
facets of your design.

#### Game Overview
Here you should provide a concise summary of your game and explain why it is
interesting, relevant and unique. Try to capture the essence of your game in a
concise manner and make the reader excited to play it. Questions to consider
include:

  - **Core Concept:** What is the core concept of your game? What is the main
    idea behind your game? Who or what is the "player", and what is their role
    in the game?
  - **Related genre(s):** What genre, cross-genre and/or sub-genre does your
    game fall into? What are some other games that are similar to yours? What
    makes your game different from these other games? 
  - **Target Audience:** Who is your game aimed at? Is there any demographic
    you are targeting in particular? Note that later this semester you will be
    required to conduct user testing with your target audience, so it should be
    feasible to recruit participants for this purpose.
  - **Unique Selling Points (USPs):** What makes your game unique? What are
    some of the key features that will make your game stand out from others in
    the same genre?

#### **Story and Narrative** 

If your game includes a narrative or characters aside from the main character,
describe them here. Discuss the plot, character backgrounds, and how the story
will unfold as the player progresses in the game. (If your game is not
narrative-driven, some of the questions in this section might not be relevant.)

- **Backstory:** What is the backstory of the game? What is the setting? What
  is the main conflict? If there is a story, how does it unfold as the player
  progresses through the game? 
- **Characters:** Is the player the only character? Is there a villain or boss?
  Who are the main characters in the game? What are their backgrounds? What are
  their motivations? What are their relationships with each other? What are their
  goals? What are their personalities? What do they look like?


#### **Gameplay and Mechanics** 

This is where you describe how the game works from the player's perspective.
Detail the actions the player can take, challenges they will face, and rewards
they can earn. The reader should be able to understand how the game progresses
over time, and what makes it fun to play.

- **Player Perspective:** Describe the player's perspective in the game. Is it
  first-person, third-person, or something else? Is the camera fixed or can it
  be moved? Is the player character visible on screen? If so, what does it look
  like? 
- **Controls:** Describe the controls for the game. What buttons or keys does
  the player need to press to play the game? Are there any special controls or
  combinations of controls? How does the player interact with the game world?
- **Progression:** How does the game progress over time, and what challenges
  does the player face? How does the difficulty increase over time? How does
  the player "die" or "lose" the game? Is there a scoring system? What makes
  the player want to keep playing? 
- **Gameplay Mechanics:** What gameplay mechanics are used in the game? What
  actions can the player take? What rules or "laws" govern the game world? What
  are the core mechanics that make the game fun? How do these mechanics fit in
  with the overarching theme?


#### **Levels and World Design**

Describe the game world and layout of the game’s level(s), including any
necessary sketches or diagrams. Include what the player will see, how they will
navigate through the game world, and what they will interact with.

- **Game World:** Describe the game world, and how it is captured on-screen. Is
  it 2D (see warning note below), 2.5D or 3D? Is it a single screen or does it
  scroll? Are there multiple levels? How does the player navigate through the
  game world? Is there a map or minimap?
- **Objects:** What objects are in the game world? What do they look like? What
  are their roles? How do they interact with the player? How do they interact
  with each other?
- **Physics:** What physics are present in the game? How do objects move? How
  do objects interact with each other?

> [!WARNING] 
> It's best to avoid developing a true "pixel-perfect" 2D game unless you are
> up for an extra challenge in Project 2. There will be less flexibility when
> it comes to the choice of shader techniques (you haven't learned much about
> shaders yet, so it will be hard to comprehend the implications at this
> point). A safe middle ground is to restrict the gameplay to two axes, but
> still render a 3D environment. This is sometimes called "2.5D".

#### **Art and Audio**

Convey the overall artistic style of your game, key visual elements, as well as
any other sensory or "artistic" elements such as sound and music. 

- **Art Style:** What is the art style of the game? What does the game look
  like? What are the colours, shapes, and textures used? What is the overall
  aesthetic? Concept art and/or references to games with similar art styles
  might be helpful here.
- **Sound and Music:** What is the sound design of the game? What sounds are
  used? What music is used? How do the sounds and music fit in with the overall
  aesthetic and themes of the game? 
- **Assets:** What "artistic" assets are going to be used in the game? How are
  you planning to create or source these assets? Provide a list of candidate
  assets (e.g., URLs) and their sources if you are sourcing them from the
  internet.

> [!NOTE] 
Remember that your game will be played in a web browser (as a WebGL
> build), and there may be technical limitations arising from this. It's
> preferable to aim for a simple but consistent aesthetic over "AAA" game
> graphics that might not be feasible to deploy in this environment.
> Prototyping and testing in Unity as you go can help you determine what is
> feasible and what is not.

#### User Interface (UI) 

Describe the game's UI, including things like health bars, score displays, and
menu screens. Detail both the functionality and aesthetic design of the UI.
Include any diagrams, wireframes or sketches to assist with visualisation.
Ensure that the UI design is consistent with the game's overall aesthetic.

#### Technology and Tools 

List the software and tools you'll be using to create the game. Justify your
choices as needed, and include any relevant version numbers or links. Of
course, you must use Unity and GitHub as per the requirements of this project,
but you may optionally include other tools such as image editing software,
audio editing software, or 3D modelling software (you aren't expected to learn
how to use such tools from scratch, but you can use them if you already know
how).

#### Team Communication, Timelines and Task Assignment

Provide a detailed plan of how you'll distribute the work amongst your team,
and what communication channels will be utilised to facilitate discussions. You
may wish to use a project management tool such as
[Monday.com](https://monday.com) or [Trello](https://trello.com/) to help you
delegate tasks and track your team's overall progress. 

> [!IMPORTANT]
> It is an expectation that your team communicates in English for all
> project-related activities. This is important to ensure everyone is included
> equally, and also so that the teaching team can understand your discussions
> in the (hopefully unlikely) event that we need to intervene.

#### Possible Challenges 

Discuss potential difficulties you foresee during the development of your game,
and how your team plans to address these issues as they arise. These could be
technical challenges, time constraints, or anything else that might impact your
team's ability to complete the project. Prototyping and testing can be
particularly helpful here, and you should trial these out in the next
milestone.

### Submission

Once you've completed the final draft of your GDD, remember to commit and push
all changes to GitHub, resolve any merge conflicts, and once again ensure that
all team members can see the "final draft" on their local machines. Finally, as
a team, submit the project repository on Gradescope as per the instructions
under the [Gradescope Submissions](#gradescope-submissions) section below, like
you did for the first milestone.

## Milestone 3: Team Member Evaluation 1
**Due: Thursday 25 September, 5.00 pm Melbourne time (individual submission)**

Teamwork is an essential part of the project, and it is possible for individual
group members to receive a different mark to that of the group. Most
importantly, **each person is expected to contribute to the project equally.**
We also expect that there is an effort to include all group members in the
project discussions and decision-making process. Therefore, we will be asking
you to evaluate your team members' contributions to the project, as well as
provide a self-evaluation of your own contributions. An evaluation
will be conducted twice during the semester, once after the second milestone
and once after the final submission.

For this task you are individually required to submit a group member evaluation
form for each of your team members. This is conducted via a tool called
FeedbackFruits, which you can access [via the
LMS](https://canvas.lms.unimelb.edu.au/courses/211701/assignments/565767).

> [!WARNING]
> The group member evaluation is compulsory, and must be submitted by the
> deadline. Failing to do so will be taken to be an indication that you have
> not contributed to the project, especially if team members have raised 
> concerns about your contributions. Marks will be adjusted accordingly.

The evaluation form will ask you to rate each team member on a rubric (scale of
1 to 5) using the following criteria:

- **Communication:** Refers to the quality of the group member's input in
  project discussions and their ability to facilitate effective communication.
  A good communicator provides meaningful input and contributes constructively
  to project discussions, be they in person or online.
- **Collaboration:** Refers to a group member's ability to work with others,
  respect their ideas, and promote balanced participation in discussions. This
  does not mean that all team members must agree on everything, but there
  should be a willingness to compromise and work together to achieve a strong
  outcome.
- **Contribution:** All team members are expected to contribute equally and
  pull their weight. A good contributor completes assigned tasks on time, and
  shows overall commitment to the project.

Please take the time to provide thoughtful and constructive feedback for each
of your team members. The teaching team will use feedback provided in
combination with the project repository history to address concerns around
unequal contributions. Marks will be adjusted accordingly if it is found that a
team member has not contributed as expected.

## Milestone 4: Evaluation Demo
**Due: Monday 13 October, 5.00 pm Melbourne time (team submission)**

By this milestone deadline your game should be developed to a point where your
team can begin evaluating it with end users. This means that the core gameplay
should be implemented, and the game should be playable in a web browser (as a
WebGL build). The game does not need to be polished at this stage, but it
should be playable from start to finish. In the `README.md` template there is a
section titled **Evaluation Plan** that should be filled out by your team by
this milestone deadline. See the [Evaluation Plan](#evaluation-plan) section
below for more details.

After this point, design changes should primarily be based on feedback from end
users in your evaluation, and your team should be focusing on improving the
game's polish and overall quality. Major changes should only be made if the
evaluation reveals a significant issue with the game's design.

> [!IMPORTANT] 
> Your team should be actively maintaining the GDD in your
> repository. Ensure that it reflects the current state of the game at each
> milestone deadline, including this one.

### Submission

Update the repository `metadata.json` with the following key/value pairs:

```json
{
  // ... already existing entries
  "gameTitle": "<your game title>",
  "gameBlurb": "<a short description of your game (max 200 words)>"
}
```

Then, make sure the latest changes to your project are in the `main` branch,
and re-submit the project repository to Gradescope as per the instructions
under the [Gradescope Submissions](#gradescope-submissions) section below.
**Every member of the team must verify that:**

- The submission on Gradescope is visible to them and that all validation tests
  are passing.
- The evaluation demo can be played in a (modern) web browser via the generated
  link on Gradescope, including full-screen mode.

## Milestone 5: Gameplay Video
**Due: Monday 20 October, 5.00 pm Melbourne time (team submission)**

The final two lectures will be dedicated to showing everyone's games in action!
In order to do so, your team will upload a short gameplay video to YouTube
demonstrating the key features of your game (1 to 2 minutes long), by the
deadline above. You may make the video unlisted if you wish to prevent it from
being viewed publicly, but please ensure that we can access it from the
provided link without requiring any special permissions. Your video should be
of a high quality, and, don't forget to make it stand out from the crowd with
some creative flair!


### Submission

Update the repository `metadata.json` by adding the following key/value pair:

```json
{
  // ... already existing entries
  "videoUrl": "<a YouTube link to your video>"
}
```

Then, make sure the latest changes to your project are in the `main` branch,
and once again submit the project repository to Gradescope as per the
instructions under the [Gradescope Submissions](#gradescope-submissions)
section below. **Every member of the team** is again responsible for verifying
that the submission on Gradescope is visible to them, all test cases pass, and
that the video can be accessed via the link in the autograder test results.

## Milestone 6: Final Submission
**Due: Wednesday 5 November, 5.00 pm Melbourne time (team submission)**

By this milestone deadline your game should be completed and polished to the
extent that it could be published and played by your target audience. You
should also have completed your evaluation, summarised it in a final report
(`REPORT.md`) and made changes to the game based on the feedback you received. 

> [!WARNING]
> The `Assets` folder should be kept organised, and **must not exceed 250MB**.
> The game should run at a reasonable framerate (30fps or higher) on a typical
> laptop computer web browser. Remember to regularly build and test your Unity
> project as outlined in the [WebGL Builds](#webgl-builds) section below. 

As already discussed, your team’s final submission must open and run in Unity
v6.1.x without modification. The entry point should be
`Assets/StartScene.unity` in case the marker of your project needs to run the
game in the Unity editor. Most importantly, to receive a mark for the game, it
must be playable in a web browser via a WebGL build as accessed through Gradescope.

### Submission

This is the final team submission and is the most important one to get right.
It is strongly recommended that you trial submitting (and check the online
WebGL build) at least a couple of times _comfortably before_ the deadline for
this milestone. As you add more features to your prototype, the odds of
something going wrong increase, so it's best to get ahead of any issues early.

> [!CAUTION]
> Double (and triple!) check that the latest changes to your project are in the
> `main` branch, and make sure this branch is being submitted on Gradescope. We
> will not be looking at other branches when marking.

Once again, follow the instructions under the [Gradescope
Submissions](#gradescope-submissions) section below in order to submit your
final work. Remember that the submission on Gradescope is what will be marked,
so ensure that you submit early and often to avoid any nasty surprises right
before the deadline. 

Every member of your team is expected to verify that the submission on
Gradescope is visible to them, that all validation test cases pass, and that
the **final version** of the game (i.e. the one you want marked) can be played
in a browser via the link in the submission confirmation page. 

## Milestone 7: Team Member Evaluation 2
**Due: Friday 7 November, 5.00 pm Melbourne time (individual submission)**

After your team submits the final version of your game, you are individually
required to submit a group member evaluation form for each of your team
members. This is exactly the same process as Milestone 3, and is conducted via
the same tool (FeedbackFruits). You can access it [via the LMS](https://canvas.lms.unimelb.edu.au/courses/211701/assignments/565774).

## Milestone 8: Team Feedback Reflection
**Due: Sunday 9 November, 5.00 pm Melbourne time (individual submission)**

After you have completed the final group member evaluation, you will be able to see
the feedback that your team members have provided for you. You are also given
the opportunity to reflect on this feedback. This task is technically optional,
but we nonetheless encourage you to take the time to write something, even if
brief.

If deemed necessary, we may look at individual reflections as part of our
decision-making process for adjusting marks. Importantly, if you feel that you
have been unfairly evaluated, you can provide a response here (if this is about
unequal contributions, please provide repository URLs to commits where you have
contributed to the project). Once again, please be respectful and constructive
in your responses.

## Assessment

This assignment is worth 60% of your final mark. It will be assessed based on
the following criteria:

**Game Design Document (6 marks):**
- The GDD should provide a clear vision for the game's design. It should be
  well structured, including elements described under the second milestone
  specification where appropriate.
- There should be a realistic and well-considered timeline present by milestone
  2, with an equitable process for communication and task division among team
  members.
- Use of diagrams, sketches, links, and other visual aids should be used
  liberally to support the text.
- The document should be well-written, easy to read, and formatted
  appropriately in "GitHub flavoured" markdown. The `README.md` file in the
  given template repository must be utilised to capture the design document.

**Gameplay (16 marks):**
- Instructions should be well specified within the game and controls should
  respond as expected. The chosen control scheme should be intuitive and easy
  to use. The objective of the game should be clear, with the player being able
  to progress towards and achieve that objective as intended.
- The global design requirements of this project should be met, including the
  _X_ theme. Local design requirements should be met, reflective of the vision
  in the GDD.
- The game should be bug-free and operate at a reasonable frame rate on a
  modern laptop/desktop computer web browser as a WebGL deployment.
- The game should be polished to the level of being "release ready", and there
  should be no obvious "rough edges" (e.g., objects clipping through each
  other, poor collision detection, etc). 
- Audio should be used to enhance the gameplay experience, as appropriate for
  the game's genre and style.
- The gameplay video must effectively and creatively capture all of the key
  gameplay elements. It should be polished and of a high quality, including
  clear audio and visuals.

**Graphics and Interfaces (10 marks):**
- Objects and entities should be clearly visible, and clearly distinguishable.
- Objects, entities, textures, lighting and user interfaces should suit the
  style of the game, and consistent aesthetics should be employed throughout.
- Camera orientation, positioning and motion should be comfortable and
  well-polished.
- The overall visual style should capture the original vision in the GDD, with
  various graphical techniques being fine-tuned to enhance the game's visuals
  accordingly.

**Shaders and Special Effects (12 marks):**
- Two non-trivial Cg/HLSL `.shader` programs should be custom-written to
appropriately enhance the game's visuals and (potentially) reduce load on the
CPU. Each should be involved in producing a **distinct** effect. Credit will
**not** be given for surface shaders, nor Shader Graph effects.
- Clear, concise descriptions and rationales for the shaders must be detailed
in the report, along with exact paths to the respective shader asset files
(these should be links in the `REPORT.md` to files in the repository). If your
team writes more than two shaders, you must choose exactly two that your team
want to be assessed and make this clear in the report.
- At least one particle system should be custom-created to create or enhance a
special effect within your game. Clearly specify in your report which particle
system should be marked, and how to locate it in your Unity project. Detail the
particle system attributes that were varied, how randomness was utilised, and
provide rationales for such choices.

**Evaluation and Report (10 marks):**
- You should use at least one querying technique to evaluate and then improve
your game. You should recruit a minimum of 5 participants for this technique.
- You should use at least one observational method to evaluate and then improve
your game. You should recruit a minimum of 5 (different) participants for this
technique.
- The overall quality of the delivered report matters, and writing should be
clear and concise (see below for details). The report should be in the
`REPORT.md`.

**Project Organisation (6 marks):**
- The project should be well-organised and easy to navigate, with
  `Assets/StartScene.unity` being the entry point. The `Assets` folder must not
  exceed 250MB in size.
- All autograder "validation" tests must pass by the deadline for each
  milestone. Important workflow files provided in the template repository must
  not be modified (the autograder will check this).
- All team members must be committing to the GitHub classroom repository, and a
  process for avoiding/resolving merge conflicts should be in place.
- All milestone deadlines must be met, and the project must show evidence of
  iterative development (i.e., not just a few of commits at the end). The
  latest version of the project must be on the `main` branch by each milestone
  deadline.
- The GDD should be maintained appropriately, and must reflect the current
  state of the game at each milestone deadline. It should be in the
  `README.md` file in the repository, and should be clear and concise.
- All guidelines in this specification must be followed with care, including
  those regarding the [submission process](#gradescope-submissions) and [late
  submissions](#late-submission-policy).

## Report

Your final submission should include a report named `REPORT.md` with the below
subheadings. Like the GDD, the report should be written in "GitHub Flavoured"
markdown, and it should be clear and concise. Make use of headings, lists,
images, and other formatting features to make it easy to read and navigate. The
`REPORT.md` file should be located in the top-level directory of the repository
alongside the GDD, which should be maintained in the default `README.md`. This
structure is already in place in the template repository.

### Evaluation plan

An important part of this project is evaluating your game with end users. This
will help you to identify any issues with your game's design, and provide you
with an opportunity to make changes before the final submission. Don't
underestimate the value of this process! It is very difficult to design a game
that is fun and engaging without testing it with real people.

> [!IMPORTANT] 
> We expect that your team utilises at least one **querying** and one
> **observational** evaluation technique, as discussed in the lectures. At
> least 5 participants are required for each technique (i.e., a minimum of 10
> participants in total). 

By the [Milestone 4](#milestone-4-evaluation-demo) deadline, your team should
have a plan in place for how you will evaluate your game. Here's some important
questions to consider:

- **Evaluation techniques:** Which evaluation techniques will you use and why?
  What tasks will you ask participants to perform?
- **Participants:** How will you recruit participants? What qualifying criteria
  will you use to ensure that they are representative of your target audience?
- **Data collection:** What sort of data is being collected? How will you
  collect the data? What tools will you use?
- **Data analysis:** How will you analyse the data? What metrics will you use
  to evaluate your game, and provide a basis for making changes?
- **Timeline:** What is your timeline for completing the evaluation? When will
  you make changes to the game?
- **Responsibilities:** Who is responsible for each task? How will you ensure
  that everyone contributes equally?

These are just some of the questions that your team should be considering, and
it is important that you have some goals in mind for what you want to achieve
with your evaluation, and design it around these goals accordingly. Your team
should outline your evaluation plan in the `REPORT.md` template under the
**Evaluation Plan** section.

### Evaluation report

By the final [Milestone 6](#milestone-6-final-submission) deadline, your team should
have completed your evaluation and made changes to the game based on the
feedback received. You should then update the report to summarise your
evaluation, including the changes you made to the game as a result. This should
be outlined in the `REPORT.md` template under the **Evaluation Report**
section. If you wish, you may merge the **Evaluation Plan** into this section
and reword it to make this a full (retrospective) report. In any case, make
sure participant demographics and the exact methodology you followed is clear
in the final report.

> [!IMPORTANT] 
> The evaluation report should be self-contained within the `REPORT.md` file
> (it should not require the reader to access external websites). If you have
> raw data that you wish to include, you may store this in a separate file(s)
> in the repository and add hyperlinks to these files in the report. In any
> case, it should be possible to understand the evaluation process and outcomes
> without needing to access these files.

### Shaders and Special Effects

As per the [assessment criteria](#assessment), there should be discussion
around the two custom Cg/HLSL shaders you were required to write, as well as
the particle system that your team wishes to be marked. Be sure to include
direct links to two `.shader` files in the repository, in order to make it
clear what should be marked. Also include images/gifs that clearly demonstrate
the shaders (and particle system) in action.

> [!WARNING] 
> Credit will not be awarded for surface shader code or shader graph
> effects. We are expecting to see non-trivial `vertex` and/or `fragment`
> shader code implementations when marking.

We expect that you provide context showing how the shader effects fit into the
rendering pipeline/Unity engine, taking into account theory as discussed in the
workshops and lectures. For example, if shaders take uniform parameters that
must be set from a C# script, make sure you explain this and provide a link to
that script and discuss how and why the parameters are set in this way. Or if
you have a material(s) that parameterise a shader, show where these are applied
in the project and how they are used.

### Summary of Contributions

Your team should include a brief summary of the work that each team member
completed. Each team member may wish to include direct links to files in the
repository that demonstrates their code contributions in this section (i.e.,
`.cs` and `.shader` files). This level of detail is not a strict requirement,
and isn't directly marked, but it will help us to make decisions in the event
that there are disputes over contributions in the team member
evaluations.

> [!IMPORTANT]
> All team members are expected to check that their contributions are well
> documented in the report before the final submission, and that they are happy
> with the summary of their contributions relative to the other team members. 

### References and External Resources

Your team should maintain a list of **all** external resources that were used
in the project, directly or indirectly (see the [Academic
Honesty](#academic-honesty) section below for details on our expectations
regarding external resources).

### Other Details

You may wish to include other sections in your report, such as a discussion of
interesting graphical/technical challenges that you faced, and how your team
solved these challenges. This is not a requirement, but you are welcome to
include such sections if you wish to highlight certain aspects of your team's
work for the marker to take on board. If you do this, please keep the report
concise and organised, and ensure that it is easy to navigate (maintaining a
table of contents at the top of the report is a preferable).

## WebGL Builds

Your game will be deployed and marked as a WebGL build, meaning that it can be
played in a web browser. This is the only deployment method that will be
supported for this project, and it won't be marked if it does not run in this
environment. You should regularly build the game locally, and at least
periodically via Gradescope as outlined [below](#gradescope-submissions).

> [!CAUTION] 
> If your project works within the Unity editor, this does not
> necessarily mean that it will work when deployed to WebGL. Build your game on
> a regular basis to ensure that it works as expected, and that you're not
> dealing with unforeseen issues right before a deadline.

To build your game within Unity, go to `File > Build Settings > WebGL` (you
might need to "switch platform"), then click `Build and Run` and choose a
target folder. If the build is successful, Unity will create a simple local
webserver and open the game in your default web browser. For a detailed guide,
see [this page](https://docs.unity3d.com/Manual/webgl-building.html). 

**Avoid changing the WebGL build settings** that came with the template, as
this might lead to unexpected issues during marking. If you feel you must
modify something, ask the teaching team first. 

## Gradescope Submissions

A submission via Gradescope is required for every team-based submission. To
make a submission, complete the following steps:

1. Ensure that the GitHub repository is up-to-date, and that the latest changes
   are merged into the `main` branch (if your team is using multiple branches).
2. The **team leader** must submit the project repository on Gradescope, which
   can be opened via the respective LMS assignment page. This will require
   linking their GitHub account to Gradescope if they haven't already done so.
3. The **team leader** should wait for the autograder to validate the
   submission, and finish building the Unity project in your team's repository,
   as detailed below. 
4. The **team leader** must then add all team members to the Gradescope
   submission. See [this
   guide](https://guides.gradescope.com/hc/en-us/articles/21863861823373-Adding-Group-Members-to-a-Submission)
   if you are unsure how to do this.
5. **All team members** are expected to verify that they can see the submission
   on Gradescope, and that the correct version of the game is deployed (see
   below). If you're having issues, please contact the teaching team via a
   private post on the discussion board.

After you submit, the Gradescope autograder will perform some simple validation
tests. If these pass, it will trigger a build in your team's project repository
using the **most recent** commit on the `main` branch, and attempt to deploy
the build to GitHub pages (this process occurs within your repository via
GitHub actions). There will be a direct link to it on the Gradescope submission
confirmation page, once the autograder has finished running.

**The build accessed via this link is the build that will be marked, so
verifying that this link on Gradescope opens your game as expected is
_essential_!** All team members are expected to do a check of the final
submission, and make sure that they are happy with what has been submitted. As
such, we will not be able to consider any issues raised after the deadline.

> [!NOTE]
> Builds can take a long time to complete, especially if there are a lot of
> assets. Take care to manage resources appropriately, and avoid including
> unnecessary assets or scenes in your project. 

## Late Submission Policy

#### Team submissions

The deadline for the [milestone 6](#milestone-6-final-submission) submission is
strict, with write-access to the GitHub repository automatically locked at the
deadline. Contact the subject staff immediately if you wish to make a late
submission so that the repository can be temporarily unlocked. 

> [!WARNING]
> The penalty for late submission of milestone 6 is 10% of the total available
> marks (6 marks) per day or part thereof, up to a maximum of 5 days. After
> this time, late submissions will not be accepted.

Penalties also apply for late completion of the earlier team milestones, but
these fall under the marking criteria outlined above. 

#### Individual submissions

The deadline for the **Team Member Evaluation 1** ([milestone
3](#milestone-3-team-member-evaluation-1)) and **Team Member Evaluation 2**
([milestone 7](#milestone-7-team-member-evaluation-2)) is also strict, with
late submissions not being accepted (the peer review portal automatically
shuts). Failure to submit either evaluation will be taken to be an indication
that you have not contributed to the project, and penalties may apply as a
result.

While the deadline for the **Team Feedback Reflection** ([milestone
8](#milestone-8-team-feedback-reflection)) is again strict, this task is
optional. However, it is your only opportunity to respond to any issues raised
in the team member evaluation, so keep this in mind as we will not be able to
consider any responses made after the deadline.

## Academic Honesty

Every member of your team is expected to follow the University's [Academic
Integrity](https://academicintegrity.unimelb.edu.au/) policies. To ensure that you
properly attribute work that is not your own, your team must:

- Include a "References" section at the end of your repository's `REPORT.md`
  outlining all external resources used.
- For code or game logic, you must **also** include comments within the
  respective sourcecode files providing direct link(s) to the sources utilised. 

Submitting work that a member of your team has not authored, without proper
attribution, is considered academic misconduct. Also bear in mind that heavy
reliance on external resources may result in a lower mark, as it is difficult
to assess your own understanding of the concepts involved.

### Use of AI Tools (e.g., ChatGPT)

Please see the University's [stance on AI
Tools](https://academicintegrity.unimelb.edu.au/plagiarism-and-collusion/artificial-intelligence-tools-and-technologies).
In particular:

> If a student uses artificial intelligence software such as ChatGPT or
> QuillBot to generate material for assessment that they represent as their own
> ideas, research and/or analysis, they are NOT submitting their own work.
> Knowingly having a third party, including artificial intelligence
> technologies, write or produce any work (paid or unpaid) that a student
> submits as their own work for assessment is deliberate cheating and is
> academic misconduct.

If you use an AI tool to develop any component of the project, you **must**
cite it in your `REPORT.md` file (under the "references" section), and outline
exactly how it was used. 

### Unity Asset Store

Use of the Unity asset store strictly limited to importing artistic assets. In
simple terms - images, models, animations, sounds and music tracks are fine,
but not code, components, game logic, or non-artistic prefabs. Note that it is
possible to get a great mark without using "flashy" external resources! You are
assessed based on what you create, and how well you address the criteria in
this specification. In other words, producing a fun and well polished game with
consistent visuals is much more important than sourcing "AAA game" assets.

### Credit where credit is due ...

Remember, we expect that a majority of your submission is your team's
regardless. Full credit will not be awarded where there is an over-reliance on
others' work, even if it is attributed. We will be checking for similarity
between submissions and with code available over the Internet.

## Resources and Help

Aside from the workshops, check out the following resources for some additional help:

- [GitHub Markdown](https://guides.github.com/features/mastering-markdown/) - A
  comprehensive guide to "GitHub Flavoured" Markdown, the formatting language
  to be used in your `README.md`/`REPORT.md` files.
- [Unity Learn](https://learn.unity.com/) - Unity's official learning platform,
  with tutorials and courses for all skill levels.
- [Unity Documentation](https://docs.unity3d.com/Manual/index.html) - Unity's
  official documentation, with detailed information on all aspects of the
  engine.

If you can't figure something out, or are unsure about something in the
specification, feel free to reach out to your tutor or post on the discussion
board.
