using PAREBRIK_ALIVIE.Items;
using PAREBRIK_ALIVIE.Biome;
using System.Diagnostics;
using PAREBRIK_ALIVIE.Battle.Enemy;
using System.Runtime.InteropServices;

namespace PAREBRIK_ALIVIE
{
    public partial class FormMap : Form
    {
        #region много картинок
        public static List<Image> landImages = new List<Image>() { Image.FromFile(@"ImageRecources\Grass\Grass1.png"), Image.FromFile(@"ImageRecources\Grass\Grass2.png"),
            Image.FromFile(@"ImageRecources\Grass\Grass3.png"), Image.FromFile(@"ImageRecources\Grass\Grass4.png"), Image.FromFile(@"ImageRecources\Grass\Grass5.png"),
        Image.FromFile(@"ImageRecources\Grass\Grass6.png")};
        public static Image imageEmptyLimonTreeDown = Image.FromFile(@"ImageRecources\Grass\EmptyLemonTreeDown.png");
        public static Image imageEmptyLimonTreeUp = Image.FromFile(@"ImageRecources\Grass\EmptyLemonTreeUp.png");
        public static Image imageLemonTreeWithLemonsDown = Image.FromFile(@"ImageRecources\Grass\LemonTreeWithLemonsDown.png");
        public static Image imageLemonTreeWithLemonsUp = Image.FromFile(@"ImageRecources\Grass\LemonTreeWithLemonsUp.png");
        public static List<Image> mountainImages = new List<Image>() { Image.FromFile(@"ImageRecources\Mountain\Stone1.png"),
            Image.FromFile(@"ImageRecources\Mountain\Stone2.png"), Image.FromFile(@"ImageRecources\Mountain\Stone3.png"),
        Image.FromFile(@"ImageRecources\Mountain\StoneMountainRock1.png") , Image.FromFile(@"ImageRecources\Mountain\StoneMountainRock2.png")
        , Image.FromFile(@"ImageRecources\Mountain\StoneMountainRock3.png")};
        public static List<Image> forestImages = new List<Image>() { Image.FromFile(@"ImageRecources\Forest\ForestGrass1.png"),
            Image.FromFile(@"ImageRecources\Forest\ForestGrass2.png"), Image.FromFile(@"ImageRecources\Forest\ForestGrass3.png"),
            Image.FromFile(@"ImageRecources\Forest\ForestGrass4.png"), Image.FromFile(@"ImageRecources\Forest\ForestGrass5.png"),
            Image.FromFile(@"ImageRecources\Forest\ForestGrass6.png")};
        public static List<Image> desertImages = new List<Image>() { Image.FromFile(@"ImageRecources\Desert\Sand1.png"),
            Image.FromFile(@"ImageRecources\Desert\Sand2.png"), Image.FromFile(@"ImageRecources\Desert\Sand3.png"),Image.FromFile(@"ImageRecources\Desert\Sand4.png"),
            Image.FromFile(@"ImageRecources\Desert\Sand5.png"), Image.FromFile(@"ImageRecources\Desert\Sand6.png")};
        //public static List<Image> desertMergeImages = new List<Image>() { Image.FromFile(@"ImageRecources\Desert\SandMergeUpLeft.png"),
        //    Image.FromFile(@"ImageRecources\Desert\SandMergeUp.png"), Image.FromFile(@"ImageRecources\Desert\SandMergeUpRight.png"),
        //    Image.FromFile(@"ImageRecources\Desert\SandMergeRight.png"), Image.FromFile(@"ImageRecources\Desert\SandMergeDownRight.png"),
        //    Image.FromFile(@"ImageRecources\Desert\SandMergeDown.png"), Image.FromFile(@"ImageRecources\Desert\SandMergeDownLeft.png"),
        //    Image.FromFile(@"ImageRecources\Desert\SandMergeLeft.png")};
        public static List<Image> villageGrassImages = new List<Image>() { Image.FromFile(@"ImageRecources\Village\VillageGrass1.png"), Image.FromFile(@"ImageRecources\Village\VillageGrass2.png"),
            Image.FromFile(@"ImageRecources\Village\VillageGrass3.png"), Image.FromFile(@"ImageRecources\Village\VillageGrass4.png"), Image.FromFile(@"ImageRecources\Village\VillageGrass5.png"),
        Image.FromFile(@"ImageRecources\Village\VillageGrass6.png")};
        public static List<Image> villagePavementImages = new List<Image>() { Image.FromFile(@"ImageRecources\Village\VillagePavement1.png"),
            Image.FromFile(@"ImageRecources\Village\VillagePavement2.png")};
        public static List<Image> villageHouseImages = new List<Image>() { Image.FromFile(@"ImageRecources\Village\VillageHouseRoofLeft.png"),
            Image.FromFile(@"ImageRecources\Village\VillageHouseRoofRight.png"),Image.FromFile(@"ImageRecources\Village\VillageHouseUpLeft.png"),
        Image.FromFile(@"ImageRecources\Village\VillageHouseUpRight.png"), Image.FromFile(@"ImageRecources\Village\VillageHouseDownLeft.png"),
        Image.FromFile(@"ImageRecources\Village\VillageHouseDownRight.png"), Image.FromFile(@"ImageRecources\Village\VillageHouseRoofLeftWithFence.png") ,
        Image.FromFile(@"ImageRecources\Village\VillageHouseRoofRightWithFence.png"), Image.FromFile(@"ImageRecources\Village\VillageHouseDownLeftWithFence.png"),
        Image.FromFile(@"ImageRecources\Village\VillageHouseDownRightWithFence.png")};
        public static List<Image> villageFenceImages = new List<Image>() { Image.FromFile(@"ImageRecources\Village\FenceLeftUp.png"),
            Image.FromFile(@"ImageRecources\Village\FenceUp.png"),Image.FromFile(@"ImageRecources\Village\FenceRightUp.png"),
        Image.FromFile(@"ImageRecources\Village\FenceRight.png"), Image.FromFile(@"ImageRecources\Village\FenceRightDown.png"),
        Image.FromFile(@"ImageRecources\Village\FenceDown.png"), Image.FromFile(@"ImageRecources\Village\FenceLeftDown.png") ,
        Image.FromFile(@"ImageRecources\Village\FenceLeft.png")};
        public static List<Image> villageInhabitantImages = new List<Image>() { Image.FromFile(@"ImageRecources\Village\InhabitantOnTheGrass.png"),
            Image.FromFile(@"ImageRecources\Village\InhabitantWithQuestOnTheGrass.png"),Image.FromFile(@"ImageRecources\Village\InhabitantOnThePavement.png"),
        Image.FromFile(@"ImageRecources\Village\InhabitantWithQuestOnThePavement.png"), Image.FromFile(@"ImageRecources\Village\InhabitantWithProcessQuestOnTheGrass.png"), 
            Image.FromFile(@"ImageRecources\Village\InhabitantWithProcessQuestOnThePavement.png")};
        // Главный герой
        #region Главный герой
        public static List<Image> listImagesOfMainCharacter = new List<Image>() { Image.FromFile(@"ImageRecources\Knight\KnightFront.png"),
            Image.FromFile(@"ImageRecources\Knight\KnightRight.png"),Image.FromFile(@"ImageRecources\Knight\KnightBack.png"),
        Image.FromFile(@"ImageRecources\Knight\KnightLeft.png")};
        public static Image imageAttackKnightUp = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackKnightUp.png");
        public static Image imageAttackKnightRight = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackKnightRight.png");
        public static Image imageAttackKnightDown = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackKnightDown.png");
        public static Image imageAttackKnightLeft = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackKnightLeft.png");
        public static Image imageAttackSwordUp = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackSwordUp.png");
        public static Image imageAttackSwordRight = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackSwordRight.png");
        public static Image imageAttackSwordDown = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackSwordDown.png");
        public static Image imageAttackSwordLeft = Image.FromFile(@"ImageRecources\AttackOnMainMap\AttackSwordLeft.png");
        #endregion
        public static Image imageAppleOnTheForestGrass = Image.FromFile(@"ImageRecources\Items\Food\AppleOnTheGrass.png");
        public static Image imageLemonOnTheGrass = Image.FromFile(@"ImageRecources\Items\Food\LemonOnTheGrass.png");
        public static Image imageStoneMountainBelow = Image.FromFile(@"ImageRecources\Mountain\StoneMountainBelow.png");
        public static Image imageStoneMountainAbove = Image.FromFile(@"ImageRecources\Mountain\StoneMountainAbove.png");
        public static Image imageForestTreeBelow = Image.FromFile(@"ImageRecources\Forest\ForestTreeBelow.png");
        public static Image imageForestTreeAbove = Image.FromFile(@"ImageRecources\Forest\ForestTreeAbove.png");
        public static List<Image> listForestRoad = new List<Image> { Image.FromFile(@"ImageRecources\Forest\ForestRoad1.png"),
            Image.FromFile(@"ImageRecources\Forest\ForestRoad2.png") };
        public static List<Image> listImagesOfTavern = new List<Image>() { Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern1.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern2.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern3.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern4.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern5.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern6.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern7.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern8.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern9.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern10.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern11.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern12.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern13.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern14.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern15.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern16.png"),Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern17.png"),
        Image.FromFile(@"ImageRecources\Village\Tavern\VillageTavern18.png")};
        public static List<Image> listImagesOfForge = new List<Image>() { Image.FromFile(@"ImageRecources\Village\Forge\VillageForge1.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge2.png"),Image.FromFile(@"ImageRecources\Village\Forge\VillageForge3.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge4.png"),Image.FromFile(@"ImageRecources\Village\Forge\VillageForge5.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge6.png"),Image.FromFile(@"ImageRecources\Village\Forge\VillageForge7.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge8.png"),Image.FromFile(@"ImageRecources\Village\Forge\VillageForge9.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge10.png"),Image.FromFile(@"ImageRecources\Village\Forge\VillageForge11.png"),
        Image.FromFile(@"ImageRecources\Village\Forge\VillageForge12.png"),};
        public static Image imageError = Image.FromFile(@"ImageRecources\Error.png");
        #region Враги
        public static Image imageBrigandOnTheForestGrass = Image.FromFile(@"ImageRecources\Battle\Enemy\BrigandOnTheForestGrass.png");
        public static Image imageDarkKnightOnTheStone = Image.FromFile(@"ImageRecources\Battle\Enemy\DarkKnightOnTheStone.png");
        public static Image imageFennecOnTheSand = Image.FromFile(@"ImageRecources\Battle\Enemy\FennecOnTheSand.png");
        public static List<Image> listRabbitOnTheForestGrass = new List<Image> { Image.FromFile(@"ImageRecources\Battle\Enemy\RabbitOnTheForestGrass.png"),
            Image.FromFile(@"ImageRecources\Battle\Enemy\RabbitOnTheForestGrass2.png")};
        public static Image imageTrader = Image.FromFile(@"ImageRecources\Village\Trader\Trader.png");
        #endregion

        #endregion
        #region Обьявление форм
        public static FormForge formForge = new FormForge();
        public static FormInventory formInventory = new FormInventory();
        public static FormTest formTest = new FormTest();
        public static FormQuestsList formQuestsList = new FormQuestsList();
        public static FormCompass formCompass = new FormCompass();
        public static FormEquipment formEquipment = new FormEquipment();
        public static FormTrader formTrader = new FormTrader();
        #endregion

        public int[] location = new int[2]; //отслеживание центральной координаты, где первый Y, а второй X
        public MyPictureBox[,] matrixMap = new MyPictureBox[1001, 1001]; //карта
        public double[,] matrixMapNumbers = new double[1001, 1001];
        public List<List<Biome.Biome>> listOfBiomes = new List<List<Biome.Biome>>();
        public ClassMainCharacterPictureBox ClassMainCharacterPictureBox { get; set; }
        public List<MyPictureBox> listOfVillagers = new List<MyPictureBox>();

        #region Музыка
        MusicPlayer playerMainTheme = new MusicPlayer(@"ImageRecources\Grass\Music\WorldMainTheme.wav");
        #endregion
        #region Ограничение в скорости ходьбы
        public Stopwatch stopwatch = new Stopwatch();
        public int IntervalBetweenSteps = 150;
        #endregion
        #region ЧИТЫ
        public static bool PenetrableOn = false;
        #endregion
        public bool ProcessInWork { get; set; } = false;
        public FormMap()
        {
            InitializeComponent();

            this.ControlBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.UserPaint, true);
            this.UpdateStyles();

