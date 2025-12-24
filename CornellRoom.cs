using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Color = System.Drawing.Color;

namespace CompGraphicsInd02
{
    public partial class CornellRoom : Form
    {
        private SceneProperties sceneProperties = new SceneProperties();
        private List<SceneElement> allElements;
        private List<LightSource> allLightSources;
        private Button btnProperties;

        public CornellRoom()
        {
            InitializeComponent();

            // Настраиваем размер формы
            this.Size = new Size(1000, 700);
            room.Size = new Size(800, 600);

            // Добавляем кнопки управления
            AddControlButtons();

            // Инициализируем сцену
            InitializeScene();

            // Первоначальная отрисовка
            RedrawScene();
        }

        private void AddControlButtons()
        {
            // Кнопка управления свойствами
            btnProperties = new Button
            {
                Text = "Управление сценой",
                Location = new System.Drawing.Point(825, 20),
                Size = new System.Drawing.Size(140, 40),
                Font = new Font("Arial", 10)
            };
            btnProperties.Click += (s, e) => ShowPropertiesForm();
            this.Controls.Add(btnProperties);
        }

        private void InitializeScene()
        {
            Color cube1Col = Color.Khaki;
            MaterialType cube1Material = MaterialType.Matte;
            CompPoint cube1Center = new CompPoint(5, -15, 35);
            double cube1Radius = 5;

            Color cube2Col = Color.MistyRose;
            MaterialType cube2Material = MaterialType.Matte;
            CompPoint cube2Center = new CompPoint(-10, 0, 50);
            double cube2Radius = 5;

            // Создаём все элементы сцены
            allElements = new List<SceneElement>
            {
                // Шарики
                new SceneElement("Sphere1", ElemType.Circle,
                    new Sphere(new CompPoint(-18, -10, 42), 5),
                    Color.Aquamarine, MaterialType.Matte, true, true, true),

                new SceneElement("Sphere2", ElemType.Circle,
                    new Sphere(new CompPoint(-15, 15, 48), 6),
                    Color.Green, MaterialType.Matte, true, false, false),

                new SceneElement("Sphere3", ElemType.Circle,
                    new Sphere(new CompPoint(-18, -20, 55), 6),
                    Color.Red, MaterialType.Matte, true, false, false),
                
                // Комната (все 6 граней куба)
                new SceneElement("Room_Front", ElemType.Plain,
                    new Plain(new CompPoint(-25, -25,  70), new CompPoint( 25,  25, 70), new CompPoint(0, 0, -1)),
                    Color.AliceBlue, MaterialType.Mirror, true, false, false),

                new SceneElement("Room_Bottom", ElemType.Plain,
                    new Plain(new CompPoint(-25, -25, -70), new CompPoint( 25, -25, 70), new CompPoint(0, 1, 0)),
                    Color.Green, MaterialType.Matte, true, false, false),

                new SceneElement("Room_Top", ElemType.Plain,
                    new Plain(new CompPoint(-25,  25, -70), new CompPoint( 25,  25, 70), new CompPoint(0, -1, 0)),
                    Color.OrangeRed, MaterialType.Matte, true, false, false),

                new SceneElement("Room_Left", ElemType.Plain,
                    new Plain(new CompPoint(-25, -25, -70), new CompPoint(-25,  25, 70), new CompPoint(1, 0, 0)),
                    Color.Beige, MaterialType.Matte, true, false, false),

                new SceneElement("Room_Right", ElemType.Plain,
                    new Plain(new CompPoint( 25, -25, -70), new CompPoint( 25,  25, 70), new CompPoint(-1, 0, 0)),
                    Color.DeepSkyBlue, MaterialType.Matte, true, false, false),

                new SceneElement("Room_Back", ElemType.Plain,
                    new Plain(new CompPoint(-25, -25, -70), new CompPoint( 25,  25, -70), new CompPoint(0, 0, 1)),
                    Color.Blue, MaterialType.Matte, true, false, false),
                
                // Кубик 1 (золотистый)
                new SceneElement("Cube1_Front", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x - cube1Radius, cube1Center.y - cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(cube1Center.x + cube1Radius, cube1Center.y + cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(0, 0, 1)),
                    cube1Col, cube1Material, true, true, true),

                new SceneElement("Cube1_Back", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x - cube1Radius, cube1Center.y - cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(cube1Center.x + cube1Radius, cube1Center.y + cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(0, 0, -1)),
                    cube1Col, cube1Material, true, true, true),

                new SceneElement("Cube1_Left", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x - cube1Radius, cube1Center.y - cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(cube1Center.x - cube1Radius, cube1Center.y + cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(1, 0, 0)),
                    cube1Col, cube1Material, true, true, true),

                new SceneElement("Cube1_Right", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x + cube1Radius, cube1Center.y - cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(cube1Center.x + cube1Radius, cube1Center.y + cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(-1, 0, 0)),
                    cube1Col, cube1Material, true, true, true),

                new SceneElement("Cube1_Bottom", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x - cube1Radius, cube1Center.y - cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(cube1Center.x + cube1Radius, cube1Center.y - cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(0, -1, 0)),
                    cube1Col, cube1Material, true, true, true),

                new SceneElement("Cube1_Top", ElemType.Cube,
                    new Plain(new CompPoint(cube1Center.x - cube1Radius, cube1Center.y + cube1Radius, cube1Center.z - cube1Radius),
                             new CompPoint(cube1Center.x + cube1Radius, cube1Center.y + cube1Radius, cube1Center.z + cube1Radius),
                             new CompPoint(0, 1, 0)),
                    cube1Col, cube1Material, true, true, true),
                
                // Кубик 2 (розовый)
                new SceneElement("Cube2_Front", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x - cube2Radius, cube2Center.y - cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(cube2Center.x + cube2Radius, cube2Center.y + cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(0, 0, 1)),
                    cube2Col, cube2Material, true, true, false),

                new SceneElement("Cube2_Back", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x - cube2Radius, cube2Center.y - cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(cube2Center.x + cube2Radius, cube2Center.y + cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(0, 0, -1)),
                    cube2Col, cube2Material, true, true, false),

                new SceneElement("Cube2_Left", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x - cube2Radius, cube2Center.y - cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(cube2Center.x - cube2Radius, cube2Center.y + cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(1, 0, 0)),
                    cube2Col, cube2Material, true, true, false),

                new SceneElement("Cube2_Right", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x + cube2Radius, cube2Center.y - cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(cube2Center.x + cube2Radius, cube2Center.y + cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(-1, 0, 0)),
                    cube2Col, cube2Material, true, true, false),

                new SceneElement("Cube2_Bottom", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x - cube2Radius, cube2Center.y - cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(cube2Center.x + cube2Radius, cube2Center.y - cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(0, -1, 0)),
                    cube2Col, cube2Material, true, true, false),

                new SceneElement("Cube2_Top", ElemType.Cube,
                    new Plain(new CompPoint(cube2Center.x - cube2Radius, cube2Center.y + cube2Radius, cube2Center.z - cube2Radius),
                             new CompPoint(cube2Center.x + cube2Radius, cube2Center.y + cube2Radius, cube2Center.z + cube2Radius),
                             new CompPoint(0, 1, 0)),
                    cube2Col, cube2Material, true, true, false)
            };

            // Источники света
            allLightSources = new List<LightSource>
            {
                // Один основной источник света
                new LightSource(new CompPoint(20, -18, 42), 0.8),
                
                // Дополнительные источники (можно включать/выключать)
                new LightSource(new CompPoint(0, 0, 0), 0.3),
                new LightSource(new CompPoint(20, 10, 15), 0.5)
            };
        }

