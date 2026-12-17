# Pong Clone

My first game made with Unity 6: a classic two-player Pong clone.

**Play:** https://ayberkinceoglu.itch.io/pongclone

## Features

- Two players on the same keyboard
- Ball speeds up with every paddle hit (with a speed cap)
- Goal and score system, first to 5 points wins
- Round reset with a short countdown after each goal
- Game over screen and restart with Space
- Sound effects for paddle hits, wall bounces and goals (made with jsfxr)

## Controls

| Player | Keys |
|---|---|
| Left | W / S |
| Right | Up / Down arrow |
| Restart (after game over) | Space |



## Project structure

- `GameManager`: score, round flow, game over
- `BallMovement`: ball launch, speed increase, collision and goal detection, sounds
- `PaddleController`: paddle movement and boundary clamping

## What I learned

Rigidbody2D types (Dynamic/Kinematic), the difference between `Update` and `FixedUpdate`, `Mathf.Clamp`, coroutines, triggers vs. collisions, and splitting responsibilities across scripts.

## Notes

I wrote the code while learning Unity. I used an AI assistant for help with debugging and code structure (same disclosure as on the itch.io page). Sound effects were made with jsfxr, and the font is Toon Cats.