            List<Biome.Biome> listOfBiomeMountains = new List<Biome.Biome>();
            List<Biome.Biome> listOfBiomeForests = new List<Biome.Biome>();
            List<Biome.Biome> listOfBiomeDeserts = new List<Biome.Biome>();
            listOfBiomes.Add(listOfBiomeMountains); listOfBiomes.Add(listOfBiomeForests); listOfBiomes.Add(listOfBiomeDeserts);

            int[] Location_vr = { 500, 500 };
            location = Location_vr;

            #region Генерация мира цифрами
            Thread t2 = new Thread(new ThreadStart(GenerateMatrixMapNumbers2));
            t2.Start();
            GenerateMatrixMapNumbers1();
            t2.Join();

            GenerateVillage();
            GenerateMountains();
            GenerateForests();
            GenerateDeserts();
            ExtraGenerateFieldsOfGrass();
            #endregion

            if (true)
            {
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                bool damageable = false;
                MyPictureBox myPictureBox1 = new MyPictureBox(0, 0, interactionable, penetratable,
                    questSpawnable, heroHideable, damageable, CreateObject(10.301), imageError, 10.301);
                MyPictureBox myPictureBox2 = new MyPictureBox(0, 0, interactionable, penetratable,
    questSpawnable, heroHideable, damageable, CreateObject(10.201), imageError, 10.201);

                ClassMainCharacter mainCharacter = new ClassMainCharacter(11.0, "Name", 100, 100, 0, 1, 10, 1.3,
                    myPictureBox1, myPictureBox2, 1,1);
                ClassMainCharacterPictureBox = new ClassMainCharacterPictureBox(mainCharacter);
            }

            //
            // восклицатеьный знак жителю
            //

            matrixMapNumbers[488, 500] = 5.601;
            matrixMapNumbers[488, 504] = 5.601;
            matrixMapNumbers[488, 508] = 5.601;
            matrixMapNumbers[488, 512] = 5.601;

            matrixMapNumbers[500, 504] = 5.611;
            matrixMapNumbers[500, 508] = 5.601;
            matrixMapNumbers[500, 512] = 5.601;

            //
            // заполняем центральные 9*9
            //

            for (int i = 496, y = 0; i <= 504 + 1; y += 100, i++)
            {
                for (int j = 496, x = 0; j <= 504 + 1; x += 100, j++)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    bool damageable = false;
                    Features(matrixMapNumbers[i, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                    MyPictureBox myPictureBox = new MyPictureBox(x, y, interactionable, penetratable,
                        questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[i, j]), GetImage(matrixMapNumbers[i, j]), matrixMapNumbers[i, j]);

                    matrixMap[i, j] = myPictureBox;
                    this.Controls.Add(myPictureBox);
                    myPictureBox.Click += FormMap_Click;
                }
            }

            matrixMap[location[0], location[1]].Controls.Add(ClassMainCharacterPictureBox);

