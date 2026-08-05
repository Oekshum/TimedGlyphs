using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PartType = class_139;
using Texture = class_256;
using Permissions = enum_149;
using Quintessential;
using MonoMod.Utils;

namespace TimedGlyphsTest
{
    internal class Glyphs
    {
        public static PartType Toaster;

        public static readonly int ToastTime = 4;

        public static Texture[] toasterIris = Brimstone.API.GetAnimation("textures/parts/oekshum/timedglyphs/iris_full_toaster.array", "iris_full_toaster", 16);

        public static HexIndex toasterCenter = new(0, 0);
        public static void AddPartTypes()
        {
            Toaster = Brimstone.API.CreateSimpleGlyph(
                ID: "timedglyphs-toaster",
                name: "Glyph of the Toaster",
                description: "Toast your salt, and hope it doesnt burn.",
                cost: 15,
                glow: class_238.field_1989.field_97.field_382,
                stroke: class_238.field_1989.field_97.field_383,
                icon: class_238.field_1989.field_90.field_245.field_299,
                hoveredIcon: class_238.field_1989.field_90.field_245.field_300,
                usedHexes: new HexIndex[] { toasterCenter },
                customPermission: TimedGlyphs.ToasterPermission
                );

            QApi.AddPartTypeToPanel(Toaster, false);

            QApi.AddPartType(Toaster, static (part, pos, editor, renderer) =>
            {
                PartSimState pss = editor.method_507().method_481(part);
                class_236 partWrapper = editor.method_1989(part, pos);
                float time = editor.method_504();
                DynamicData data = new(pss);
                int countdown = 0;
                object countdownObj = data.Get("countdown");
                if (countdownObj != null)
                {
                    countdown = (int)countdownObj;
                }
                Vector2 offset = new(41f, 49f);
                renderer.method_523(class_238.field_1989.field_90.field_169, Vector2.Zero, offset, 0f);
                int irisFrame = 0;
                bool afterIrisOpens = false;
                float moleculeTime = time;
                Molecule risingAtom = null;
                Vector2 risingOffset = partWrapper.field_1984 + class_187.field_1742.method_492(toasterCenter).Rotated(partWrapper.field_1985);

                bool activated = countdown == ToastTime || pss.field_2743;
                if (activated)
                {
                    irisFrame = class_162.method_404((int)((pss.field_2743 ? class_162.method_411(1, -1, time) : class_162.method_411(-1, 1, time)) * 16f), 0, 15);
                    if (countdown == ToastTime)
                    {
                        moleculeTime = 1 - moleculeTime;

                    }
                    afterIrisOpens = moleculeTime > 0.5f;
                    risingAtom = Molecule.method_1121(pss.field_2744[0]);
                } else if (countdown != 0)
                {
                    irisFrame = 15;
                }

                renderer.method_528(class_238.field_1989.field_90.field_228.field_272, toasterCenter, Vector2.Zero);
                if (activated && !afterIrisOpens)
                {
                    Editor.method_925(risingAtom, risingOffset, new HexIndex(0, 0), 0f, 1f, moleculeTime, 1f, false, null);
                }
                renderer.method_529(toasterIris[irisFrame], toasterCenter, Vector2.Zero);
                renderer.method_528(class_238.field_1989.field_90.field_228.field_271, toasterCenter, Vector2.Zero);
                if (activated && afterIrisOpens)
                {
                    Editor.method_925(risingAtom, risingOffset, new HexIndex(0, 0), 0f, 1f, moleculeTime, 1f, false, null);
                }
            });

            QApi.RunDuringCycle(static (sim, part, pss, first) =>
            {
                if (part.method_1159() == Toaster)
                {
                    DynamicData data = new(pss);
                    int countdown = 0;
                    object countdownObj = data.Get("countdown");
                    if (countdownObj != null)
                    {
                        countdown = (int)countdownObj;
                    }
                    if (first)
                    {
                        if (countdown == 1)
                        {
                            countdown = 0;
                            Brimstone.API.AddSmallCollider(sim, part, toasterCenter);
                            pss.field_2743 = true;
                            pss.field_2744 = new AtomType[] { Brimstone.API.VanillaAtoms.fire };
                        } else if (countdown > 1)
                        {
                            countdown--;
                        } else
                        {
                            if (!sim.FindAtomRelative(part, toasterCenter).method_99(out AtomReference salt))
                            {
                                goto setState;
                            }
                            if (salt.field_2281 ||  salt.field_2282 || salt.field_2280 != Brimstone.API.VanillaAtoms.salt)
                            {
                                goto setState;
                            }
                            Brimstone.API.RemoveAtom(salt);
                            pss.field_2744 = new AtomType[] { salt.field_2280 };
                            countdown = ToastTime;
                        }
                    } else if (pss.field_2743)
                    {
                        Brimstone.API.AddAtom(sim, part, toasterCenter, pss.field_2744[0]);
                    }
                setState:
                    data.Set("countdown", countdown);
                }
            });
        }
    }
}
