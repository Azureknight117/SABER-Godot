using Godot;
using Godot.Collections;
using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;

public partial class GameManager : Node2D
{

    public static GameManager Instance { set; get; }
    public bool EndlessMode { set; get; } = true; //At some point make a final boss type thing at the end of normal mode but for now default to endless 

    [Export]
    Array<EnemyResource> enemySpawnList;

    [Export]
    Array<EnemyResource> gameEnemySpawnList; //the one game draws from to spawn, will gradually add more to the pool

    [Export]
    Array<Marker2D> enemySpawnPoints;

    [Export]
    public int level = 1;


    private int maxWave = 0; //When the level reaches a certain amount, there's too many enemies for the screen so send them out in waves

    private int waveLevel = 2; //amount of waves per level, increase amount of waves ever 10 levels

    private int waveCount = 0;
    private int enemyLevel = 0;

    [Export]
    public Node2D enemyParent;

    private Player playerRef;

    [ExportCategory("UI")]
    [Export]
    public Label levelNumber;

    [Export]
    public Label waveNumber;

    [Export]
    public Label centerText;

    private bool gameStart = false;

    RandomNumberGenerator rng;

    [ExportCategory("Power Ups")]
    [Export]
    private int powerUpSpawnRate = 3;

    private int curPUpSpawnRate = 1; //If power up doesn't spawn increase chances of it spawning

    [Export]
    private int targetKillCounter = 5; //Amount of enemies to kill before power ups can spawn

    private int enemyKillCounter = 0;

    [Export]
    Array<PackedScene> powerUpList;

    [Export]
    public CanvasItem UIButtons;

    [Export]
    public CanvasItem pauseMenu;

    [ExportCategory("Debug")]

    [Export]
    Node DebugParent;

    [Export]
    Label playerDamageDebug;

    [Export]
    Label killCountDebug;

    [Export]
    Label spawnProbabilityDebug;

    public override void _Ready()
    {
        // if (GameManager.Instance == null)
        Instance = this;
        rng = new RandomNumberGenerator();
        playerRef = (Player)GetTree().GetNodesInGroup("Player")[0];
        waveNumber.Visible = false;
        gameEnemySpawnList.Add(enemySpawnList[0]);
        gameEnemySpawnList.Add(enemySpawnList[1]);
        SpawnEnemies();
        gameStart = true;
        centerText.Visible = false;
        UIButtons.Visible = false;
        UIButtons.ProcessMode = ProcessModeEnum.Disabled;

        //playerRef.CreateDagger();
        //playerRef.CreateShield();
    }

    public override void _Process(double delta)
    {
        if (!gameStart)
            return;


        if (Input.IsActionJustReleased("pause"))
        {
            if (!GetTree().Paused)
            {
                GetTree().Paused = true;
                pauseMenu.Show();
            }
            else
            {
                GetTree().Paused = false;
                pauseMenu.Hide();
            }
        }
        if (enemyParent.GetChildCount() == 0 && waveCount == maxWave)
        {
            GD.Print("Everyone's Dead!");
            if (!EndlessMode)
            {
                if (level < 10)
                {
                    StartNextLevel();
                }
                else
                {
                    centerText.Text = "YOU WIN!!";
                    centerText.Visible = true;
                }
            }
            else
            {
                StartNextLevel();
            }

        }
        else if (enemyParent.GetChildCount() == 0 && waveCount < maxWave)
        {
            waveCount++;
            waveNumber.Text = "" + waveCount;
            SpawnEnemies();
        }


        //Debug Stuff
        /*
        if (playerRef != null)//&& Engine.IsEditorHint())
        {
            playerDamageDebug.Text = "Player Damage: " + (playerRef.bulletDamage + playerRef.extraBulletDamage);
            killCountDebug.Text = "Killcount: " + enemyKillCounter;
            spawnProbabilityDebug.Text = "Probability of powerup: " + curPUpSpawnRate + "/3";
        }
        */
    }