        public void RedrawScene()
        {
            // Показываем курсор ожидания
            Cursor = Cursors.WaitCursor;

            try
            {
                // Фильтруем сцену по свойствам
                var filteredScene = RayTracing.FilterScene(allElements, sceneProperties);

                // Отрисовываем сцену
                room.Image = RayTracing.rayTracing(room.Width, room.Height,
                    filteredScene, allLightSources, sceneProperties);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ShowPropertiesForm()
        {
            using (var form = new PropertiesForm(sceneProperties, this))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Перерисовываем сцену после закрытия формы свойств
                    RedrawScene();
                }
            }
        }

        // Метод для обновления свойств сцены из формы свойств
        public void UpdateSceneProperties(SceneProperties newProperties)
        {
            sceneProperties = newProperties.Clone();
        }
    }

    // Форма управления свойствами
    public class PropertiesForm : Form
    {
        private SceneProperties properties;
        private CornellRoom mainForm;

        private CheckBox chkCube1, chkCube1Mirror, chkCube1Transparent;
        private CheckBox chkCube2, chkCube2Mirror;
        private CheckBox chkSphere1, chkSphere1Mirror, chkSphere1Transparent;
        private CheckBox chkSphere2, chkSphere3;
        private CheckBox chkSingleLight, chkMultipleLights;

