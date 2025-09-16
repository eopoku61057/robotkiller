using System;
using Robocode.TankRoyale.BotApi;
using Robocode.TankRoyale.BotApi.Events;
using Robocode.TankRoyale.BotApi.Graphics;

// ------------------------------------------------------------------
// RoboKillersTeamBDefenderBot - Corner Defense Specialist
// ------------------------------------------------------------------
// Defensive bot that holds corners and provides covering fire.
// Uses smart positioning and defensive tactics.
// ------------------------------------------------------------------
public class RoboKillersTeamBDefenderBot : Bot
{
    private int corner = 0;           // 0: TL, 90: TR, 180: BR, 270: BL
    private bool inPosition = false;
    protected double BattlefieldWidth { get; private set; } = 2;
    protected double BattlefieldHeight { get; private set; } = 2;

    static void Main(string[] args)
    {
        new RoboKillersTeamBDefenderBot().Start();
    }

    public override void Run()
    {
        // Set blue defensive colors
        BodyColor = Color.MidnightBlue;
        TurretColor = Color.SteelBlue;
        BulletColor = Color.CornflowerBlue;

        // Choose initial corner based on starting position
        corner = ChooseCorner();
        inPosition = false;

        while (IsRunning)
        {
            if (!inPosition)
            {
                MoveToCorner();
            }
            else
            {
                // Defensive scanning and regular position broadcasts
                TurnGunRight(20);
                BroadcastTeamMessage($"DEFENDER IN POSITION {X:F0},{Y:F0} (corner {corner})");
            }
        }
    }

    private int ChooseCorner()
    {
        // Uses battlefield dimensions for flexible corner choosing
        // (Assume < 200 is near left/top, > width-200 or height-200 is near right/bottom)
        double w = BattlefieldWidth, h = BattlefieldHeight;
        if (X < 200 && Y < 200) return 0; // Top-left
        if (X > w - 200 && Y < 200) return 90; // Top-right
        if (X > w - 200 && Y > h - 200) return 180; // Bottom-right
        if (X < 200 && Y > h - 200) return 270; // Bottom-left
        // Fallback to closest
        double[] dists = {
            DistanceTo(60,60),
            DistanceTo(w-60,60),
            DistanceTo(w-60,h-60),
            DistanceTo(60,h-60)
        };
        int minIdx = Array.IndexOf(dists, Math.Min(Math.Min(dists[0], dists[1]), Math.Min(dists[2], dists[3])));
        return minIdx * 90;
    }

    private void MoveToCorner()
    {
        double w = BattlefieldWidth, h = BattlefieldHeight;
        double targetX = 60, targetY = 60;

        switch (corner)
        {
            case 0: targetX = 60; targetY = 60; break;                    // Top-left
            case 90: targetX = w - 60; targetY = 60; break;                    // Top-right
            case 180: targetX = w - 60; targetY = h - 60; break;                  // Bottom-right
            case 270: targetX = 60; targetY = h - 60; break;                  // Bottom-left
        }

        var bearing = BearingTo(targetX, targetY);
        TurnRight(bearing);
        Forward(Math.Min(100, DistanceTo(targetX, targetY)));

        // Consider in position if close enough
        if (DistanceTo(targetX, targetY) < 50)
            inPosition = true;
    }

    public override void OnScannedBot(ScannedBotEvent evt)
    {
        if (IsTeammate(evt.ScannedBotId))
            return; // Never shoot teammate!

        var distance = DistanceTo(evt.X, evt.Y);

        // Lock on target
        Stop();

        // Smart firing logic based on distance/energy
        if (GunHeat == 0)
        {
            if (distance > 200 || Energy < 12)
                Fire(1);
            else if (distance > 50)
                Fire(2);
            else
                Fire(3);
        }

        BroadcastTeamMessage($"DEFENDER ENGAGING ENEMY {evt.ScannedBotId} AT {evt.X:F0},{evt.Y:F0}");
        Resume();
    }

    public override void OnTeamMessage(TeamMessageEvent evt)
    {
        var msg = evt.Message?.ToString() ?? "";

        if (msg.Contains("UNDER FIRE"))
        {
            // Move to help teammate if position is included in message
            var coords = ExtractCoords(msg);
            if (coords != null)
            {
                var (x, y) = coords.Value;
                var bearing = BearingTo(x, y);
                TurnRight(bearing);
                Forward(100);
            }
            else
            {
                // If no coords present, move out slightly
                Forward(100);
            }
        }
        else if (msg.Contains("EVASIVE"))
        {
            // Pick a different corner, rotate around battlefield
            corner = (corner + 90) % 360;
            inPosition = false;
        }
    }

    // Utility: Extract enemy/teammate location from team message 
    private (double x, double y)? ExtractCoords(string msg)
    {
        int idx = msg.IndexOf("AT ");
        if (idx >= 0)
        {
            var parts = msg.Substring(idx + 3).Split(',');
            if (parts.Length == 2 && double.TryParse(parts[0], out var x) && double.TryParse(parts[1], out var y))
                return (x, y);
        }
        return null;
    }

    public override void OnHitByBullet(HitByBulletEvent evt)
    {
        // Quick evasive movement
        var bearing = CalcBearing(evt.Bullet.Direction);
        TurnRight(90 - bearing);
        Forward(50);
    }

    public override void OnHitWall(HitWallEvent evt)
    {
        Back(20);
        inPosition = false; // Try to re-center again
    }

    public override void OnHitBot(HitBotEvent evt)
    {
        if (IsTeammate(evt.VictimId))
        {
            // Collision with teammate: never fire, back up and notify
            Back(50);
            BroadcastTeamMessage("COLLISION: Avoiding teammate " + evt.VictimId);
        }
        else
        {
            // Ram attack if enough energy
            if (Energy > 20)
            {
                Fire(3);
                Forward(20);
            }
            else
            {
                Back(30);
            }
        }
    }
}