    public void StartNextLevel()
    {
        level += 1;
        playerRef.Heal(1);
        if (level == 3)
            gameEnemySpawnList.Add(enemySpawnList[2]);
        if (level % 5 == 0)
            playerRef.UpgradeHealth(1);
        if (level > 4)
        {
            if (level % 10 == 0)
            {
                waveLevel++;
            }
            maxWave = waveLevel;
            waveCount = 1;
            waveNumber.Visible = true;
            waveNumber.Text = "" + waveCount;
        }
        SpawnEnemies();
    }


    public void SpawnEnemies()
    {
        enemyLevel = 0;
        levelNumber.Text = "" + level;
        int targetEnemyNum = level + 2;
        if (targetEnemyNum > 7)
        {
            targetEnemyNum = 7; //cap amount of enemies, replace with waves of enemies
        }
        Array<Marker2D> avaliableSpawnPoints = enemySpawnPoints;
        do
        {
            for (int i = 0; i < targetEnemyNum; i++)
            {
                rng.Randomize();
                int randIndex = rng.RandiRange(0, avaliableSpawnPoints.Count - 1);
                Marker2D spawnPoint = avaliableSpawnPoints[randIndex];
                if (spawnPoint.Position.DistanceTo(playerRef.Position) < 40)//Don't spawn enemies right on top of player
                {
                    //avaliableSpawnPoints.RemoveAt(randIndex);
                    continue;
                }
                else
                {

                    EnemyResource holder = gameEnemySpawnList.PickRandom();
                    if ((enemyLevel + holder.enemySpawnValue) > targetEnemyNum)
                        continue;
                    enemyLevel += holder.enemySpawnValue;
                    EnemyBase newEm = (EnemyBase)holder.enemyScene.Instantiate();
                    enemyParent.AddChild(newEm);
                    if (level <= 10)
                        newEm.Start(spawnPoint.Position);
                    else
                        newEm.Start(spawnPoint.Position, (level / 10f));
                    //avaliableSpawnPoints.RemoveAt(randIndex);

                }
            }

        }
        while (enemyLevel < targetEnemyNum);

    }

    public void EnemyDied(Vector2 enemyPositon)
    {
        Vector2 pos = enemyPositon;
        enemyKillCounter++;
        if (enemyKillCounter > targetKillCounter)
        {
            rng.Randomize();
            int powerUpCheck = rng.RandiRange(1, powerUpSpawnRate);
            if (powerUpCheck == curPUpSpawnRate)
            {
                SpawnPowerUp(pos);
                curPUpSpawnRate = 1;
                enemyKillCounter = 0;
                GD.Print("Spawn a power up!");

            }
            else
            {
                curPUpSpawnRate++;
                if (curPUpSpawnRate > powerUpSpawnRate)
                    curPUpSpawnRate = powerUpSpawnRate;
            }
        }
    }


    private void SpawnPowerUp(Vector2 position) //
    {
        rng.Randomize();
        int randomPower = rng.RandiRange(1, 10);
        int index = 0;
        if (randomPower < 5)
        {
            index = 0;
        }
        else if (randomPower >= 5 && randomPower < 9)
        {
            index = 1;
        }
        else if (randomPower == 9 && !playerRef.hasSuperPower)
        {
            index = 2;
        }
        else if (randomPower == 10 && !playerRef.hasSuperPower)
        {
            index = 3;
        }
        else
        {
            index = 0;
        }

        PickupBase newPUp = (PickupBase)powerUpList[index].Instantiate();
        GetTree().Root.AddChild(newPUp);
        newPUp.Start(position);
    }

    public void PlayerDeath()
    {
        centerText.Text = "Game Over...";
        centerText.Visible = true;
        UIButtons.Visible = true;
        UIButtons.ProcessMode = ProcessModeEnum.Pausable;
    }

    public void OnMenuButtonPressed()
    {
        foreach (Node2D node in GetTree().Root.GetChildren())
        {
            if (node.IsInGroup("Bullets"))
            {
                node.QueueFree();
            }
        }

        GetTree().ChangeSceneToFile("res://Scenes/start_screen.tscn");
    }

    public void OnQuitButtonPressed()
    {
        GetTree().Quit();
    }
}
