using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBAssaultBot - Aggressive Hunter
// ------------------------------------------------------------------
// Fast, aggressive bot that hunts down enemies with hit-and-run tactics.
// Uses predictive targeting and aggressive movement patterns.
// ------------------------------------------------------------------
public class RoboKillersTeamBAssaultBot : Bot
{
    private bool targetLocked = false;
    private int moveDirection = 1;

    static void Main(string[] args)
    {
        new RoboKillersTeamBAssaultBot().Start();
    }

    public override void Run()
    {
        // Set blue aggressive colors
        BodyColor = Color.DarkBlue;
        TurretColor = Color.Blue;
        BulletColor = Color.LightBlue;

        // Main assault loop
        while (IsRunning)
        {
            if (!targetLocked)
            {
                // Aggressive search pattern
                AggressiveSearch();
            }
            else
            {
                // Continue current assault
                TurnGunRight(15);
            }
        }
    }

    private void AggressiveSearch()
    {
        // Fast movement with wide radar sweep
        Forward(100);
        TurnGunRight(30);
        TurnRight(10);
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return;

        targetLocked = true;
        var distance = DistanceTo(evt.X, evt.Y);

        // Predictive targeting
        var gunBearing = GunBearingTo(evt.X, evt.Y);
        TurnGunRight(gunBearing);

        // Fire based on distance and energy
        if (Math.Abs(gunBearing) < 10 && GunHeat == 0)
        {
            if (Energy < 20)
                Fire(1);
            else if (distance < 100)
                Fire(3);
            else if (distance < 200)
                Fire(2);
            else
                Fire(1);
        }

        // Aggressive movement toward target
        if (distance > 150)
        {
            var bearing = BearingTo(evt.X, evt.Y);
            TurnRight(bearing);
            SetForward(100);
        }
        else
        {
            // Close range - circle strafe
            var bearing = BearingTo(evt.X, evt.Y);
            TurnRight(bearing + 90);
            SetForward(50);
        }
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var message = evt.Message?.ToString() ?? "";
        
        if (message.Contains("ENEMY CONTACT"))
        {
            // Rush to support
            targetLocked = false; // Reset to search for new targets
        }
        else if (message.Contains("EVASIVE"))
        {
            // Use hit-and-run tactics
            SetBack(50);
        }
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Aggressive counter-attack
        var bearing = CalcBearing(evt.Bullet.Direction);
        
        if (Energy > 30)
        {
            // Turn toward bullet source and attack
            TurnRight(bearing + 180);
            SetForward(80);
        }
        else
        {
            // Low energy - evasive maneuvers
            TurnRight(90 - bearing);
            SetForward(100);
        }
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        // Quick wall bounce
        ReverseDirection();
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        // When we hit another bot, assume it's an enemy and attack
        // (in team play, teammates should avoid each other)
        if (Energy > 20)
        {
            Fire(3);
            Forward(30);
        }
        else
        {
            Back(50);
        }
    }

    private void ReverseDirection()
    {
        moveDirection *= -1;
        if (moveDirection > 0)
            SetForward(100);
        else
            SetBack(100);
    }
}
