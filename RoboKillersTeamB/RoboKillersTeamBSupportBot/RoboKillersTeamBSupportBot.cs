using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBSupportBot - Mobile Support
// ------------------------------------------------------------------
// Mobile support bot that provides covering fire and assistance.
// Uses hit-and-run tactics and team coordination.
// ------------------------------------------------------------------
public class RoboKillersTeamBSupportBot : Bot
{
    private bool targetLocked = false;
    private int moveDirection = 3;

    static void Main(string[] args)
    {
        new RoboKillersTeamBSupportBot().Start();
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
                TurnGunRight(25);
                BroadcastTeamMessage($"SUPPORT IN POSITION {X:F0},{Y:F0}");
            }
        }
    }

    private void AggressiveSearch()
    {
        // Fast movement with wide radar sweep
        Forward(105);
        TurnGunRight(35);
        TurnRight(15);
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
        if (distance > 155)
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
        var msg = evt.Message?.ToString() ?? "";

        if (msg.Contains("ENEMY CONTACT"))
        {
            targetLocked = false; // actively search/new engage

            // Added: Move toward reported enemy position if available
            var coords = ExtractCoords(msg); // implement this helper!
            if (coords != null)
            {
                var (x, y) = coords.Value;
                var bearing = BearingTo(x, y);
                TurnRight(bearing);
                SetForward(100);
            }
        }
        else if (msg.Contains("EVASIVE"))
        {
            SetBack(50);
        }
        else if (msg.Contains("CONVERGE"))
        {
            // Added: Move toward commander
            var commander = evt.SenderId;
            // Optionally move toward known commander location, if stored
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
        if (IsTeammate(evt.VictimId))
        {
            // Collision with teammate -- avoid!
            Back(50);
            BroadcastTeamMessage("COLLISION: Avoiding teammate " + evt.VictimId);
        }
        else
        {
            // When we hit another bot, assume it's an enemy and attack
            // (in team play, teammates should avoid each other)
            // Non teammate: attack logic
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
    }

    private void ReverseDirection()
    {
        moveDirection *= -1;
        if (moveDirection > 0)
            SetForward(100);
        else
            SetBack(100);
    }

    private (double x, double y)? ExtractCoords(string msg)
    {
        // Example "ENEMY CONTACT id AT x,y"
        var idx = msg.IndexOf("AT ");
        if (idx > 0)
        {
            var coords = msg.Substring(idx + 3).Split(',');
            if (coords.Length == 2 &&
                double.TryParse(coords[0], out var x) &&
                double.TryParse(coords[1], out var y))
            {
                return (x, y);
            }
        }
        return null;
    }
}