        public PropertiesForm(SceneProperties props, CornellRoom main)
        {
            properties = props.Clone();
            mainForm = main;
            InitializeComponent();
            LoadProperties();
        }

        private void InitializeComponent()
        {
            this.Text = "Управление свойствами сцены";
            this.Size = new Size(400, 550);
            this.StartPosition = FormStartPosition.CenterScreen;

            var panel = new TableLayoutPanel();
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(10);
            panel.RowCount = 16;
            panel.ColumnCount = 2;

            // Настраиваем строки
            for (int i = 0; i < panel.RowCount; i++)
            {
                panel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            // Заголовки
            AddHeader(panel, "Кубы:", 0);

            // Куб 1
            chkCube1 = AddCheckBox(panel, "Куб 1 (золотистый)", 1);
            chkCube1Mirror = AddCheckBox(panel, "  Зеркальный", 2);
            chkCube1Transparent = AddCheckBox(panel, "  Прозрачный", 3);

            // Куб 2
            chkCube2 = AddCheckBox(panel, "Куб 2 (розовый)", 4);
            chkCube2Mirror = AddCheckBox(panel, "  Зеркальный", 5);

            AddHeader(panel, "Сферы:", 6);

            // Сферы
            chkSphere1 = AddCheckBox(panel, "Сфера 1 (аквамариновая)", 7);
            chkSphere1Mirror = AddCheckBox(panel, "  Зеркальная", 8);
            chkSphere1Transparent = AddCheckBox(panel, "  Прозрачная", 9);

            chkSphere2 = AddCheckBox(panel, "Сфера 2 (зелёная)", 10);
            chkSphere3 = AddCheckBox(panel, "Сфера 3 (красная)", 11);

            AddHeader(panel, "Освещение:", 12);

            // Освещение
            chkSingleLight = AddCheckBox(panel, "Один источник света", 13);
            chkMultipleLights = AddCheckBox(panel, "Несколько источников", 14);

            // Кнопки
            var btnApply = new Button { Text = "Применить", Height = 40 };
            var btnCancel = new Button { Text = "Отмена", Height = 40 };

            panel.Controls.Add(btnApply, 0, 15);
            panel.Controls.Add(btnCancel, 1, 15);

            btnApply.Click += (s, e) => ApplyProperties();
            btnCancel.Click += (s, e) => this.Close();

            this.Controls.Add(panel);
        }

        private void AddHeader(TableLayoutPanel panel, string text, int row)
        {
            var label = new Label
            {
                Text = text,
                Font = new Font("Arial", 10, FontStyle.Bold),
                AutoSize = true,
                Margin = new Padding(0, 10, 0, 5)
            };
            panel.Controls.Add(label, 0, row);
            panel.SetColumnSpan(label, 2);
        }

        private CheckBox AddCheckBox(TableLayoutPanel panel, string text, int row)
        {
            var checkBox = new CheckBox
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(5)
            };
            panel.Controls.Add(checkBox, 0, row);
            panel.SetColumnSpan(checkBox, 2);
            return checkBox;
        }

