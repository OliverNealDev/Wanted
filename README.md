# Wanted

> This branch is the version that plays on [oliverneal.dev/wanted.html](https://oliverneal.dev/wanted.html), by keys or by touch. The game as released on itch.io is on `main`.

Hide from a police force that keeps growing, for as long as you can.

**[Play in your browser](https://olivernealdev.itch.io/wanted)** · [Read more on my site](https://oliverneal.dev/wanted.html)

<picture><source media="(prefers-reduced-motion: reduce)" srcset=".github/media/wanted.webp"><source type="image/avif" srcset=".github/media/wanted.avif"><img src=".github/media/wanted.webp" width="846" alt="Wanted from above: a dark forest beside a road, where police with torches, a patrol car and a helicopter hunt one runaway"></picture>

Made alone in Unity 6 in one week, for the Tyne to Game jam in May 2025.

## How it works

**Cover makes you four times slower to spot.** The whole police force shares one detection meter. One officer who can see you in the open fills it in a second. Under a tree it takes four times as long.

**Torches show who’s chasing.** A torch turns red, and twice as bright, when its officer is chasing you. Officers still searching for you stay green.

**The force arrives by road.** Two patrol cars turn up in the first few seconds and another every half minute, six in all. Each one lets out four officers, who never leave. Helicopters join after half a minute. After a minute come radars, which find you wherever you’re hiding unless you switch them off in time.

## Code to start with

- [How the police share one detection meter](Assets/Scripts/Controllers/policeOfficerController.cs#L555-L566) in `policeOfficerController.cs`
- [How an officer switches between chasing and searching](Assets/Scripts/Controllers/policeOfficerController.cs#L246-L265) in `policeOfficerController.cs`
- [When the cars and helicopters arrive](Assets/Scripts/Managers/lawEnforcementManager.cs#L31-L39) in `lawEnforcementManager.cs`

## What I’d change

Once the meter is full, every officer who can see you sorts the whole force by distance, on every physics step. A few times a second, in one place, would do. And the two detection speeds, in the open and under cover, are typed straight into the officer’s script. They should have names.

## Opening it

Unity 6 (6000.0.45f1). Start from `Assets/Scenes/MainMenu.unity`. Pathfinding uses [NavMeshPlus](https://github.com/h8man/NavMeshPlus), which is included. The licence is [MIT](LICENSE).

Made by [Oliver Neal](https://oliverneal.dev).
