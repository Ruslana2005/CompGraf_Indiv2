using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CompGraphicsInd02
{
    enum ElemType
    {
        Circle = 1,
        Cube,
        Plain
    };

    enum MaterialType
    {
        Matte = 1,
        Mirror,
        Transparent
    }

    class Elem
    {
        public string Id { get; set; }
        public Elem()
        {
            Id = Guid.NewGuid().ToString();
        }
    }

    class Sphere : Elem
    {
        public CompPoint Center { get; set; }
        public double Radius { get; set; }
        public Sphere(CompPoint c, double r)
        {
            Center = c;
            Radius = r;
        }
    }

    class Cube : Elem
    {
        public CompPoint MinPointValue { get; set; }
        public CompPoint MaxPointValue { get; set; }
        public Cube(CompPoint min, CompPoint max)
        {
            MinPointValue = min;
            MaxPointValue = max;
        }
    }

    class Plain : Elem
    {
        public CompPoint MinPoint { get; set; }
        public CompPoint MaxPoint { get; set; }
        public CompPoint Normal { get; set; }
        public Plain(CompPoint _MinPoint, CompPoint _MaxPoint, CompPoint _Normal)
        {
            MinPoint = _MinPoint;
            MaxPoint = _MaxPoint;
            Normal = _Normal;
        }
    }

    class SceneElement
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public ElemType Type { get; set; }
        public Elem Element { get; set; }
        public Color AmbientColor { get; set; }
        public MaterialType Material { get; set; }
        public bool Visible { get; set; }
        public bool CanBeMirror { get; set; }
        public bool CanBeTransparent { get; set; }

        public SceneElement(string name, ElemType _Type, Elem _Elem, Color _Color, MaterialType _Material, bool visible = true, bool canMirror = false, bool canTransparent = false)
        {
            Id = Guid.NewGuid().ToString();
            Name = name;
            Type = _Type;
            Element = _Elem;
            AmbientColor = _Color;
            Material = _Material;
            Visible = visible;
            CanBeMirror = canMirror;
            CanBeTransparent = canTransparent;
        }

        public SceneElement CloneWithMaterial(MaterialType newMaterial)
        {
            return new SceneElement(Name, Type, Element, AmbientColor, newMaterial, Visible, CanBeMirror, CanBeTransparent);
        }
    }

    class LightSource
    {
        public CompPoint Position { get; set; }
        public double Intens { get; set; }
        public LightSource(CompPoint _Position, double _Intens)
        {
            Position = _Position;
            Intens = _Intens;
        }
    }

    public class SceneProperties
    {
        // Куб 1 (золотистый)
        public bool ShowCube1 { get; set; } = true;
        public bool Cube1Mirror { get; set; } = false;
        public bool Cube1Transparent { get; set; } = false;

        // Куб 2 (розовый)
        public bool ShowCube2 { get; set; } = true;
        public bool Cube2Mirror { get; set; } = false;

        // Сфера 1 (аквамариновая)
        public bool ShowSphere1 { get; set; } = true;
        public bool Sphere1Mirror { get; set; } = false;
        public bool Sphere1Transparent { get; set; } = false;

        // Сфера 2 (зелёная)
        public bool ShowSphere2 { get; set; } = true;

        // Сфера 3 (красная)
        public bool ShowSphere3 { get; set; } = true;

        // Источники света
        public bool UseSingleLight { get; set; } = true;
        public bool UseMultipleLights { get; set; } = false;

        public SceneProperties Clone()
        {
            return new SceneProperties
            {
                ShowCube1 = this.ShowCube1,
                Cube1Mirror = this.Cube1Mirror,
                Cube1Transparent = this.Cube1Transparent,
                ShowCube2 = this.ShowCube2,
                Cube2Mirror = this.Cube2Mirror,
                ShowSphere1 = this.ShowSphere1,
                Sphere1Mirror = this.Sphere1Mirror,
                Sphere1Transparent = this.Sphere1Transparent,
                ShowSphere2 = this.ShowSphere2,
                ShowSphere3 = this.ShowSphere3,
                UseSingleLight = this.UseSingleLight,
                UseMultipleLights = this.UseMultipleLights
            };
        }
    }

    class RayTracing
    {
        public static Bitmap rayTracing(int width, int heigh, List<SceneElement> scene,
            List<LightSource> lightSources, SceneProperties properties = null)
        {
            if (properties == null)
                properties = new SceneProperties();

            CompPoint lookup = new CompPoint(0, 0, -20);
            Bitmap newImg = new Bitmap(width, heigh);

            // Фильтруем светильники по настройкам
            var filteredLights = FilterLights(lightSources, properties);

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < heigh; j++)
                {
                    CompPoint point = get3DCoords(i, j, width, heigh);
                    Color color = Ray(lookup, Camera.normalize(point), scene,
                        filteredLights, 3, properties);
                    newImg.SetPixel(i, j, color);
                }
            }
            return newImg;
        }

        private static List<LightSource> FilterLights(List<LightSource> lights, SceneProperties properties)
        {
            if (properties.UseSingleLight)
            {
                // Возвращаем только первый источник света
                return lights.Take(1).ToList();
            }
            return lights;
        }

        private static Color Ray(CompPoint lookup, CompPoint ray, List<SceneElement> scene,
            List<LightSource> lights, int recursion, SceneProperties properties)
        {
            SceneElement closest = null;
            double closestT = double.NaN;
            closestElem(lookup, ray, scene, out closest, out closestT, properties);
            if (closest == null)
            {
                return Color.Black;
            }

            CompPoint closestPoint = new CompPoint(lookup.x + closestT * ray.x,
                lookup.y + closestT * ray.y,
                lookup.z + closestT * ray.z);

            CompPoint normal = null;

            if (closest.Type == ElemType.Circle)
            {
                Sphere sphere = (Sphere)closest.Element;
                normal = Camera.normalize(new CompPoint(closestPoint.x - sphere.Center.x,
                    closestPoint.y - sphere.Center.y,
                    closestPoint.z - sphere.Center.z));
            }
            else
            {
                Plain plain = (Plain)closest.Element;
                normal = plain.Normal;
            }

            Color initial = closest.AmbientColor;
            double intens = recalcLight(closestPoint, normal, lights, scene, properties);

            // Ограничиваем интенсивность
            intens = Math.Max(0.1, Math.Min(1.0, intens));

            Color calculated = Color.FromArgb(
                (int)(initial.R * intens),
                (int)(initial.G * intens),
                (int)(initial.B * intens));

            if (recursion == 0 || closest.Material == MaterialType.Matte)
            {
                return calculated;
            }
            else
            {
                CompPoint reflectedRay = null;
                if (closest.Material == MaterialType.Mirror)
                {
                    reflectedRay = Camera.normalize(reflect(new CompPoint(-ray.x, -ray.y, -ray.z), normal));
                }
                else if (closest.Material == MaterialType.Transparent)
                {
                    reflectedRay = Camera.normalize(refract(ray, normal));
                }
                Color reflectedColor = Ray(closestPoint, reflectedRay, scene, lights, recursion - 1, properties);

                // Смешиваем цвета в зависимости от материала
                double blendFactor = (closest.Material == MaterialType.Transparent) ? 0.5 : 0.7;

                Color res = Color.FromArgb(
                    (int)(calculated.R * (1 - blendFactor) + reflectedColor.R * blendFactor),
                    (int)(calculated.G * (1 - blendFactor) + reflectedColor.G * blendFactor),
                    (int)(calculated.B * (1 - blendFactor) + reflectedColor.B * blendFactor));

                return res;
            }
        }

        private static void closestElem(CompPoint lookup, CompPoint ray, List<SceneElement> scene,
            out SceneElement closest, out double closestT, SceneProperties properties)
        {
            closest = null;
            closestT = double.NaN;
            foreach (SceneElement sceneElement in scene)
            {
                // Пропускаем невидимые элементы
                if (!sceneElement.Visible)
                    continue;

                double intersection = intersects(lookup, ray, sceneElement);
                if (!double.IsNaN(intersection))
                {
                    if (closest == null)
                    {
                        closest = sceneElement;
                        closestT = intersection;
                    }
                    else
                    {
                        if (intersection < closestT)
                        {
                            closestT = intersection;
                            closest = sceneElement;
                        }
                    }
                }
            }
        }

        private static double recalcLight(CompPoint point, CompPoint normal, List<LightSource> lights,
            List<SceneElement> scene, SceneProperties properties)
        {
            double i = 0.1; // базовое освещение
            foreach (var light in lights)
            {
                CompPoint l = new CompPoint(light.Position.x - point.x,
                    light.Position.y - point.y,
                    light.Position.z - point.z);

                SceneElement shadowElem = null;
                double shadowT = 0;
                closestElem(point, l, scene, out shadowElem, out shadowT, properties);

                if (shadowElem != null && shadowElem.Type != ElemType.Plain)
                {
                    continue; // Объект в тени
                }

                double normalMult = Camera.scalar(normal, l);
                if (normalMult > 0)
                {
                    i += light.Intens * normalMult / (mod(normal) * mod(l));
                }
            }
            return Math.Min(i, 1.0); // Ограничиваем максимальную яркость
        }

        private static double intersects(CompPoint lookup, CompPoint ray, SceneElement element)
        {
            switch (element.Type)
            {
                case (ElemType.Circle):
                    {
                        Sphere sphere = (Sphere)element.Element;
                        CompPoint OC = new CompPoint(lookup.x - sphere.Center.x,
                            lookup.y - sphere.Center.y,
                            lookup.z - sphere.Center.z);

                        double k1 = Camera.scalar(ray, ray);
                        double k2 = 2 * Camera.scalar(OC, ray);
                        double k3 = Camera.scalar(OC, OC) - sphere.Radius * sphere.Radius;

                        double D = k2 * k2 - 4 * k1 * k3;
                        if (D < 0.000001)
                        {
                            return Double.NaN;
                        }

                        double t1 = (-k2 + Math.Sqrt(D)) / (2 * k1);
                        double t2 = (-k2 - Math.Sqrt(D)) / (2 * k1);

                        if (t1 <= 0.000001)
                        {
                            return double.NaN;
                        }

                        return t2 > 0.000001 ? t2 : t1;
                    }
                case (ElemType.Cube):
                case (ElemType.Plain):
                    {
                        Plain plain = (Plain)element.Element;

                        CompPoint normal = Camera.normalize(plain.Normal);

                        CompPoint diff = new CompPoint(lookup.x - plain.MaxPoint.x,
                            lookup.y - plain.MaxPoint.y,
                            lookup.z - plain.MaxPoint.z);

                        double prod1 = Camera.scalar(diff, normal);
                        double prod2 = Camera.scalar(ray, normal);
                        double prod3 = -prod1 / prod2;

                        if (prod3 < 0.000001)
                        {
                            return double.NaN;
                        }

                        CompPoint interPoint = new CompPoint(lookup.x + prod3 * ray.x,
                            lookup.y + prod3 * ray.y,
                            lookup.z + prod3 * ray.z);
                        if (pointInPlane(plain, interPoint))
                        {
                            return prod3;
                        }
                        else
                        {
                            return double.NaN;
                        }
                    }
                default:
                    return double.NaN;
            }
        }

        private static CompPoint reflect(CompPoint ray, CompPoint normal)
        {
            double t = 2 * Camera.scalar(ray, normal);
            return new CompPoint(t * normal.x - ray.x, t * normal.y - ray.y, t * normal.z - ray.z);
        }

        private static CompPoint refract(CompPoint ray, CompPoint normal)
        {
            const double n1 = 1.1; // Коэффициент преломления объекта
            const double n2 = 1.0; // Коэффициент преломления воздуха
            CompPoint sn = Camera.normalize(Camera.scalar(ray, normal) < 0 ? normal :
                new CompPoint(-normal.x, -normal.y, -normal.z));
            CompPoint rd = Camera.normalize(ray);

            double inC1 = -Camera.scalar(sn, rd);
            double inN = inC1 > 0 ? n1 / n2 : n2 / n1;
            double inC2 = Math.Sqrt(Math.Max(1 - inN * inN * (1 - inC1 * inC1), 0));

            return new CompPoint(ray.x * inN + normal.x * (inN * inC1 - inC2),
                ray.y * inN + normal.y * (inN * inC1 - inC2),
                ray.z * inN + normal.z * (inN * inC1 - inC2));
        }

        private static CompPoint get3DCoords(int x, int y, int width, int heigh)
        {
            double xPrep = (x - width / 2) * (100.0 / width);
            double yPrep = ((y - heigh / 2) * (-1)) * (100.0 / heigh);
            return new CompPoint(yPrep, xPrep, 100);
        }

        private static double mod(CompPoint point)
        {
            return Math.Sqrt(point.x * point.x + point.y * point.y + point.z * point.z);
        }

        private static bool pointInPlane(Plain plain, CompPoint point)
        {
            bool xval = (point.x - Math.Max(plain.MaxPoint.x, plain.MinPoint.x) <= 0.00001) &&
                (point.x - Math.Min(plain.MaxPoint.x, plain.MinPoint.x) >= -0.00001);
            bool yval = (point.y - Math.Max(plain.MaxPoint.y, plain.MinPoint.y) <= 0.00001) &&
                (point.y - Math.Min(plain.MaxPoint.y, plain.MinPoint.y) >= -0.00001);
            bool zval = (point.z - Math.Max(plain.MaxPoint.z, plain.MinPoint.z) <= 0.00001) &&
                (point.z - Math.Min(plain.MaxPoint.z, plain.MinPoint.z) >= -0.00001);

            return xval && yval && zval;
        }

        public static List<SceneElement> FilterScene(List<SceneElement> allElements, SceneProperties properties)
        {
            var result = new List<SceneElement>();

            foreach (var element in allElements)
            {
                var newElement = element;

                // Применяем свойства материалов в зависимости от имени объекта
                if (element.Name.Contains("Cube1"))
                {
                    if (!properties.ShowCube1)
                        continue;

                    if (properties.Cube1Mirror)
                        newElement = element.CloneWithMaterial(MaterialType.Mirror);
                    else if (properties.Cube1Transparent)
                        newElement = element.CloneWithMaterial(MaterialType.Transparent);
                    else
                        newElement = element.CloneWithMaterial(MaterialType.Matte);
                }
                else if (element.Name.Contains("Cube2"))
                {
                    if (!properties.ShowCube2)
                        continue;

                    if (properties.Cube2Mirror)
                        newElement = element.CloneWithMaterial(MaterialType.Mirror);
                    else
                        newElement = element.CloneWithMaterial(MaterialType.Matte);
                }
                else if (element.Name.Contains("Sphere1"))
                {
                    if (!properties.ShowSphere1)
                        continue;

                    if (properties.Sphere1Mirror)
                        newElement = element.CloneWithMaterial(MaterialType.Mirror);
                    else if (properties.Sphere1Transparent)
                        newElement = element.CloneWithMaterial(MaterialType.Transparent);
                    else
                        newElement = element.CloneWithMaterial(MaterialType.Matte);
                }
                else if (element.Name.Contains("Sphere2"))
                {
                    if (!properties.ShowSphere2)
                        continue;
                    newElement = element.CloneWithMaterial(MaterialType.Matte);
                }
                else if (element.Name.Contains("Sphere3"))
                {
                    if (!properties.ShowSphere3)
                        continue;
                    newElement = element.CloneWithMaterial(MaterialType.Matte);
                }
                else
                {
                    // Стены комнаты
                    newElement = element.CloneWithMaterial(element.Material);
                }

                result.Add(newElement);
            }

            return result;
        }
    }
}