            //
            //квест
            //
            for (int j = 500; j < 512 + 1; j += 4)
            {
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                bool damageable = false;
                Features(matrixMapNumbers[488, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                MyPictureBox myPictureBox = new MyPictureBox(488, j, interactionable, penetratable,
                    questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[488, j]), GetImage(matrixMapNumbers[488, j]), matrixMapNumbers[488, j]);

                matrixMap[488, j] = myPictureBox;
            }
            for (int j = 508; j < 512 + 1; j += 4)
            {
                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                bool damageable = false;
                Features(matrixMapNumbers[500, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                MyPictureBox myPictureBox = new MyPictureBox(500, j, interactionable, penetratable,
                    questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[500, j]), GetImage(matrixMapNumbers[500, j]), matrixMapNumbers[500, j]);

                matrixMap[500, j] = myPictureBox;
            }

            listOfVillagers.Add(matrixMap[488, 500]);
            listOfVillagers.Add(matrixMap[488, 504]);
            listOfVillagers.Add(matrixMap[488, 508]);
            listOfVillagers.Add(matrixMap[488, 512]);

            listOfVillagers.Add(matrixMap[500, 504]);
            listOfVillagers.Add(matrixMap[500, 508]);
            listOfVillagers.Add(matrixMap[500, 512]);

            ((FormQuest)matrixMap[500, 504].myObject).VisibleChanged += FormQuest_VisibleChanged;


        }
        #region генерация 1_000_000 полей
        public void GenerateMatrixMapNumbers1()
        {

            for (int i = 0; i < 500; i++)
            {
                for (int j = 0; j < matrixMapNumbers.GetLength(1); j++)
                {
                    matrixMapNumbers[i, j] = 1.0;
                }
            }
        }
        public void GenerateMatrixMapNumbers2()
        {

            for (int i = 500; i < matrixMapNumbers.GetLength(0); i++)
            {
                for (int j = 0; j < matrixMapNumbers.GetLength(1); j++)
                {
                    matrixMapNumbers[i, j] = 1.0;
                }
            }
        }
        #endregion
        public void GlobalRebuild()
        {
            try
            {
                MessageBox.Show("ВЫ ДОСТИГЛИ ПРИДЕЛА ДЕСКРИПТЕРОВ, ПРОИСХОДИТ ОСВОБОЖДЕНИЕ ПАМЯТИ, ПОДОЖДИТЕ! вообще не ожидал, что вы дойдёте......");
                for (int i = 0; i < matrixMap.GetLength(0); i++)
                {
                    for (int j = 0; j < matrixMapNumbers.GetLength(1); j++)
                    {
                        if (matrixMap[i, j] != null)
                        {
                            if (this.Controls.Contains(matrixMap[i, j]) || (480<i && i< 520 && 480<j && j<520))
                            {

                            }
                            else
                            {
                                matrixMap[i, j].Dispose();
                                matrixMap[i, j] = null;
                            }
                        }
                    }
                }

                //for (int i = location[0] - 4, y = 0; i < location[0] + 4; y += 100, i++)
                //{
                //    for (int j = location[1] - 4, x = 0; j < location[1] + 4; x += 100, j++)
                //    {
                //        bool interactionable = false;
                //        bool penetratable = false;
                //        bool questSpawnable = false;
                //        bool heroHideable = false;
                //        bool damageable = false;
                //        Features(matrixMapNumbers[i, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                //        MyPictureBox myPictureBox = new MyPictureBox(x, y, interactionable, penetratable,
                //            questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[i, j]), GetImage(matrixMapNumbers[i, j]), matrixMapNumbers[i, j]);

                //        matrixMap[i, j] = myPictureBox;
                //        this.Controls.Add(myPictureBox);
                //        myPictureBox.Click += FormMap_Click;
                //    }
                //}

                //ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((ClassMainCharacter)ClassMainCharacterPictureBox.myObject).Derection);
                //matrixMap[location[0], location[1]].Controls.Add(ClassMainCharacterPictureBox);
            }
            catch
            {

            }
        }
        #region Генерация по направлениям
        public void WGenerate()
        {
            for (int j = location[1] - 4; j < location[1] + 4 + 1; j++)
            {
                if (matrixMap[location[0] - 5, j] == null)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    bool damageable = false;
                    Features(matrixMapNumbers[location[0] - 5, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                    MyPictureBox myPictureBox = new MyPictureBox(matrixMap[location[0] - 4, j].Location.X,
                        matrixMap[location[0] - 4, j].Location.Y - 100, interactionable, penetratable,
                        questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[location[0] - 5, j]), GetImage(matrixMapNumbers[location[0] - 5, j]), matrixMapNumbers[location[0] - 5, j]);

                    matrixMap[location[0] - 5, j] = myPictureBox;
                    this.Controls.Add(myPictureBox);
                    this.Controls.Remove(matrixMap[location[0] + 4, j]);
                    myPictureBox.Click += FormMap_Click;
                }
                else
                {
                    matrixMap[location[0] - 5, j].Location = new Point(matrixMap[location[0] - 4, j].Location.X,
                        matrixMap[location[0] - 4, j].Location.Y - 100);
                    this.Controls.Add(matrixMap[location[0] - 5, j]);
                    this.Controls.Remove(matrixMap[location[0] + 4, j]);
                }
            }
        }
        public void SGenerate()
        {
            for (int j = location[1] - 4; j < location[1] + 4 + 1; j++)
            {
                if (matrixMap[location[0] + 5, j] == null)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    bool damageable = false;
                    Features(matrixMapNumbers[location[0] + 5, j], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                    MyPictureBox myPictureBox = new MyPictureBox(matrixMap[location[0] + 4, j].Location.X,
                        matrixMap[location[0] + 4, j].Location.Y + 100, interactionable, penetratable,
                        questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[location[0] + 5, j]), GetImage(matrixMapNumbers[location[0] + 5, j]), matrixMapNumbers[location[0] + 5, j]);

                    matrixMap[location[0] + 5, j] = myPictureBox;
                    this.Controls.Add(myPictureBox);
                    this.Controls.Remove(matrixMap[location[0] - 4, j]);
                    myPictureBox.Click += FormMap_Click;
                }
                else
                {
                    matrixMap[location[0] + 5, j].Location = new Point(matrixMap[location[0] + 4, j].Location.X,
                        matrixMap[location[0] + 4, j].Location.Y + 100);
                    this.Controls.Add(matrixMap[location[0] + 5, j]);
                    this.Controls.Remove(matrixMap[location[0] - 4, j]);
                }
            }
        }
        public void AGenerate()
        {
            for (int i = location[0] - 4; i < location[0] + 4 + 1; i++)
            {
                if (matrixMap[i, location[1] - 5] == null)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    bool damageable = false;
                    Features(matrixMapNumbers[i, location[1] - 5], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                    MyPictureBox myPictureBox = new MyPictureBox(matrixMap[i, location[1] - 4].Location.X - 100,
                        matrixMap[i, location[1] - 4].Location.Y, interactionable, penetratable,
                        questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[i, location[1] - 5]), GetImage(matrixMapNumbers[i, location[1] - 5]), matrixMapNumbers[i, location[1] - 5]);

                    matrixMap[i, location[1] - 5] = myPictureBox;
                    this.Controls.Add(myPictureBox);
                    this.Controls.Remove(matrixMap[i, location[1] + 4]);
                    myPictureBox.Click += FormMap_Click;
                }
                else
                {
                    matrixMap[i, location[1] - 5].Location = new Point(matrixMap[i, location[1] - 4].Location.X - 100,
                        matrixMap[i, location[1] + 4].Location.Y);
                    this.Controls.Add(matrixMap[i, location[1] - 5]);
                    this.Controls.Remove(matrixMap[i, location[1] + 4]);
                }
            }
        }
        public void DGenerate()
        {
            for (int i = location[0] - 4; i < location[0] + 4 + 1; i++)
            {
                if (matrixMap[i, location[1] + 5] == null)
                {
                    bool interactionable = false;
                    bool penetratable = false;
                    bool questSpawnable = false;
                    bool heroHideable = false;
                    bool damageable = false;
                    Features(matrixMapNumbers[i, location[1] + 5], ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                    MyPictureBox myPictureBox = new MyPictureBox(matrixMap[i, location[1] + 4].Location.X + 100,
                        matrixMap[i, location[1] + 4].Location.Y, interactionable, penetratable,
                        questSpawnable, heroHideable, damageable, CreateObject(matrixMapNumbers[i, location[1] + 5]), GetImage(matrixMapNumbers[i, location[1] + 5]), matrixMapNumbers[i, location[1] + 5]);

                    matrixMap[i, location[1] + 5] = myPictureBox;
                    this.Controls.Add(myPictureBox);
                    this.Controls.Remove(matrixMap[i, location[1] - 4]);
                    myPictureBox.Click += FormMap_Click;
                }
                else
                {
                    matrixMap[i, location[1] + 5].Location = new Point(matrixMap[i, location[1] + 4].Location.X + 100,
                        matrixMap[i, location[1] + 4].Location.Y);
                    this.Controls.Add(matrixMap[i, location[1] + 5]);
                    this.Controls.Remove(matrixMap[i, location[1] - 4]);
                }
            }
        }
        #endregion
        #region Генерация Биомов
        public void GenerateVillage()
        {
            for (int i = 485-3; i < 516+2 + 1; i++) // добавляю +3 и - 3 чтобы сгладить город
            {
                for (int j = 485-3; j < 516+2 + 1; j++) // добавляю +2, так как был баг и не деформировалась часть
                {
                    matrixMapNumbers[i, j] = 5.3;
                }
            }

            int x = 485 - 3;
            int y = 485 - 3;
            Random random = new Random();
            int endOfNumberOfRounds = random.Next(1, 2 + 1);
            for (int numberOfRounds = 1; numberOfRounds < endOfNumberOfRounds + 1; numberOfRounds++)
            {
                double[,] matrixBiome = new double[37 + 2, 37 + 2]; // 37 это корень квадратный из 516+3-(485-3)
                for (int i = 0; i < 37; i++)
                {
                    for (int j = 0; j < 37; j++)
                    {
                        matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                    }
                }
                for (int i = 0; i < 37; i++)
                {
                    for (int j = 0; j < 37; j++)
                    {
                        if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2.0 && matrixMapNumbers[y + i, x + j] == 5.3)
                        {
                            matrixMapNumbers[y + i, x + j] = 1.0;
                        }
                    }
                }
            }

            //
            // деформируем
            //

            int endOfNumberOfDeformation = random.Next(1, 3 + 1);
            for (int numberOfDeformation = 1; numberOfDeformation < endOfNumberOfDeformation + 1; numberOfDeformation++)
            {
                double[,] matrixBiome = new double[37 + 2, 37 + 2];
                for (int i = 0; i < 37; i++)
                {
                    for (int j = 0; j < 37; j++)
                    {
                        matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                    }
                }
                for (int i = 0; i < 37; i++)
                {
                    for (int j = 0; j < 37; j++)
                    {
                        if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 1 || NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2 ||
                            NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 3)
                        {
                            if (random.Next(1, 3 + 1) == 1)
                            {
                                matrixMapNumbers[y + i, x + j] = 1.0;
                            }

                        }
                    }
                }
            }

            for (int i = 485; i < 516  + 1; i++) // добавляю +3 и - 3 чтобы сгладить город
            {
                for (int j = 485; j < 516  + 1; j++) // добавляю +2, так как был баг и не деформировалась часть
                {
                    matrixMapNumbers[i, j] = 5.3;
                }
            }

            //
            // верхния часть заборов рядом с домами
            //

            for (int j = 499; j < 514 + 1; j++) { matrixMapNumbers[485, j] = 5.502; }
            for (int j = 499; j < 514 + 1; j++) { matrixMapNumbers[487, j] = 5.5021; }

            // 4 угла

            matrixMapNumbers[485, 498] = 5.503; matrixMapNumbers[485, 515] = 5.5031;
            matrixMapNumbers[487, 498] = 5.5033; matrixMapNumbers[487, 515] = 5.5032;

            // вертикальные заборы

            matrixMapNumbers[486, 498] = 5.501; matrixMapNumbers[486, 515] = 5.5011;

            //
            // верхние дома
            //

            // 1

            matrixMapNumbers[485, 500] = 5.41011; matrixMapNumbers[485, 501] = 5.41021;
            matrixMapNumbers[486, 500] = 5.4103; matrixMapNumbers[486, 501] = 5.4104;
            matrixMapNumbers[487, 500] = 5.41051; matrixMapNumbers[487, 501] = 5.41061;

            // 2

            matrixMapNumbers[485, 504] = 5.41011; matrixMapNumbers[485, 505] = 5.41021;
            matrixMapNumbers[486, 504] = 5.4103; matrixMapNumbers[486, 505] = 5.4104;
            matrixMapNumbers[487, 504] = 5.41051; matrixMapNumbers[487, 505] = 5.41061;

            // 3

            matrixMapNumbers[485, 508] = 5.41011; matrixMapNumbers[485, 509] = 5.41021;
            matrixMapNumbers[486, 508] = 5.4103; matrixMapNumbers[486, 509] = 5.4104;
            matrixMapNumbers[487, 508] = 5.41051; matrixMapNumbers[487, 509] = 5.41061;

            // 4

            matrixMapNumbers[485, 512] = 5.41011; matrixMapNumbers[485, 513] = 5.41021;
            matrixMapNumbers[486, 512] = 5.4103; matrixMapNumbers[486, 513] = 5.4104;
            matrixMapNumbers[487, 512] = 5.41051; matrixMapNumbers[487, 513] = 5.41061;

            //
            // заборы нижняя часть домов
            //

            for (int j = 499; j < 514 + 1; j++) { matrixMapNumbers[497, j] = 5.502; }
            for (int j = 499; j < 514 + 1; j++) { matrixMapNumbers[499, j] = 5.5021; }

            // убираем лишние заборы

            for (int i = 497; i < 499 + 1; i++) { for (int j = 506; j < 507 + 1; j++) { matrixMapNumbers[i, j] = 5.3; } }

            // заборы по бокам внизу


            // 4 угла

            matrixMapNumbers[497, 498] = 5.503; matrixMapNumbers[497, 515] = 5.5031;
            matrixMapNumbers[499, 498] = 5.5033; matrixMapNumbers[499, 515] = 5.5032;

            // вертикальные заборы

            matrixMapNumbers[498, 498] = 5.501; matrixMapNumbers[498, 515] = 5.5011;

            //
            // нижние дома
            //

            // 1

            matrixMapNumbers[497, 500] = 5.41011; matrixMapNumbers[497, 501] = 5.41021;
            matrixMapNumbers[498, 500] = 5.4103; matrixMapNumbers[498, 501] = 5.4104;
            matrixMapNumbers[499, 500] = 5.41051; matrixMapNumbers[499, 501] = 5.41061;

            // 2

            matrixMapNumbers[497, 504] = 5.41011; matrixMapNumbers[497, 505] = 5.4102;
            matrixMapNumbers[498, 504] = 5.4103; matrixMapNumbers[498, 505] = 5.4104;
            matrixMapNumbers[499, 504] = 5.41051; matrixMapNumbers[499, 505] = 5.4106;

            // 3

            matrixMapNumbers[497, 508] = 5.4101; matrixMapNumbers[497, 509] = 5.41021;
            matrixMapNumbers[498, 508] = 5.4103; matrixMapNumbers[498, 509] = 5.4104;
            matrixMapNumbers[499, 508] = 5.4105; matrixMapNumbers[499, 509] = 5.41061;
            
            // 4

            matrixMapNumbers[497, 512] = 5.41011; matrixMapNumbers[497, 513] = 5.41021;
            matrixMapNumbers[498, 512] = 5.4103; matrixMapNumbers[498, 513] = 5.4104;
            matrixMapNumbers[499, 512] = 5.41051; matrixMapNumbers[499, 513] = 5.41061;

            //
            // дороги
            // горизонтальные
            //

            for (int i = 489; i < 496 + 1; i++)
            {
                for (int j = 498; j < 515 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }


            for (int i = 490; i < 495 + 1; i++)
            {
                for (int j = 499; j < 514 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.32;
                }
            }

            //

            for (int i = 492; i < 493 + 1; i++)
            {
                for (int j = 486; j < 497 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 500; i < 501 + 1; i++)
            {
                for (int j = 486; j < 515 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 507; i < 508 + 1; i++)
            {
                for (int j = 486; j < 509 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 514; i < 515 + 1; i++)
            {
                for (int j = 496; j < 507 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //
            // вертикальные
            //


            for (int i = 488; i < 491 + 1; i++)
            {
                for (int j = 490; j < 491 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 492; i < 508 + 1; i++)
            {
                for (int j = 486; j < 487 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 496; i < 516 + 1; i++)
            {
                for (int j = 506; j < 507 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int i = 498; i < 499 + 1; i++)
            {
                for (int j = 491; j < 492 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.31;
                }
            }

            //

            for (int j = 496; j < 497 + 1; j++)
            {
                matrixMapNumbers[513, j] = 5.31;
            }

            //

            matrixMapNumbers[506, 505] = 5.31;
            matrixMapNumbers[506, 508] = 5.31;
            matrixMapNumbers[509, 505] = 5.31;
            matrixMapNumbers[509, 508] = 5.31;

            //

            for (int i = 507; i < 508 + 1; i++)
            {
                for (int j = 506; j < 507 + 1; j++)
                {
                    matrixMapNumbers[i, j] = 5.3;
                }
            }

            //
            // таверна
            //

            matrixMapNumbers[495, 490] = 5.7101; matrixMapNumbers[495, 491] = 5.7102; matrixMapNumbers[495, 492] = 5.7103; matrixMapNumbers[495, 493] = 5.7104; matrixMapNumbers[495, 494] = 5.7105; matrixMapNumbers[495, 495] = 5.7106;
            matrixMapNumbers[496, 490] = 5.7112; matrixMapNumbers[496, 491] = 5.7111; matrixMapNumbers[496, 492] = 5.7110; matrixMapNumbers[496, 493] = 5.7109; matrixMapNumbers[496, 494] = 5.7108; matrixMapNumbers[496, 495] = 5.7107;
            matrixMapNumbers[497, 490] = 5.7113; matrixMapNumbers[497, 491] = 5.7114; matrixMapNumbers[497, 492] = 5.7115; matrixMapNumbers[497, 493] = 5.7116; matrixMapNumbers[497, 494] = 5.7117; matrixMapNumbers[497, 495] = 5.7118;


            //
            // кузница
            //

            matrixMapNumbers[485, 489] = 5.7201; matrixMapNumbers[485, 490] = 5.7202; matrixMapNumbers[485, 491] = 5.7203; matrixMapNumbers[485, 492] = 5.7204;
            matrixMapNumbers[486, 489] = 5.7208; matrixMapNumbers[486, 490] = 5.7207; matrixMapNumbers[486, 491] = 5.7206; matrixMapNumbers[486, 492] = 5.7205;
            matrixMapNumbers[487, 489] = 5.7209; matrixMapNumbers[487, 490] = 5.7210; matrixMapNumbers[487, 491] = 5.7211; matrixMapNumbers[487, 492] = 5.7212;

            //
            // создаём жителей
            //

            //верх

            matrixMapNumbers[488, 500] = 5.601;
            matrixMapNumbers[488, 504] = 5.601;
            matrixMapNumbers[488, 508] = 5.601;
            matrixMapNumbers[488, 512] = 5.601;

            //низ

            matrixMapNumbers[500, 504] = 5.601;
            matrixMapNumbers[500, 508] = 5.601;
            matrixMapNumbers[500, 512] = 5.601;

            //Торговец

            matrixMapNumbers[498, 493] = 5.63;
        }
        public void GenerateMountains()
        {
            Random random = new Random();
            int x;
            int y;
            int endOfNumberOfGenerations = random.Next(50, 75 + 1);
            //MessageBox.Show(Convert.ToString(endOfNumberOfGenerations));
            for (int numberOfGenerations = 1; numberOfGenerations < endOfNumberOfGenerations + 1; numberOfGenerations++)
            {
                BiomeMountains biomeMountains = new BiomeMountains();
                while (true)
                {
                StartPosition:
                    y = random.Next(0, 1000 + 1); //выбираем индексы генерации
                    x = random.Next(0, 1000 + 1);
                    try
                    {
                        //
                        // проверяем на находящиеся рядом горы
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                        {
                            if (matrixMapNumbers[y - 1, x - 1] != 1.0 || matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeMountains.size)), x - 1] != 1.0 ||
                                matrixMapNumbers[y - 1, x + Convert.ToInt32(Math.Sqrt(biomeMountains.size))] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeMountains.size)), x + Convert.ToInt32(Math.Sqrt(biomeMountains.size))] != 1.0 ||
                                matrixMapNumbers[y + i, x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x - 1] != 1.0 || matrixMapNumbers[y - 1, x + i] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeMountains.size)), x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeMountains.size))] != 1.0)
                            {
                                goto StartPosition;
                            }
                        }

                        //
                        // заполняем квадрат гор
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                            {
                                matrixMapNumbers[i + y, j + x] = 2.0;
                            }
                        }

                        //
                        //скругляем
                        //

                        int endOfNumberOfRounds = random.Next(2, 4 + 1);
                        for (int numberOfRounds = 1; numberOfRounds < endOfNumberOfRounds + 1; numberOfRounds++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeMountains.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeMountains.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2.0 && matrixMapNumbers[y + i, x + j] == 2.0)
                                    {
                                        matrixMapNumbers[y + i, x + j] = 1.0;
                                    }
                                }
                            }
                        }

                        //
                        // деформируем
                        //

                        int endOfNumberOfDeformation = random.Next(3, 5 + 1);
                        for (int numberOfDeformation = 1; numberOfDeformation < endOfNumberOfDeformation + 1; numberOfDeformation++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeMountains.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeMountains.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 1 || NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2 ||
                                        NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 3)
                                    {
                                        if (random.Next(1, 6 + 1) == 1)
                                        {
                                            matrixMapNumbers[y + i, x + j] = 1.0;
                                        }

                                    }
                                }
                            }
                        }

                        //
                        // расставляем индексы
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)) + 1; i++) // +1 так как внизу может заспавнится дерево, и мы не дотямся
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                            {
                                if (matrixMapNumbers[y + i - 1, x + j] == 2.2) { matrixMapNumbers[y + i, x + j] = 2.1; }
                                if (matrixMapNumbers[y + i, x + j] == 2.0 && matrixMapNumbers[y + i + 1, x + j] == 2.0 && random.Next(1, 10 + 1) == 1)
                                {
                                    matrixMapNumbers[y + i, x + j] = 2.2;
                                }
                                else if (matrixMapNumbers[y + i, x + j] == 2.0 && random.Next(1, 8 + 1) == 1)
                                {
                                    matrixMapNumbers[y + i, x + j] = 2.4;
                                }
                                else if (matrixMapNumbers[y + i, x + j] == 2.0)
                                {
                                    matrixMapNumbers[y + i, x + j] = 2.3;
                                }

                            }
                        }

                        //
                        // Враги
                        //

                        //Тёмный рыцарь

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
                            {
                                if (matrixMapNumbers[i + y, j + x] == 2.3 && random.Next(1, 200 + 1) == 1)
                                { matrixMapNumbers[i + y, j + x] = 12.21; }
                            }
                        }

                        //
                        // добавляем сгенерированный биом в лист, и завершаем бесконечный цикл
                        //

                        listOfBiomes[0].Add(biomeMountains);
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
        }
        public void GenerateForests()
        {
            Random random = new Random();
            int x;
            int y;
            int endOfNumberOfGenerations = random.Next(150, 200 + 1);
            //MessageBox.Show(Convert.ToString(endOfNumberOfGenerations));
            for (int numberOfGenerations = 1; numberOfGenerations < endOfNumberOfGenerations + 1; numberOfGenerations++)
            {
                BiomeForests biomeForests = new BiomeForests();
                while (true)
                {
                StartPosition:
                    y = random.Next(0, 1000 + 1); //выбираем индексы генерации
                    x = random.Next(0, 1000 + 1);
                    try
                    {
                        //
                        // проверяем на находящиеся рядом горы
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                        {
                            if (matrixMapNumbers[y - 1, x - 1] != 1.0 || matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeForests.size)), x - 1] != 1.0 ||
                                matrixMapNumbers[y - 1, x + Convert.ToInt32(Math.Sqrt(biomeForests.size))] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeForests.size)), x + Convert.ToInt32(Math.Sqrt(biomeForests.size))] != 1.0 ||
                                matrixMapNumbers[y + i, x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x - 1] != 1.0 || matrixMapNumbers[y - 1, x + i] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeForests.size)), x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeForests.size))] != 1.0)
                            {
                                goto StartPosition;
                            }
                        }

                        //
                        // заполняем квадрат гор
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                            {
                                matrixMapNumbers[i + y, j + x] = 3.0;
                            }
                        }

                        //
                        //скругляем
                        //

                        int endOfNumberOfRounds = random.Next(2, 4 + 1);
                        for (int numberOfRounds = 1; numberOfRounds < endOfNumberOfRounds + 1; numberOfRounds++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeForests.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeForests.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2.0 && matrixMapNumbers[y + i, x + j] == 3.0)
                                    {
                                        matrixMapNumbers[y + i, x + j] = 1.0;
                                    }
                                }
                            }
                        }

                        //
                        // деформируем
                        //

                        int endOfNumberOfDeformation = random.Next(3, 8 + 1);
                        for (int numberOfDeformation = 1; numberOfDeformation < endOfNumberOfDeformation + 1; numberOfDeformation++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeForests.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeForests.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 1 || NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2 ||
                                        NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 3)
                                    {
                                        if (random.Next(1, 6 + 1) == 1)
                                        {
                                            matrixMapNumbers[y + i, x + j] = 1.0;
                                        }

                                    }
                                }
                            }
                        }

                        //
                        // ивенты
                        //

                        // ивент вертикальная дорога

                        if (random.Next(1, 4 + 1) == 1)
                        {
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                if (matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeForests.size)) / 2] == 3.0)
                                {
                                    matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeForests.size)) / 2] = 3.4;
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                            {
                                if (matrixMapNumbers[y + i - 1, x + Convert.ToInt32(Math.Sqrt(biomeForests.size)) / 2] == 3.0 &&
                                    matrixMapNumbers[y + i + 1, x + Convert.ToInt32(Math.Sqrt(biomeForests.size)) / 2] == 3.0)
                                {
                                    matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeForests.size)) / 2] = 3.4;
                                }
                            }
                        }

                        //
                        // расставляем индексы
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)) + 1; i++) // +1 так как внизу может заспавнится дерево, и мы не дотямся
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                            {
                                if (matrixMapNumbers[y + i - 1, x + j] == 3.2) { matrixMapNumbers[y + i, x + j] = 3.1; }
                                if (matrixMapNumbers[y + i, x + j] == 3.0 && matrixMapNumbers[y + i + 1, x + j] == 3.0 && random.Next(1, 6 + 1) == 1)
                                {
                                    matrixMapNumbers[y + i, x + j] = 3.2;
                                }
                                else if (matrixMapNumbers[y + i, x + j] == 3.0)
                                {
                                    matrixMapNumbers[y + i, x + j] = 3.3;
                                }
                            }
                        }

                        //
                        // подбираемые обьекты
                        //

                        // яблоко

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                            {
                                if (matrixMapNumbers[i + y, j + x] == 3.3 && random.Next(1, 100 + 1) == 1)
                                { matrixMapNumbers[i + y, j + x] = 10.011; }
                            }
                        }

                        //
                        // Враги
                        //

                        //Бандит

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                            {
                                if (matrixMapNumbers[i + y, j + x] == 3.3 && random.Next(1, 150 + 1) == 1)
                                { matrixMapNumbers[i + y, j + x] = 12.31; }
                            }
                        }

                        //Кролик

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeForests.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeForests.size)); j++)
                            {
                                if (matrixMapNumbers[i + y, j + x] == 3.3 && random.Next(1, 200 + 1) == 1)
                                { matrixMapNumbers[i + y, j + x] = 12.32; }
                            }
                        }

                        //
                        // добавляем сгенерированный биом в лист, и завершаем бесконечный цикл
                        //

                        listOfBiomes[1].Add(biomeForests);
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
        }
        public void GenerateDeserts()
        {
            Random random = new Random();
            int x;
            int y;
            int endOfNumberOfGenerations = random.Next(123, 125 + 1);
            //MessageBox.Show(Convert.ToString(endOfNumberOfGenerations));
            for (int numberOfGenerations = 1; numberOfGenerations < endOfNumberOfGenerations + 1; numberOfGenerations++)
            {
                BiomeDeserts biomeDeserts = new BiomeDeserts();
                while (true)
                {
                StartPosition:
                    y = random.Next(0, 1000 + 1); //выбираем индексы генерации
                    x = random.Next(0, 1000 + 1);
                    try
                    {
                        //
                        // проверяем на находящиеся рядом горы
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                        {
                            if (matrixMapNumbers[y - 1, x - 1] != 1.0 || matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeDeserts.size)), x - 1] != 1.0 ||
                                matrixMapNumbers[y - 1, x + Convert.ToInt32(Math.Sqrt(biomeDeserts.size))] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeDeserts.size)), x + Convert.ToInt32(Math.Sqrt(biomeDeserts.size))] != 1.0 ||
                                matrixMapNumbers[y + i, x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x - 1] != 1.0 || matrixMapNumbers[y - 1, x + i] != 1.0 ||
                                matrixMapNumbers[y + Convert.ToInt32(Math.Sqrt(biomeDeserts.size)), x + i] != 1.0 ||
                                matrixMapNumbers[y + i, x + Convert.ToInt32(Math.Sqrt(biomeDeserts.size))] != 1.0)
                            {
                                goto StartPosition;
                            }
                        }

                        //
                        // заполняем квадрат гор
                        //

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                            {
                                matrixMapNumbers[i + y, j + x] = 4.0;
                            }
                        }

                        //
                        //скругляем
                        //

                        int endOfNumberOfRounds = random.Next(2, 4 + 1);
                        for (int numberOfRounds = 1; numberOfRounds < endOfNumberOfRounds + 1; numberOfRounds++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2.0 && matrixMapNumbers[y + i, x + j] == 4.0)
                                    {
                                        matrixMapNumbers[y + i, x + j] = 1.0;
                                    }
                                }
                            }
                        }

                        //
                        // деформируем
                        //

                        int endOfNumberOfDeformation = random.Next(3, 8 + 1);
                        for (int numberOfDeformation = 1; numberOfDeformation < endOfNumberOfDeformation + 1; numberOfDeformation++)
                        {
                            double[,] matrixBiome = new double[Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 2, Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 2];
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                                {
                                    matrixBiome[i + 1, j + 1] = matrixMapNumbers[y + i, x + j];
                                }
                            }
                            for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                            {
                                for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                                {
                                    if (NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 1 || NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 2 ||
                                        NumberOfNeighbours(matrixBiome, i + 1, j + 1) == 3)
                                    {
                                        if (random.Next(1, 6 + 1) == 1)
                                        {
                                            matrixMapNumbers[y + i, x + j] = 1.0;
                                        }

                                    }
                                }
                            }
                        }

                        //
                        // расставляем индексы
                        // 

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 1; i++) // +1 так как внизу может заспавнится дерево, и мы не дотямся
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                            {
                                if (matrixMapNumbers[y + i, x + j] == 4.0)
                                {
                                    matrixMapNumbers[y + i, x + j] = 4.3;
                                }
                            }
                        }

                        //
                        // Враги
                        //

                        //Фенек

                        for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); i++)
                        {
                            for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)); j++)
                            {
                                if (matrixMapNumbers[i + y, j + x] == 4.3 && random.Next(1, 200 + 1) == 1)
                                { matrixMapNumbers[i + y, j + x] = 12.41; }
                            }
                        }

                        //
                        // добавляем сгенерированный биом в лист, и завершаем бесконечный цикл
                        //

                        listOfBiomes[2].Add(biomeDeserts);
                        break;
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
        }
        public void ExtraGenerateFieldsOfGrass()
        {

            //
            //Спавним лимонные деревья
            //

            for (int i = 1; i < matrixMapNumbers.GetLength(0)-1; i++)
            {
                for (int j = 1; j < matrixMapNumbers.GetLength(1)-1; j++)
                {
                    Random random = new Random();
                    if (matrixMapNumbers[i,j] == 1.0 && matrixMapNumbers[i-1, j] == 1.0 && random.Next(1, 100+1) == 1)
                    {
                        if (random.Next(1, 10) == 1)
                        {
                            matrixMapNumbers[i, j] = 1.11;
                            matrixMapNumbers[i - 1, j] = 1.21;
                        }
                        else
                        {
                            matrixMapNumbers[i, j] = 1.1;
                            matrixMapNumbers[i - 1, j] = 1.2;
                        }
                        for (int i2 = i-1; i2 < i+1+1; i2++)
                        { 
                            for (int j2 = j-1; j2 < j + 1 + 1; j2++)
                            {
                                if (random.Next(1,10+1) == 1 && matrixMapNumbers[i2,j2] == 1.0)
                                {
                                    matrixMapNumbers[i2, j2] = 10.012;
                                }
                            }
                        }
                    }
                }
            }
        }
        public int NumberOfNeighbours(double[,] matrixBiome, int i, int j) // for GenerateMountains
        {
            int resultNumberOfNeighbours = 0;
            if (matrixBiome[i - 1, j] == 1.0 || matrixBiome[i - 1, j] == 0.0) { resultNumberOfNeighbours += 1; }
            if (matrixBiome[i, j - 1] == 1.0 || matrixBiome[i, j - 1] == 0.0) { resultNumberOfNeighbours += 1; }
            if (matrixBiome[i + 1, j] == 1.0 || matrixBiome[i + 1, j] == 0.0) { resultNumberOfNeighbours += 1; }
            if (matrixBiome[i, j + 1] == 1.0 || matrixBiome[i, j + 1] == 0.0) { resultNumberOfNeighbours += 1; }
            return resultNumberOfNeighbours;
        }
        #endregion
        #region Создание обьектов и данные для MyPictureBox
        public void Features(double numberOfPicture, ref bool interactionable, ref bool penetratable, ref bool questSpawnable,
            ref bool heroHideable, ref bool damageable)
        {

            if (numberOfPicture == 2.0 || numberOfPicture == 2.0 || numberOfPicture == 3.0 || numberOfPicture == 4.0)
            {
                MessageBox.Show("Error 2.0");
                interactionable = false;
                penetratable = true;
                questSpawnable = true;
                heroHideable = true;
                damageable = false;
            }
            else if (numberOfPicture == 0.1)
            {
                interactionable = false;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 1.0)
            {
                interactionable = false;
                penetratable = true;
                questSpawnable = true;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 2.1 || numberOfPicture == 3.1 ||
                Math.Truncate(numberOfPicture * 10) / 10 == 5.4 || Math.Truncate(numberOfPicture * 10) / 10 == 5.5
                || Math.Truncate(numberOfPicture * 1000) / 1000 == 5.711 || numberOfPicture == 5.7109 || numberOfPicture == 5.7108
                || numberOfPicture == 5.7107 && numberOfPicture != 5.7114
                || numberOfPicture == 5.7201 || numberOfPicture == 5.7202 || numberOfPicture == 5.7203 || numberOfPicture == 5.7204
                || numberOfPicture == 5.7205 || numberOfPicture == 5.7206 || numberOfPicture == 5.7207 || numberOfPicture == 5.7208
                || numberOfPicture == 5.7209 || numberOfPicture == 5.7211 || numberOfPicture == 5.7212
                )
            {
                interactionable = false;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 2.2 || numberOfPicture == 3.2 || numberOfPicture == 5.7101 || numberOfPicture == 5.7102
                || numberOfPicture == 5.7103 || numberOfPicture == 5.7104 || numberOfPicture == 5.7105 || numberOfPicture == 5.7106
                || numberOfPicture == 1.2 || numberOfPicture == 1.21)
            {
                interactionable = false;
                penetratable = true;
                questSpawnable = false;
                heroHideable = true;
                damageable = false;
            }
            else if (numberOfPicture == 2.3 || numberOfPicture == 3.3 || numberOfPicture == 4.3)
            {
                interactionable = false;
                penetratable = true;
                questSpawnable = true;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 3.4 || numberOfPicture == 4.5
                || numberOfPicture == 2.5 || numberOfPicture == 5.3 || numberOfPicture == 5.31 || numberOfPicture == 5.32)
            {
                interactionable = false;
                penetratable = true;
                questSpawnable = false;
                heroHideable = false;
                damageable = false;
            }
            else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.6 || numberOfPicture == 5.7210 || numberOfPicture == 5.7114
                || numberOfPicture == 1.1 || numberOfPicture == 1.11)
            {
                interactionable = true;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 10.011 || numberOfPicture == 10.012 || numberOfPicture == 10.13 
                || numberOfPicture == 10.51)
            {
                interactionable = true;
                penetratable = true;
                questSpawnable = false;
                heroHideable = false;
                damageable = false;
            }
            else if (numberOfPicture == 3.51 || numberOfPicture == 3.52 )
            {
                interactionable = true;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
                damageable = true;
            }
            else if (numberOfPicture == 12.41 || numberOfPicture == 12.21 || numberOfPicture == 12.31 || numberOfPicture == 12.32)
            {
                interactionable = false;
                penetratable = false;
                questSpawnable = false;
                heroHideable = false;
                damageable = true;
            }
        }
        public object CreateObject(double numberOfPicture)
        {
            if (numberOfPicture == 0.1)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            } // временный обект, без разницы какой
            #region Поле
            else if (numberOfPicture == 1.0)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 1.1)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 1.11)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 1.2)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 1.21)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            #endregion
            #region Горы
            else if (numberOfPicture == 2.1)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 2.2)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 2.3)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 2.4)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            #endregion
            #region Лес
            else if (numberOfPicture == 3.1)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 3.2)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 3.3)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            else if (numberOfPicture == 3.4)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            #endregion
            #region Пустыня
            else if (numberOfPicture == 4.3)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                return classBiomeField;
            }
            #endregion
            #region Город
            else if (Math.Truncate(numberOfPicture) == 5)
            {
                if (numberOfPicture == 5.3)
                {
                    ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                    return classBiomeField;
                }
                else if (numberOfPicture == 5.31)
                {
                    ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                    return classBiomeField;
                }
                else if (numberOfPicture == 5.32)
                {
                    ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                    return classBiomeField;
                }
                #region Дом
                else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.4)
                {
                    if (numberOfPicture == 5.4101)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.41011)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.4102)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.41021)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.4103)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.4104)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.4105)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.41051)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.4106)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.41061)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                }
                #endregion
                #region Забор
                else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.5)
                {
                    if (numberOfPicture == 5.501)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.5011)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.502)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.5021)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.503)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.5031)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.5032)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.5033)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                }
                #endregion
                #region Житель
                else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.6)
                {
                    if (numberOfPicture == 5.6)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.601)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    #region Квест
                    else if (numberOfPicture == 5.61)
                    {
                        FormQuest formQuest = new FormQuest(numberOfPicture);
                        return formQuest;
                    }
                    //else if (numberOfPicture == 5.62)
                    //{
                    //    FormQuest formQuest = new FormQuest(numberOfPicture);
                    //    return formQuest;
                    //}
                    else if (numberOfPicture == 5.611)
                    {
                        FormQuest formQuest = new FormQuest(numberOfPicture);
                        return formQuest;
                    }
                    //else if (numberOfPicture == 5.612)
                    //{
                    //    FormQuest formQuest = new FormQuest(numberOfPicture);
                    //    return formQuest;
                    //}
                    #endregion
                    else if (numberOfPicture == 5.63)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                }
                #endregion
                //
                // таверна, кузница
                //
                #region Таверна
                else if (Math.Truncate(numberOfPicture * 100) / 100 == 5.71)
                {
                    if (numberOfPicture == 5.7101)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7102)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7103)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7104)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7105)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7106)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7107)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7108)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7109)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7110)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7111)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7112)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7113)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7114)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7115)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7116)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7117)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7118)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                }
                #endregion
                #region Кузница
                else if (Math.Truncate(numberOfPicture * 100) / 100 == 5.72)
                {
                    if (numberOfPicture == 5.7201)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7202)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7203)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7204)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7205)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7206)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7207)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7208)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7209)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7210)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7211)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                    else if (numberOfPicture == 5.7212)
                    {
                        ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture);
                        return classBiomeField;
                    }
                }
                #endregion
            }
            #endregion
            else if (numberOfPicture == 2.0 && numberOfPicture == 3.0 && numberOfPicture == 4.0)
            {
                MessageBox.Show("Error: class Biome; method GetRandomImage; else if (numberOfPicture == 2.0)");
                return Image.FromFile(@"ImageRecources\Error.png");
            }
            #region Предметы
            else if (numberOfPicture == 10.011)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture, "Яблоко. Сочное и спелое.", 5, 2, 5, true);
                return classBiomeField;
            }
            else if (numberOfPicture == 10.012)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture, "Лимон. Очень жёлтый и кислый", 3, 1, 4, true);
                return classBiomeField;
            }
            else if (numberOfPicture == 10.201)
            {
                ClassWeapon classWeapon = new ClassWeapon(numberOfPicture, 3, 1, 1, 3, "Стандартный меч", false);
                return classWeapon;
            }
            else if (numberOfPicture == 10.301)
            {
                ClassArmor classArmor = new ClassArmor(numberOfPicture, 3, 1, 1, 3, "Стандартная броня", false);
                return classArmor;
            }
            else if (numberOfPicture == 10.013)
            {
                ClassBiomeField classBiomeField = new ClassBiomeField(numberOfPicture, "Мясо кролика. Очень жоское.", 8, 5, 15, true);
                return classBiomeField;
            }
            else if (numberOfPicture == 10.051)
            {
                ClassOtherItem сlassOtherItem = new ClassOtherItem(numberOfPicture, 60, 20, "Шкура фенека. Ценный, а главное редкий материал", true);
                return сlassOtherItem;
            }
            #endregion
            #region Враги
            else if (numberOfPicture == 12.21)
            {
                ClassEnemy classEnemy = new ClassEnemy(numberOfPicture, "Тёмный рыцарь", "Злой", 5, 50, 50, 10, 10, 1000, 10, 1.5);
                return classEnemy;
            }
            else if (numberOfPicture == 12.31)
            {
                ClassEnemy classEnemy = new ClassEnemy(numberOfPicture, "Бандит", "Злой", 2, 50, 50, 2, 10, 100, 10, 1.5);
                return classEnemy;
            }
            else if (numberOfPicture == 12.32)
            {
                ClassEnemy classEnemy = new ClassEnemy(numberOfPicture, "Кролик", "Крольчатинаааа", 1, 1, 1, 0, 1, 0, 10, 1.5);
                return classEnemy;
            }
            else if (numberOfPicture == 12.41)
            {
                ClassEnemy classEnemy = new ClassEnemy(numberOfPicture, "Фенек", "Шкура", 1, 2, 2, 0, 1, 0, 10, 1.5);
                return classEnemy;
            }
            #endregion
            return null;
        }
        public Image GetImage(double numberOfPicture)
        {
            Random random = new Random();
            int probability = random.Next(1, 100 + 1);
            if (numberOfPicture == 1.0)
            {
                if (probability <= 50) { return landImages[0]; }
                else if (probability <= 53) { return landImages[1]; }
                else if (probability <= 58) { return landImages[2]; }
                else if (probability <= 61) { return landImages[3]; }
                else if (probability <= 90) { return landImages[4]; }
                else if (probability <= 100) { return landImages[5]; }
            }
            else if (numberOfPicture == 1.1)
            {
                return imageEmptyLimonTreeDown;
            }
            else if (numberOfPicture == 1.11)
            {
                return imageLemonTreeWithLemonsDown;
            }
            else if (numberOfPicture == 1.2)
            {
                return imageEmptyLimonTreeUp;
            }
            else if (numberOfPicture == 1.21)
            {
                return imageLemonTreeWithLemonsUp;
            }
            else if (numberOfPicture == 2.1)
            {
                return imageStoneMountainBelow;
            }
            else if (numberOfPicture == 2.2)
            {
                return imageStoneMountainAbove;
            }
            else if (numberOfPicture == 2.3)
            {
                if (probability <= 50) { return mountainImages[0]; }
                else if (probability <= 75) { return mountainImages[1]; }
                else if (probability <= 100) { return mountainImages[2]; }
            }
            else if (numberOfPicture == 2.4)
            {
                if (probability <= 33) { return mountainImages[3]; }
                else if (probability <= 66) { return mountainImages[4]; }
                else if (probability <= 100) { return mountainImages[5]; }
            }
            else if (numberOfPicture == 3.1)
            {
                return imageForestTreeBelow;
            }
            else if (numberOfPicture == 3.2)
            {
                return imageForestTreeAbove;
            }
            else if (numberOfPicture == 3.3)
            {
                if (probability <= 50) { return forestImages[0]; }
                else if (probability <= 53) { return forestImages[1]; }
                else if (probability <= 70) { return forestImages[2]; }
                else if (probability <= 94) { return forestImages[3]; }
                else if (probability <= 97) { return forestImages[4]; }
                else if (probability <= 100) { return forestImages[5]; }
            }
            else if (numberOfPicture == 3.4)
            {
                if (probability <= 50) { return listForestRoad[0]; }
                else if (probability <= 100) { return listForestRoad[1]; }
            }
            else if (numberOfPicture == 4.3)
            {
                if (probability <= 55) { return desertImages[0]; }
                else if (probability <= 60) { return desertImages[1]; }
                else if (probability <= 83) { return desertImages[2]; }
                else if (probability <= 88) { return desertImages[3]; }
                else if (probability <= 98) { return desertImages[4]; }
                else if (probability <= 100) { return desertImages[5]; }
            }
            else if (numberOfPicture == 4.5 || numberOfPicture == 3.5 || numberOfPicture == 2.5)
            {
                return landImages[0];
            }
            else if (Math.Truncate(numberOfPicture) == 5)
            {
                if (numberOfPicture == 5.3)
                {
                    if (probability <= 50) { return villageGrassImages[0]; }
                    else if (probability <= 53) { return villageGrassImages[1]; }
                    else if (probability <= 58) { return villageGrassImages[2]; }
                    else if (probability <= 61) { return villageGrassImages[3]; }
                    else if (probability <= 90) { return villageGrassImages[4]; }
                    else if (probability <= 100) { return villageGrassImages[5]; }
                }
                else if (numberOfPicture == 5.31)
                {
                    if (probability <= 50) { return villagePavementImages[0]; }
                    else if (probability <= 100) { return villagePavementImages[1]; }
                }
                else if (numberOfPicture == 5.32) //поменять когда луг будет готов
                {
                    if (probability <= 50) { return villageGrassImages[0]; }
                    else if (probability <= 53) { return villageGrassImages[1]; }
                    else if (probability <= 70) { return villageGrassImages[2]; }
                    else if (probability <= 94) { return villageGrassImages[3]; }
                    else if (probability <= 97) { return villageGrassImages[4]; }
                    else if (probability <= 100) { return villageGrassImages[5]; }
                }
                else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.4)
                {
                    if (numberOfPicture == 5.4101) { return villageHouseImages[0]; }
                    else if (numberOfPicture == 5.41011) { return villageHouseImages[6]; }
                    else if (numberOfPicture == 5.4102) { return villageHouseImages[1]; }
                    else if (numberOfPicture == 5.41021) { return villageHouseImages[7]; }
                    else if (numberOfPicture == 5.4103) { return villageHouseImages[2]; }
                    else if (numberOfPicture == 5.4104) { return villageHouseImages[3]; }
                    else if (numberOfPicture == 5.4105) { return villageHouseImages[4]; }
                    else if (numberOfPicture == 5.41051) { return villageHouseImages[8]; }
                    else if (numberOfPicture == 5.4106) { return villageHouseImages[5]; }
                    else if (numberOfPicture == 5.41061) { return villageHouseImages[9]; }

                }
                else if (Math.Truncate(numberOfPicture * 10) / 10 == 5.5)
                {
                    if (numberOfPicture == 5.501) { return villageFenceImages[7]; }
                    else if (numberOfPicture == 5.5011) { return villageFenceImages[3]; }
                    else if (numberOfPicture == 5.502) { return villageFenceImages[1]; }
                    else if (numberOfPicture == 5.5021) { return villageFenceImages[5]; }
                    else if (numberOfPicture == 5.503) { return villageFenceImages[0]; }
                    else if (numberOfPicture == 5.5031) { return villageFenceImages[2]; }
                    else if (numberOfPicture == 5.5032) { return villageFenceImages[4]; }
                    else if (numberOfPicture == 5.5033) { return villageFenceImages[6]; }
                }
                if (Math.Truncate(numberOfPicture * 10) / 10 == 5.6)
                {
                    if (numberOfPicture == 5.6) { return villageInhabitantImages[0]; }
                    else if (numberOfPicture == 5.601) { return villageInhabitantImages[2]; }
                    else if (numberOfPicture == 5.61) { return villageInhabitantImages[1]; }
                    else if (numberOfPicture == 5.62) { return villageInhabitantImages[4]; }
                    else if (numberOfPicture == 5.611) { return villageInhabitantImages[3]; }
                    else if (numberOfPicture == 5.612) { return villageInhabitantImages[5]; }
                    else if (numberOfPicture == 5.63) { return imageTrader; }
                }

                //
                // таверна, кузница
                //

                #region Таверна
                if (Math.Truncate(numberOfPicture * 100) / 100 == 5.71)
                {
                    if (numberOfPicture == 5.7101) { return listImagesOfTavern[0]; }
                    else if (numberOfPicture == 5.7102) { return listImagesOfTavern[1]; }
                    else if (numberOfPicture == 5.7103) { return listImagesOfTavern[2]; }
                    else if (numberOfPicture == 5.7104) { return listImagesOfTavern[3]; }
                    else if (numberOfPicture == 5.7105) { return listImagesOfTavern[4]; }
                    else if (numberOfPicture == 5.7106) { return listImagesOfTavern[5]; }
                    else if (numberOfPicture == 5.7107) { return listImagesOfTavern[6]; }
                    else if (numberOfPicture == 5.7108) { return listImagesOfTavern[7]; }
                    else if (numberOfPicture == 5.7109) { return listImagesOfTavern[8]; }
                    else if (numberOfPicture == 5.7110) { return listImagesOfTavern[9]; }
                    else if (numberOfPicture == 5.7111) { return listImagesOfTavern[10]; }
                    else if (numberOfPicture == 5.7112) { return listImagesOfTavern[11]; }
                    else if (numberOfPicture == 5.7113) { return listImagesOfTavern[12]; }
                    else if (numberOfPicture == 5.7114) { return listImagesOfTavern[13]; }
                    else if (numberOfPicture == 5.7115) { return listImagesOfTavern[14]; }
                    else if (numberOfPicture == 5.7116) { return listImagesOfTavern[15]; }
                    else if (numberOfPicture == 5.7117) { return listImagesOfTavern[16]; }
                    else if (numberOfPicture == 5.7118) { return listImagesOfTavern[17]; }
                }
                #endregion
                #region Кузница
                if (Math.Truncate(numberOfPicture * 100) / 100 == 5.72)
                {
                    if (numberOfPicture == 5.7201) { return listImagesOfForge[0]; }
                    else if (numberOfPicture == 5.7202) { return listImagesOfForge[1]; }
                    else if (numberOfPicture == 5.7203) { return listImagesOfForge[2]; }
                    else if (numberOfPicture == 5.7204) { return listImagesOfForge[3]; }
                    else if (numberOfPicture == 5.7205) { return listImagesOfForge[4]; }
                    else if (numberOfPicture == 5.7206) { return listImagesOfForge[5]; }
                    else if (numberOfPicture == 5.7207) { return listImagesOfForge[6]; }
                    else if (numberOfPicture == 5.7208) { return listImagesOfForge[7]; }
                    else if (numberOfPicture == 5.7209) { return listImagesOfForge[8]; }
                    else if (numberOfPicture == 5.7210) { return listImagesOfForge[9]; }
                    else if (numberOfPicture == 5.7211) { return listImagesOfForge[10]; }
                    else if (numberOfPicture == 5.7212) { return listImagesOfForge[11]; }
                }
                #endregion
            }
            else if (Math.Truncate(numberOfPicture) == 10)
            {
                if (numberOfPicture == 10.011) { return imageAppleOnTheForestGrass; }
                if (numberOfPicture == 10.012) { return imageLemonOnTheGrass; }
            }
            else if (Math.Truncate(numberOfPicture) == 12)
            {
                if (numberOfPicture == 12.21) { return imageDarkKnightOnTheStone; }
                if (numberOfPicture == 12.31) { return imageBrigandOnTheForestGrass; }
                else if (numberOfPicture == 12.32)
                {
                    if (probability <= 50) { return listRabbitOnTheForestGrass[0]; }
                    else if (probability <= 100) { return listRabbitOnTheForestGrass[1]; }
                }
                if (numberOfPicture == 12.41) { return imageFennecOnTheSand; }
            }
            else if (numberOfPicture == 2.0 && numberOfPicture == 3.0 && numberOfPicture == 4.0)
            {
                MessageBox.Show("Error: class Biome; method GetRandomImage; else if (numberOfPicture == 2.0)");
                return Image.FromFile(@"ImageRecources\Error.png");
            }


            return Image.FromFile(@"ImageRecources\Error.png");
        }
        public MyPictureBox CreateMyPictureBox(double id, int y, int x, int X, int Y)
        {
            bool interactionable = false;
            bool penetratable = false;
            bool questSpawnable = false;
            bool heroHideable = false;
            bool damageable = false;
            Features(id, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
            MyPictureBox myPictureBox = new MyPictureBox(X, Y, interactionable, penetratable,
                questSpawnable, heroHideable, damageable, CreateObject(id), GetImage(id), id);

            return myPictureBox;
        }
        public MyPictureBox CreateMyPictureBox(double id, int y, int x, int X, int Y, Image imageOfObject)
        {
            bool interactionable = false;
            bool penetratable = false;
            bool questSpawnable = false;
            bool heroHideable = false;
            bool damageable = false;
            Features(id, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
            MyPictureBox myPictureBox = new MyPictureBox(X, Y, interactionable, penetratable,
                questSpawnable, heroHideable, damageable, CreateObject(id), imageOfObject, id);

            return myPictureBox;
        }
        #endregion
        #region Главный герой
        public Image GetImageMainCharacter(string derection)
        {
            if (derection == "W") { return listImagesOfMainCharacter[2]; }
            else if (derection == "S") { return listImagesOfMainCharacter[0]; }
            else if (derection == "A") { return listImagesOfMainCharacter[3]; }
            else if (derection == "D") { return listImagesOfMainCharacter[1]; }

            return Image.FromFile(@"ImageRecources\Error.png");
        }
        #endregion
        #region Нажатие на кнопки
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (ProcessInWork) { return; }
            if (stopwatch.ElapsedMilliseconds >= IntervalBetweenSteps) { }
            else
            {
                stopwatch.Start();
                return;
            }

            #region Движение
            try
            {
                if (e.KeyCode == Keys.W)
                {
                    ((dynamic)ClassMainCharacterPictureBox.myObject).Derection = "W";
                    ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                    if (DoINeedToPass(location[0] - 1, location[1]))
                    {
                        this.WGenerate();

                        matrixMap[location[0], location[1]].Controls.Remove(ClassMainCharacterPictureBox);
                        if (!matrixMap[location[0] - 1, location[1]].heroHideable)
                        {
                            matrixMap[location[0] - 1, location[1]].Controls.Add(ClassMainCharacterPictureBox);
                        }

                        for (int i = location[0] - 5; i < location[0] + 4 + 1; i++)
                        {
                            for (int j = location[1] - 4; j < location[1] + 4 + 1; j++)
                            {
                                matrixMap[i, j].Location = new Point(matrixMap[i, j].Location.X, matrixMap[i, j].Location.Y + 100);
                            }
                        }
                        location[0] -= 1;
                    }
                    else
                    {

                    }

                }
                if (e.KeyCode == Keys.S)
                {
                    ((dynamic)ClassMainCharacterPictureBox.myObject).Derection = "S";
                    ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                    if (DoINeedToPass(location[0] + 1, location[1]))
                    {

                        this.SGenerate();

                        matrixMap[location[0], location[1]].Controls.Remove(ClassMainCharacterPictureBox);
                        if (!matrixMap[location[0] + 1, location[1]].heroHideable)
                        {
                            matrixMap[location[0] + 1, location[1]].Controls.Add(ClassMainCharacterPictureBox);
                        }

                        for (int i = location[0] - 4; i < location[0] + 5 + 1; i++)
                        {
                            for (int j = location[1] - 4; j < location[1] + 4 + 1; j++)
                            {
                                matrixMap[i, j].Location = new Point(matrixMap[i, j].Location.X, matrixMap[i, j].Location.Y - 100);
                            }
                        }

                        location[0] += 1;
                    }
                    else
                    {

                    }
                }
                if (e.KeyCode == Keys.A)
                {
                    ((dynamic)ClassMainCharacterPictureBox.myObject).Derection = "A";
                    ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                    if (DoINeedToPass(location[0], location[1]-1))
                    {

                        this.AGenerate();

                        matrixMap[location[0], location[1]].Controls.Remove(ClassMainCharacterPictureBox);
                        if (!matrixMap[location[0], location[1] - 1].heroHideable)
                        {
                            matrixMap[location[0], location[1] - 1].Controls.Add(ClassMainCharacterPictureBox);
                        }

                        for (int i = location[0] - 4; i < location[0] + 4 + 1; i++)
                        {
                            for (int j = location[1] - 5; j < location[1] + 4 + 1; j++)
                            {
                                matrixMap[i, j].Location = new Point(matrixMap[i, j].Location.X + 100, matrixMap[i, j].Location.Y);
                            }
                        }
                        location[1] -= 1;
                    }
                    else
                    {

                    }
                }
                if (e.KeyCode == Keys.D)
                {
                    ((dynamic)ClassMainCharacterPictureBox.myObject).Derection = "D";
                    ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                    if (DoINeedToPass(location[0], location[1] + 1))
                    {

                        this.DGenerate();

                        matrixMap[location[0], location[1]].Controls.Remove(ClassMainCharacterPictureBox);
                        if (!matrixMap[location[0], location[1] + 1].heroHideable)
                        {
                            matrixMap[location[0], location[1] + 1].Controls.Add(ClassMainCharacterPictureBox);
                        }

                        for (int i = location[0] - 4; i < location[0] + 4 + 1; i++)
                        {
                            for (int j = location[1] - 4; j < location[1] + 5 + 1; j++)
                            {
                                matrixMap[i, j].Location = new Point(matrixMap[i, j].Location.X - 100, matrixMap[i, j].Location.Y);
                            }
                        }
                        location[1] += 1;
                    }
                    else
                    {

                    }
                }
            }
            catch { }
            #endregion

            //
            // прочее
            //

            if (e.KeyCode == Keys.E) // инвентарь
            {
                this.Location = new Point(510 - 450, 66);
                formInventory.ShowDialog();
            } // инвентарь
            if (e.KeyCode == Keys.Space)
            {
                Interaction();
            } // взаимодействие
            if (e.KeyCode == Keys.Tab)
            {
                if (formQuestsList.QuestsText.Count > 0)
                {
                    formQuestsList.ShowDialog();
                }
            }
            if (e.KeyCode == Keys.C)
            {
                formCompass.ShowDialog();
            }
            if (e.KeyCode == Keys.Q)
            {
                this.Hide();
                formInventory.Show();
                formInventory.Location = new Point(640 + 450, 324);
                formEquipment.Show();
                formEquipment.Location = new Point(640 - 450, 324);
            }

            this.Focus();
            this.Activate();
            stopwatch.Restart();



            uint handlesBefore = GetCurrentUserHandleCount();
            uint handlesAfter = GetCurrentUserHandleCount();
            Debug.WriteLine($"После DGenerate - USER дескрипторов: {handlesAfter}"); // Вывод в окно Output Visual Studio

            // Если разница большая и постоянно растет - это подтверждает утечку
            if (handlesAfter > handlesBefore)
            {
                Debug.WriteLine($"---> УТЕЧКА? Добавлено {handlesAfter - handlesBefore} дескрипторов!");
            }
            if (handlesAfter > 9_000 /*2000*/)
            {
                GlobalRebuild();
            }
        }
        public bool DoINeedToPass(int y, int x)
        {
            if (PenetrableOn) { return true; }
            return matrixMap[y, x].penetratable;
        }
        #endregion
        #region Клик
        private void FormMap_Click(object sender, EventArgs e)
        {
            if (ProcessInWork) { return; }
            if (stopwatch.ElapsedMilliseconds >= 10) { }
            else
            {
                stopwatch.Start();
                return;
            }

            if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "W") // Вверх
            {
                AttackOnMainMap(location[0] - 1, location[1], imageAttackKnightUp, imageAttackSwordUp);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "S") // Вниз
            {
                AttackOnMainMap(location[0] + 1, location[1], imageAttackKnightDown, imageAttackSwordDown);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "A") // Влево
            {
                AttackOnMainMap(location[0], location[1] - 1, imageAttackKnightLeft, imageAttackSwordLeft);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "D") // Вправо
            {
                AttackOnMainMap(location[0], location[1] + 1, imageAttackKnightRight, imageAttackSwordRight);
            }

            this.Focus();
            this.Activate();
        }
        public async void AttackOnMainMap(int y, int x, Image imageForKnight, Image imageForSword)
        {
            if (!matrixMap[location[0], location[1]].heroHideable)
            {
                ClassMainCharacterPictureBox.Image = imageForKnight;

                bool interactionable = false;
                bool penetratable = false;
                bool questSpawnable = false;
                bool heroHideable = false;
                bool damageable = false;
                Features(0.1, ref interactionable, ref penetratable, ref questSpawnable, ref heroHideable, ref damageable);
                MyPictureBox myPictureBox = new MyPictureBox(0, 0,
                    interactionable, penetratable,
                    questSpawnable, heroHideable, damageable, CreateObject(0.1), imageForSword, 0.1);

                matrixMap[y, x].Controls.Add(myPictureBox);

                myPictureBox.BringToFront();

                ProcessInWork = true;

                await Task.Delay(200);

                ProcessInWork = false;

                ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                matrixMap[y, x].Controls.Remove(myPictureBox);

                try
                {
                    ClassEnemy classEnemy = matrixMap[y, x].myObject as ClassEnemy;
                    if (classEnemy != null)
                    {
                        ClassMainCharacter classMainCharacter = ClassMainCharacterPictureBox.myObject as ClassMainCharacter;
                        classEnemy.TakeDamage(classMainCharacter.CalculateTheDamage("Лёгкий удар", 1));
                        if (classEnemy.Health == 0)
                        {
                            FormBattle.Drop(classEnemy.Id);
                            classMainCharacter.AddMoney(classEnemy.Money);
                            double newId = ConvertEnemyIdToNewBiomeId(classEnemy.Id);
                            matrixMap[y, x].Dispose();
                            matrixMap[y, x] = CreateMyPictureBox(newId, y, x, matrixMap[y, x].Location.X, matrixMap[y, x].Location.Y);
                            this.Controls.Add(matrixMap[y, x]);
                            matrixMap[y, x].Click += FormMap_Click;
                            matrixMapNumbers[y, x] = newId;
                        }
                        else if (classEnemy.Id == 12.21 || classEnemy.Id == 12.31)
                        {
                            FormBattle formBattle = new FormBattle(matrixMap[y, x], y, x);
                            formBattle.Show();
                            formBattle.Location = new Point(510, 66);
                            this.Hide();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
        public double ConvertEnemyIdToNewBiomeId(double id)
        {
            #region Лес
            if (id == 12.21) { return 2.3; }
            else if(id == 12.31) { return 3.3; }
            else if (id == 12.32) { return 3.3; }
            else if (id == 12.41) { return 4.3; }
            #endregion

            return 0.0;
        }
        #endregion
        #region Взаимодействие
        public void Interaction()
        {
            // Проверяем клетку под рыцарем
            CheckInteraction(location[0], location[1]);

            // В зависимости от направления рыцаря проверяем другие клетки:
            if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "W") // Вверх
            {
                CheckInteraction(location[0] - 1, location[1]);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "S") // Вниз
            {
                CheckInteraction(location[0] + 1, location[1]);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "A") // Влево
            {
                CheckInteraction(location[0], location[1] - 1);
            }
            else if (((dynamic)ClassMainCharacterPictureBox.myObject).Derection == "D") // Вправо
            {
                CheckInteraction(location[0], location[1] + 1);
            }
        }
        private void CheckInteraction(int y, int x)
        {
            if (matrixMap[y, x].interactionable)
            {
                dynamic myObject = matrixMap[y, x].myObject;
                if (matrixMap[y, x].idOfPictureBox == 10.011)
                {
                    if (formInventory.AddItemToList(matrixMap[y, x]))
                    {
                        matrixMap[y, x].Image = forestImages[3];
                        matrixMap[y, x].interactionable = false;
                        matrixMapNumbers[y, x] = 3.3;
                        matrixMap[y, x].idOfPictureBox = 3.3;
                    }
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 1.11)
                {
                    MyPictureBox limon = CreateMyPictureBox(10.012, y, x, matrixMap[y, x].Location.X,
    matrixMap[y, x].Location.Y);

                    if (formInventory.AddItemToList(limon))
                    {
                        formInventory.AddItemToList(CreateMyPictureBox(10.012, y, x, matrixMap[y, x].Location.X,
    matrixMap[y, x].Location.Y));
                        formInventory.AddItemToList(CreateMyPictureBox(10.012, y, x, matrixMap[y, x].Location.X,
    matrixMap[y, x].Location.Y));
                        MyPictureBox myPictureBoxDownEmpty = CreateMyPictureBox(1.1, y, x, matrixMap[y, x].Location.X,
    matrixMap[y, x].Location.Y);
                        MyPictureBox myPictureBoxUpEmpty = CreateMyPictureBox(1.2, y - 1, x, matrixMap[y - 1, x].Location.X,
                            matrixMap[y - 1, x].Location.Y);
                        this.Controls.Remove(matrixMap[y, x]);
                        this.Controls.Remove(matrixMap[y - 1, x]);
                        this.Controls.Add(myPictureBoxDownEmpty);
                        this.Controls.Add(myPictureBoxUpEmpty);
                        matrixMap[y, x] = myPictureBoxDownEmpty;
                        matrixMap[y - 1, x] = myPictureBoxUpEmpty;
                        matrixMapNumbers[y, x] = 1.1;
                        matrixMapNumbers[y - 1, x] = 1.2;
                    }
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 10.012)
                {
                    if (formInventory.AddItemToList(matrixMap[y, x]))
                    {
                        matrixMapNumbers[y, x] = 1.0;
                        this.Controls.Remove(matrixMap[y, x]);
                        matrixMap[y, x] = CreateMyPictureBox(1.0, y,x, matrixMap[y, x].Location.X, matrixMap[y, x].Location.Y, landImages[4]);
                        this.Controls.Add(matrixMap[y, x]);

                        if (!matrixMap[location[0], location[1]].heroHideable)
                        {
                            ClassMainCharacterPictureBox.Image = GetImageMainCharacter(((dynamic)ClassMainCharacterPictureBox.myObject).Derection);
                            matrixMap[location[0], location[1]].Controls.Add(ClassMainCharacterPictureBox);
                        }
                    }
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.7210) //условный вход в кузницу
                {
                    this.Hide();
                    formForge.ShowDialog();
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.611) //квест на дороге
                {
                    FormQuest.y = y; FormQuest.x = x;
                    this.Hide();
                    ((dynamic)myObject).QuestFormShow();
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.612) //условный квест на дороге
                {
                    FormQuest.y = y; FormQuest.x = x;
                    this.Hide();
                    ((dynamic)myObject).QuestFormShow();
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.61) //квест
                {
                    FormQuest.y = y; FormQuest.x = x;
                    this.Hide();
                    ((dynamic)myObject).QuestFormShow();
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.62) //условный квест
                {
                    FormQuest.y = y; FormQuest.x = x;
                    this.Hide();
                    ((dynamic)myObject).QuestFormShow();
                    return;
                }
                if (matrixMap[y, x].idOfPictureBox == 5.63) //Торговец
                {
                    this.Hide();
                    formTrader.Show();
                    formTrader.Location = new Point(640 - 450, 324);
                    formInventory.ShowForm(formTrader);
                    formInventory.Location = new Point(640 + 450, 324);
                    return;
                }
            }
        }
        #endregion
        #region Квест
        public void FormQuest_VisibleChanged(object sender, EventArgs e)
        {
            FormQuest formQuest = (FormQuest)sender;
            if (!formQuest.realVisible)
            {
                if (formQuest.progressOfCompliting == 1)
                {
                    formQuest.BackgroundImage = Image.FromFile(@"ImageRecources\Quest\BackgroundWithInhabitant.png");
                }
                if (formQuest.progressOfCompliting == 2)
                {
                    formQuest.BackgroundImage = Image.FromFile(@"ImageRecources\Quest\BackgroundProcess.png");
                }
                if (formQuest.progressOfCompliting == 3)
                {
                    formQuest.BackgroundImage = Image.FromFile(@"ImageRecources\Quest\BackgroundProcess.png");
                }
                if (FormQuest.acceptOrCancel)
                {
                    if (matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox == 5.61)
                    {
                        matrixMap[FormQuest.y, FormQuest.x].Image = GetImage(5.62);
                        matrixMapNumbers[FormQuest.y, FormQuest.x] = 5.62;
                        matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox = 5.62;
                        ((dynamic)matrixMap[FormQuest.y, FormQuest.x].myObject).Id = 5.612;
                    }
                    else if (matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox == 5.611)
                    {
                        matrixMap[FormQuest.y, FormQuest.x].Image = GetImage(5.612);
                        matrixMapNumbers[FormQuest.y, FormQuest.x] = 5.612;
                        matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox = 5.612;
                        ((dynamic)matrixMap[FormQuest.y, FormQuest.x].myObject).Id = 5.612;
                    }
                    else if (matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox == 5.62)
                    {
                        matrixMap[FormQuest.y, FormQuest.x].Image = GetImage(5.6);
                        matrixMapNumbers[FormQuest.y, FormQuest.x] = 5.6;
                        matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox = 5.6;
                        ((dynamic)matrixMap[FormQuest.y, FormQuest.x].myObject).Id = 5.6;
                        matrixMap[FormQuest.y, FormQuest.x].interactionable = false;
                        GenerateNewQuestsInhabitanse(FormQuest.y, FormQuest.x);
                    }
                    else if (matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox == 5.612)
                    {
                        matrixMap[FormQuest.y, FormQuest.x].Image = GetImage(5.601);
                        matrixMapNumbers[FormQuest.y, FormQuest.x] = 5.601;
                        matrixMap[FormQuest.y, FormQuest.x].idOfPictureBox = 5.601;
                        ((dynamic)matrixMap[FormQuest.y, FormQuest.x].myObject).Id = 5.601;
                        matrixMap[FormQuest.y, FormQuest.x].interactionable = false;
                        GenerateNewQuestsInhabitanse(FormQuest.y, FormQuest.x);
                    }
                    formQuest.realVisible = !formQuest.realVisible;
                }
            }
        }
        public void GenerateNewQuestsInhabitanse(int y, int x) // огромная проблема, значение матрикс мап не сходятся с координатами в май пикчер боксе
        {
            Random random = new Random();
            int generate = random.Next(0, 6 + 1);
            if (listOfVillagers[generate].idOfPictureBox == 5.6)
            {
                listOfVillagers[generate].interactionable = true;
                listOfVillagers[generate].myObject = CreateObject(5.61);
                listOfVillagers[generate].Image = GetImage(5.61);
                listOfVillagers[generate].idOfPictureBox = 5.61;
                ((FormQuest)listOfVillagers[generate].myObject).VisibleChanged += FormQuest_VisibleChanged;
            }
            if (listOfVillagers[generate].idOfPictureBox == 5.601)
            {
                listOfVillagers[generate].interactionable = true;
                listOfVillagers[generate].myObject = CreateObject(5.611);
                listOfVillagers[generate].Image = GetImage(5.611);
                listOfVillagers[generate].idOfPictureBox = 5.611;
                ((FormQuest)listOfVillagers[generate].myObject).VisibleChanged += FormQuest_VisibleChanged;
            }

            for (int i = 0; i < listOfVillagers.Count(); i++)
            {
                dynamic myObject = (dynamic)listOfVillagers[i].myObject;
                if (myObject.Id == 5.6 && random.Next(1, i + 1 + 1) == 1)
                {
                    listOfVillagers[i].interactionable = true;
                    listOfVillagers[i].myObject = CreateObject(5.61);
                    listOfVillagers[i].Image = GetImage(5.61);
                    listOfVillagers[i].idOfPictureBox = 5.61;
                    ((FormQuest)listOfVillagers[i].myObject).VisibleChanged += FormQuest_VisibleChanged;
                }
                if (myObject.Id == 5.601 && random.Next(1, i + 1 + 1) == 1)
                {
                    listOfVillagers[i].interactionable = true;
                    listOfVillagers[i].myObject = CreateObject(5.611);
                    listOfVillagers[i].Image = GetImage(5.611);
                    listOfVillagers[i].idOfPictureBox = 5.611;
                    ((FormQuest)listOfVillagers[i].myObject).VisibleChanged += FormQuest_VisibleChanged;
                }
            }
        }
        #endregion
        private void Form1_Load(object sender, EventArgs e)
        {
            formInventory.GeneratePrivateFields();

            playerMainTheme.PlayLoop();

            //playerMainTheme.Stop();

            this.Focus();
            this.Activate();

            //
            // ЧИТЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫЫ
            //

            //((ClassMainCharacter)ClassMainCharacterPictureBox.myObject).Health = 4;
            //((dynamic)ClassMainCharacterPictureBox.myObject).Money = 9999;
            //IntervalBetweenSteps = 1;
            //PenetrableOn = true;
            //((ClassMainCharacter)ClassMainCharacterPictureBox.myObject).Attack = 0;
            //((ClassMainCharacter)ClassMainCharacterPictureBox.myObject).Defense = 1000;
        }






        [DllImport("user32.dll", SetLastError = true)]
        static extern uint GetGuiResources(IntPtr hProcess, uint uiFlags);

        // Определяем константы для флагов uiFlags
        const uint GR_GDIOBJECTS = 0; // Дескрипторы GDI
        const uint GR_USEROBJECTS = 1; // Дескрипторы USER (окна, меню и т.д. - то, что нам нужно)

        /// <summary>
        /// Получает количество USER дескрипторов для текущего процесса.
        /// </summary>
        /// <returns>Количество USER дескрипторов.</returns>
        public static uint GetCurrentUserHandleCount()
        {
            // Получаем "псевдо-дескриптор" текущего процесса.
            // GetGuiResources корректно работает с ним.
            IntPtr hProcess = Process.GetCurrentProcess().Handle;
            return GetGuiResources(hProcess, GR_USEROBJECTS);
        }

        /// <summary>
        /// Получает количество GDI дескрипторов для текущего процесса.
        /// </summary>
        /// <returns>Количество GDI дескрипторов.</returns>
        public static uint GetCurrentGdiHandleCount()
        {
            IntPtr hProcess = Process.GetCurrentProcess().Handle;
            return GetGuiResources(hProcess, GR_GDIOBJECTS);
        }
    }
}

//public static Image image = Image.FromFile(@"ImageRecources\Items\Food\Limon.png");



//
// делаем чтобы было место для генерации 2*1
//

//for (int i = 0; i < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); i++)
//{
//    for (int j = 0; j < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); j++)
//    {
//        if (matrixMapNumbers[y + i, x + j] == 2.0 && matrixMapNumbers[y + i - 1, x + j] != 2.0)
//        {
//            int k;
//            int del2 = 1;//чётность
//            for (k = 1; k < Convert.ToInt32(Math.Sqrt(biomeMountains.size)); k++) // вниз для проверки
//            {
//                if (matrixMapNumbers[y + i + k, x + j] == 2.0)
//                {
//                    del2 += 1;
//                }
//                else
//                {
//                    break;
//                }
//            }
//            if (del2 % 2 != 0)
//            {
//                matrixMapNumbers[y + i + k, x + j] = 2.0;
//            }
//        }
//    }
//}

//MessageBox.Show("ага");
//for (int i = 0; i < MatrixMapNumbers.GetLength(0); i++)
//{
//    for (int j = 0; j < MatrixMapNumbers.GetLength(1); j++)
//    {
//        if (MatrixMapNumbers[i, j] == 0)
//        {
//            MessageBox.Show("Completed");
//        }
//    }
//}


//for (int i = 0; i < MatrixMap.GetLength(0)/2; i++)
//{
//    for (int j = 0; j < MatrixMap.GetLength(1); j++)
//    {
//        PictureBox pictureBox = new PictureBox();
//        pictureBox.Name = "PictureBox";
//        pictureBox.Size = new Size(100, 100);
//        pictureBox.Location = new Point(0, 0);
//        pictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
//        pictureBox.Image = Image.FromFile(@"ImageRecources\Limon.png");
//        pictureBox.BringToFront();
//        pictureBox.BackColor = Color.Transparent;
//        MatrixMap[i, j] = pictureBox;
//    }
//}

//for (int i = 0; i < masss.GetLength(0); i++)
//{
//    for (int j = 0; j < masss.GetLength(1); j++)
//    {
//        Random R = new Random();
//        int random = R.Next(100);
//        if (random <= 40)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"ImageRecources\Grass\Grass1.png");
//        }
//        else if (random > 80 && random <= 85)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"ImageRecources\Grass\Grass2.png");
//        }
//        else if (random > 85 && random <= 90)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"ImageRecources\Grass\Grass3.png");
//        }
//        else if (random > 90 && random <= 95)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"ImageRecources\Grass\Grass4.png");
//        }
//        else if (random > 95 && random <= 100)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"ImageRecources\Grass\Grass5.png");
//        }
//        else if (random > 40 && random <= 80)
//        {
//            MatrixMap[i + 496, j + 496].Image = Image.FromFile(@"C:ImageRecources\Grass\Grass6.png");
//        }
//    }
//}

////MatrixMap[500, 500].Image = Image.FromFile(@"ImageRecources\Error.png");
////this.Controls.Add(PictureBox);
//PictureBox PictureBox = new PictureBox();
//PictureBox.Name = "PictureBox";
//PictureBox.Size = new Size(100, 100);
//PictureBox.Location = new Point(0, 0);
//PictureBox.SizeMode = PictureBoxSizeMode.StretchImage;
//PictureBox.Image = Image.FromFile(@"ImageRecources\Limon.png");
//PictureBox.BringToFront();
//MatrixMap[496, 496].Controls.Add(PictureBox);
//PictureBox.BackColor = Color.Transparent;

//PictureBox pictureBoxTest2 = new PictureBox();

////MatrixMap[496, 496].Controls.Remove(PictureBox);
//pictureBoxTest2.Size = new Size(100, 100);
//pictureBoxTest2.Location = new Point(0, 0);
//pictureBoxTest2.SizeMode = PictureBoxSizeMode.StretchImage;
//pictureBoxTest2.Image = Image.FromFile(@"ImageRecources\Knight\KnightFront.png");
//pictureBoxTest2.SendToBack();
//MatrixMap[496, 496].Controls.Add(pictureBoxTest2);
//pictureBoxTest2.BackColor = Color.Transparent;

//pictureBoxTest2.Controls.Add(PictureBox);

//public static PictureBox MergeBiomes(PictureBox pictureBox1, PictureBox pictureBox2)
//{
//    pictureBox1.Controls.Add(pictureBox2);
//    return pictureBox2;
//}

//public void SetLocationAllPictureBoxes(PictureBox pictureBox, string Key, int x, int y)
//{
//    if (Key == "W")
//    {

//    }
//    if (Key == "D")
//    {
//        if (matrixMapNumbers[x, y] == 4.5)
//        {
//            PictureBox child = pictureBox.Controls[0] as PictureBox;
//            try
//            {
//                while (true)
//                {
//                    child.Location = new Point(pictureBox.Location.X - 100, pictureBox.Location.Y);
//                    child = child.Controls[0] as PictureBox;
//                }
//            }
//            catch
//            {

//            }
//        }

//    }
//}

//public static void ShowAllPictureBox(PictureBox pictureBox)
//{
//    PictureBox child = pictureBox.Controls[0] as PictureBox;
//    int sch = 1;
//    try
//    {
//        while (true)
//        {

//            MessageBox.Show($"{sch}");
//            child = child.Controls[0] as PictureBox;
//            sch++;
//        }
//    }
//    catch
//    {

//    }
//}

////
//// границы
////

//for (int i = -1; i < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 1; i++) // +1 так как внизу может заспавнится дерево, и мы не дотямся
//{
//    for (int j = -1; j < Convert.ToInt32(Math.Sqrt(biomeDeserts.size)) + 1; j++)
//    {
//        if (matrixMapNumbers[y + i, x + j] == 1.0)
//        {
//            if (matrixMapNumbers[y + i - 1, x + j - 1] == 4.3 || matrixMapNumbers[y + i - 1, x + j] == 4.3 ||
//                matrixMapNumbers[y + i - 1, x + j + 1] == 4.3 || matrixMapNumbers[y + i, x + j + 1] == 4.3 ||
//                matrixMapNumbers[y + i + 1, x + j + 1] == 4.3 || matrixMapNumbers[y + i + 1, x + j] == 4.3 ||
//                matrixMapNumbers[y + i + 1, x + j - 1] == 4.3 || matrixMapNumbers[y + i, x + j - 1] == 4.3)
//            {
//                matrixMapNumbers[y + i, x + j] = 4.5;
//            }
//        }
//    }
//}