        private void LoadProperties()
        {
            // Куб 1
            chkCube1.Checked = properties.ShowCube1;
            chkCube1Mirror.Checked = properties.Cube1Mirror;
            chkCube1Transparent.Checked = properties.Cube1Transparent;

            // Куб 2
            chkCube2.Checked = properties.ShowCube2;
            chkCube2Mirror.Checked = properties.Cube2Mirror;

            // Сферы
            chkSphere1.Checked = properties.ShowSphere1;
            chkSphere1Mirror.Checked = properties.Sphere1Mirror;
            chkSphere1Transparent.Checked = properties.Sphere1Transparent;
            chkSphere2.Checked = properties.ShowSphere2;
            chkSphere3.Checked = properties.ShowSphere3;

            // Освещение
            chkSingleLight.Checked = properties.UseSingleLight;
            chkMultipleLights.Checked = properties.UseMultipleLights;

            // Взаимоисключающие свойства
            chkCube1Mirror.Enabled = chkCube1.Checked;
            chkCube1Transparent.Enabled = chkCube1.Checked;
            chkCube2Mirror.Enabled = chkCube2.Checked;
            chkSphere1Mirror.Enabled = chkSphere1.Checked;
            chkSphere1Transparent.Enabled = chkSphere1.Checked;

            // Обработчики изменения
            chkCube1.CheckedChanged += (s, e) =>
            {
                chkCube1Mirror.Enabled = chkCube1.Checked;
                chkCube1Transparent.Enabled = chkCube1.Checked;
            };

            chkCube2.CheckedChanged += (s, e) =>
            {
                chkCube2Mirror.Enabled = chkCube2.Checked;
            };

            chkSphere1.CheckedChanged += (s, e) =>
            {
                chkSphere1Mirror.Enabled = chkSphere1.Checked;
                chkSphere1Transparent.Enabled = chkSphere1.Checked;
            };

            // Взаимоисключающие опции для одного объекта
            chkCube1Mirror.CheckedChanged += (s, e) =>
            {
                if (chkCube1Mirror.Checked)
                    chkCube1Transparent.Checked = false;
            };

            chkCube1Transparent.CheckedChanged += (s, e) =>
            {
                if (chkCube1Transparent.Checked)
                    chkCube1Mirror.Checked = false;
            };

            chkSphere1Mirror.CheckedChanged += (s, e) =>
            {
                if (chkSphere1Mirror.Checked)
                    chkSphere1Transparent.Checked = false;
            };

            chkSphere1Transparent.CheckedChanged += (s, e) =>
            {
                if (chkSphere1Transparent.Checked)
                    chkSphere1Mirror.Checked = false;
            };
        }

        private void ApplyProperties()
        {
            // Сохраняем свойства
            properties.ShowCube1 = chkCube1.Checked;
            properties.Cube1Mirror = chkCube1Mirror.Checked;
            properties.Cube1Transparent = chkCube1Transparent.Checked;

            properties.ShowCube2 = chkCube2.Checked;
            properties.Cube2Mirror = chkCube2Mirror.Checked;

            properties.ShowSphere1 = chkSphere1.Checked;
            properties.Sphere1Mirror = chkSphere1Mirror.Checked;
            properties.Sphere1Transparent = chkSphere1Transparent.Checked;
            properties.ShowSphere2 = chkSphere2.Checked;
            properties.ShowSphere3 = chkSphere3.Checked;

            properties.UseSingleLight = chkSingleLight.Checked;
            properties.UseMultipleLights = chkMultipleLights.Checked;

            // Обновляем сцену
            mainForm.UpdateSceneProperties(properties);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}