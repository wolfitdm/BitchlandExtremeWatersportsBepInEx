using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using Den.Tools;
using HarmonyLib;
using SemanticVersioning;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;

namespace BitchlandExtremeWatersportsBepInEx
{
    [BepInPlugin("com.wolfitdm.BitchlandExtremeWatersportsBepInEx", "BitchlandExtremeWatersportsBepInEx Plugin", "1.0.0.0")]
    public class BitchlandExtremeWatersportsBepInEx : BaseUnityPlugin
    {
        internal static new ManualLogSource Logger;

        private static ConfigEntry<bool> configEnableMe;
        private static ConfigEntry<bool> configUseHarmonyPissMeOn;
        private static ConfigEntry<bool> configUsePissHotKeys;
        private static ConfigEntry<KeyCode> configKeyCodePissMode;
        private static ConfigEntry<KeyCode> configKeyCodePissFaceMode;
        private static ConfigEntry<KeyCode> configKeyCodePiss;
        private static ConfigEntry<KeyCode> configKeyCodeNPCPiss;
        private static ConfigEntry<KeyCode> configKeyCodePissFace;
        private static ConfigEntry<KeyCode> configKeyCodeNPCPissFace;

        public static bool animatorHasAnimState(Animator animator, int anim)
        {
            if (animator == null) return false;

            int layers = animator.layerCount;

            if (layers == 0)
            {
                return false;
            }

            for (int i = 0; i < layers; i++)
            {
                AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(i);

                int clipHash = stateInfo.shortNameHash;

                if (anim == clipHash)
                {
                    return true;
                }
            }

            return false;
        }
        public static bool animatorHasAnimClip(Animator animator, string anim)
        {
            if (animator == null) return false;

            int layers = animator.layerCount;

            if (layers == 0)
            {
                return false;
            }

            for (int i = 0; i < layers; i++)
            {
                AnimatorClipInfo[] clipInfo = animator.GetCurrentAnimatorClipInfo(i);

                int clipInfoLength = clipInfo.Length;

                for (int j = 0; j < clipInfoLength; j++)
                {
                    string clipName = clipInfo[j].clip.name;

                    if (clipName == anim)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public BitchlandExtremeWatersportsBepInEx()
        {
        }

        public static Type MyGetType(string originalClassName)
        {
            return Type.GetType(originalClassName + ",Assembly-CSharp");
        }

        public static Type MyGetTypeUnityEngine(string originalClassName)
        {
            return Type.GetType(originalClassName + ",UnityEngine");
        }

        private static string pluginKey = "General.Toggles";
        private static string pluginKeyControlsStripMode = "StripMode.KeyControls";

        public static bool enableMe = false;
        public static bool useHarmonyPissMeOnPatch = true;
        public static bool usePissHotKeys = true;
        private static KeyCode keyCodePiss;
        private static KeyCode keyCodeNPCPiss;
        private static KeyCode keyCodePissFace;
        private static KeyCode keyCodeNPCPissFace;
        private static KeyCode keyCodePissMode;
        private static KeyCode keyCodePissFaceMode;
        private static string pluginKeyControlsPiss = "Piss.KeyControls";

        private void Awake()
        {
            // Plugin startup logic
            Logger = base.Logger;

            configEnableMe = Config.Bind(pluginKey,
                                              "EnableMe",
                                              true,
                                             "Whether or not you want enable this mod (default true also yes, you want it, and false = no)");

            enableMe = configEnableMe.Value;

            configUseHarmonyPissMeOn = Config.Bind(pluginKey,
                   "UseHarmonyPissMeOn",
                   true,
                   "Whether or not you want use harmony piss me on patch (default true also yes, you want it, and false = no)");

            configUsePissHotKeys = Config.Bind(pluginKey,
                    "UsePissHotKeys",
                    true,
                    "Whether or not you want use piss hot keys (default true also yes, you want it, and false = no)");

            configKeyCodePissMode = Config.Bind(pluginKeyControlsPiss,
                                               "KeyCodePissMode",
                                                KeyCode.F5,
                                               "KeyCode to toggle pissmode, default F5");

            configKeyCodePissFaceMode = Config.Bind(pluginKeyControlsPiss,
                                   "KeyCodePissFaceMode",
                                    KeyCode.F6,
                                   "KeyCode to toggle pissfacemode, default F6");

            configKeyCodePiss = Config.Bind(pluginKeyControlsPiss,
                                               "KeyCodePlayerPiss",
                                                KeyCode.F7,
                                               "KeyCode to piss, default F7");

            configKeyCodeNPCPiss = Config.Bind(pluginKeyControlsPiss,
                                   "KeyCodeNPCPiss",
                                    KeyCode.F10,
                                   "KeyCode for npc to piss, default F10");

            configKeyCodePissFace = Config.Bind(pluginKeyControlsPiss,
                                   "KeyCodePlayerPissFace",
                                    KeyCode.F9,
                                   "KeyCode to piss face, default F9");

            configKeyCodeNPCPissFace = Config.Bind(pluginKeyControlsPiss,
                                   "KeyCodeNPCPissFace",
                                    KeyCode.F11,
                                   "KeyCode for npc to piss face, default F11");

            useHarmonyPissMeOnPatch = configUseHarmonyPissMeOn.Value;
            usePissHotKeys = configUsePissHotKeys.Value;

            keyCodePiss = configKeyCodePiss.Value;
            keyCodeNPCPiss = configKeyCodeNPCPiss.Value;
            keyCodePissFace = configKeyCodePissFace.Value;
            keyCodeNPCPissFace = configKeyCodeNPCPissFace.Value;
            keyCodePissMode = configKeyCodePissMode.Value;
            keyCodePissFaceMode = configKeyCodePissFaceMode.Value;

            PatchAllHarmonyMethods();

            Logger.LogInfo($"Plugin BitchlandExtremeWatersportsBepInEx BepInEx is loaded!");
        }

        private static bool pissmode = false;
        private static bool pissfacemode = false;
        private static bool playerPissedMeState = false;
        private static float pissDuration = 10f;
        public static List<GameObject> playerPissedMe = new List<GameObject>();
        public static T MyGetComponent<T>(GameObject obj) where T : Interactible
        {
            if (obj == null)
            {
                return default;
            }
            T component = obj.GetComponent<T>();

            if (component != null && component.gameObject == obj)
            {
                return component;
            }

            T[] components = obj.GetComponents<T>();

            if (components != null)
            {
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i].gameObject == obj)
                    {
                        return components[i];
                    }
                }
            }
            return default;
        }
        public static T MyGetComponentPerson<T>(GameObject obj) where T : Person
        {
            if (obj == null)
            {
                return default;
            }
            T component = obj.GetComponent<T>();

            if (component != null && component.gameObject == obj)
            {
                return component;
            }

            T[] components = obj.GetComponents<T>();

            if (components != null)
            {
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i].gameObject == obj)
                    {
                        return components[i];
                    }
                }
            }
            return default;
        }
        public static GameObject getInteract()
        {
            try
            {
                if (Main.Instance.Player == null || Main.Instance.Player.WeaponInv == null || Main.Instance.Player.WeaponInv.IntLookingAt == null)
                {
                    return null;
                }

                Interactible la = Main.Instance.Player.WeaponInv.IntLookingAt;

                if (la != null)
                {
                    GameObject ga = la.gameObject;
                    return ga;
                }
            }
            catch (Exception e)
            {
            }
            return null;
        }
        public static GameObject getPersonInteract()
        {
            GameObject ga = getInteract();

            if (ga == null)
            {
                Person person = Main.Instance.GameplayMenu.PersonChattingTo;
                if (person != null)
                {
                    ga = person.gameObject;
                    return ga;
                }
                return null;
            }

            Interactible la = MyGetComponent<Interactible>(ga);

            if (la != null)
            {
                if (la is int_Person)
                {
                    int_Person int_thisPerson = (int_Person)la;
                    if (int_thisPerson.ThisPerson != null)
                    {
                        Person thisPerson = int_thisPerson.ThisPerson;
                        return thisPerson.gameObject;
                    }
                }
            }

            return null;
        }
        public static Quaternion TurnToTarget(Transform baseTransform, Transform target)
        {
            Vector3 direction = target.position - baseTransform.position;

            // Prevent rotation if target is exactly at the same position
            if (direction.sqrMagnitude < 0.0001f)
                return baseTransform.rotation;

            // Get the desired rotation
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            baseTransform.rotation = targetRotation;

            return baseTransform.rotation;
        }

        public static void pissPerson(GameObject personGa, GameObject secondPersonGa = null, bool pissErect = false, float duration = 10f)
        {
            if (personGa == null)
            {
                return;
            }

            Person person = MyGetComponentPerson<Person>(personGa);

            if (person == null)
            {
                return;
            }

            if (person.HasMoveBlocker("pissing"))
            {
                return;
            }

            Person secondPerson = null;

            if (secondPersonGa != null)
            {
                Person secondPerson_ = MyGetComponentPerson<Person>(personGa);

                if (secondPerson_ != null)
                {
                    secondPerson = secondPerson_;
                }
            }

            person.AddMoveBlocker("pissing");

            if (person.CurrentPants != null)
            {
                foreach (Renderer componentsInChild in person.CurrentPants.GetComponentsInChildren<SkinnedMeshRenderer>())
                    componentsInChild.enabled = false;
            }
            if (person.CurrentUnderwearLower != null)
            {
                foreach (Renderer componentsInChild in person.CurrentUnderwearLower.GetComponentsInChildren<SkinnedMeshRenderer>())
                    componentsInChild.enabled = false;
            }

            bool hasPenis = false;

            if (!(person is Girl))
            {
                hasPenis = true;
                if (!person.HasPenis)
                {
                    person.PutPenis();
                }
                person.PenisErect = true;
            }

            if (person is Girl && ((Girl)person).Futa)
            {
                hasPenis = true;
                if (!person.HasPenis)
                {
                    person.PutPenis();
                }
                person.PenisErect = true;
            }

            if (person.HasPenis)
            {
                hasPenis = true;
            }

            float allowedDistance = 0.70f;

            if (hasPenis)
            {
                person.PenisErect = true;
                person.Anim.Play("mast2pp");
                if (!pissErect)
                {
                    person.PenisBones[5].position = person.PenisBones[2].position;
                    person.PenisBones[2].SetParent(person.PenisBones[5]);
                    person.PenisBones[2].localPosition = Vector3.zero;
                    person.PenisBones[2].localEulerAngles = new Vector3(90f, 0.0f, 0.0f);
                    person.PenisBones[5].localEulerAngles = Vector3.zero;
                    person.RightArmIK.enabled = true;
                    person.RightArmIK.Target.SetParent(person.PenisBones[2]);
                    person.RightArmIK.Target.localPosition = new Vector3(0.0151f, 3f / 500f, -0.0111f);
                    person.RightArmIK.Target.localEulerAngles = new Vector3(313.04892f, 215.515991f, 65.49016f);
                    person.RightArmIK.Pole.localPosition = new Vector3(0.425f, 1.315f, -0.445f);
                }
                else
                {
                    allowedDistance = 1.10f;
                }
            }
            else
                person.Anim.Play("Mast2");

            UnityEngine.Object.Instantiate<GameObject>(Main.Instance.PissPrefab, person.SquirtSpots[person.SquirtSpots.Count - 1]);

            if (!person.IsPlayer)
            {
                secondPerson = Main.Instance.Player;
            }

            if (secondPerson != null)
            {
                SaveableBehaviour personBase = (SaveableBehaviour)person;
                SaveableBehaviour secondPersonBase = (SaveableBehaviour)secondPerson;
                personBase.transform.rotation = TurnToTarget(personBase.transform, secondPerson.transform);
                secondPersonBase.transform.rotation = TurnToTarget(secondPersonBase.transform, person.transform);
                float distance = Vector3.Distance(secondPerson.transform.position, person.transform.position);

                secondPerson.Anim.Play("Anim_SquatSit");

                if (secondPerson.IsPlayer)
                {
                    if (distance < allowedDistance)
                    {
                        playerPissedMeState = true;
                    }
                }
            }

            Main.RunInSeconds((Action)(() => stopPissing(person.gameObject, secondPersonGa)), duration);
        }

        public static void stopPissing(GameObject personGa, GameObject secondPersonGa = null)
        {
            if (personGa == null)
            {
                return;
            }

            Person person = MyGetComponentPerson<Person>(personGa);

            if (person == null)
            {
                return;
            }

            Person secondPerson = null;

            if (secondPersonGa != null)
            {
                Person secondPerson_ = MyGetComponentPerson<Person>(personGa);

                if (secondPerson_ != null)
                {
                    secondPerson = secondPerson_;
                }
            }

            if (!person.HasMoveBlocker("pissing"))
            {
                return;
            }

            if (person != null)
            {
                if (secondPerson != null)
                {
                    secondPerson.Anim.Play("GainControl");
                }

                person.Anim.Play("GainControl");
                Main.Instance.Player.Anim.Play("GainControl");

                person.RemoveMoveBlocker("pissing");
                if ((UnityEngine.Object)person.CurrentPants != (UnityEngine.Object)null)
                {
                    foreach (Renderer componentsInChild in person.CurrentPants.GetComponentsInChildren<SkinnedMeshRenderer>())
                        componentsInChild.enabled = true;
                }
                if ((UnityEngine.Object)person.CurrentUnderwearLower != (UnityEngine.Object)null)
                {
                    foreach (Renderer componentsInChild in person.CurrentUnderwearLower.GetComponentsInChildren<SkinnedMeshRenderer>())
                        componentsInChild.enabled = true;
                }
                if (person.HasPenis)
                {
                    person.RightArmIK.enabled = false;
                    person._StartedMastPP = true;
                    person.PenisBones[5].localPosition = Vector3.zero;
                    person.Masturbating = false;
                }
            }
        }
        private void LateUpdate()
        {
            if (!usePissHotKeys)
            {
                return;
            }

            if (Input.GetKeyUp(keyCodePissMode))
            {
                pissfacemode = false;

                if (pissmode)
                {
                    pissmode = false;
                    Main.Instance.GameplayMenu.ShowNotification("pissmode off");
                } else
                {
                    pissmode = true;
                    Main.Instance.GameplayMenu.ShowNotification("pissmode on");
                }
            }

            if (Input.GetKeyUp(keyCodePissFaceMode))
            {
                pissmode = false;

                if (pissfacemode)
                {
                    pissfacemode = false;
                    Main.Instance.GameplayMenu.ShowNotification("pissfacemode off");
                }
                else
                {
                    pissfacemode = true;
                    Main.Instance.GameplayMenu.ShowNotification("pissfacemode on");
                }
            }

            if (Input.GetKeyUp(keyCodePiss))
            {
                pissPerson(Main.Instance.Player.gameObject, getPersonInteract());
            }

            if (Input.GetKeyUp(keyCodeNPCPiss))
            {
                pissPerson(getPersonInteract());
            }

            if (Input.GetKeyUp(keyCodePissFace))
            {
                pissPerson(Main.Instance.Player.gameObject, getPersonInteract(), true);
            }

            if (Input.GetKeyUp(keyCodeNPCPissFace))
            {
                pissPerson(getPersonInteract(), null, true);
            }
        }		
		public static void PatchAllHarmonyMethods()
        {
			if (!enableMe)
            {
                return;
            }

            if (useHarmonyPissMeOnPatch)
            {
                try
                {
                    PatchHarmonyMethodUnity(typeof(WeaponSystem), "Update", "WeaponSystem_Update", true, false);
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex.ToString());
                }
                try
                {
                    PatchHarmonyMethodUnity(typeof(int_Piss), "Interact", "int_Piss_Interact_PissMeOn", true, false);
                }
                catch { }
                try
                {
                    PatchHarmonyMethodUnity(typeof(int_Piss), "StopInteracting", "int_Piss_StopInteracting_PissMeOn", true, false, new Type[] { typeof(Person) });
                }
                catch { }
                try
                {
                    PatchHarmonyMethodUnity(typeof(int_Bathe), "StopInteracting", "int_Bathe_StopInteracting_PissMeOn", false, true);
                }
                catch { }
                try
                {
                    PatchHarmonyMethodUnity(typeof(UI_Gameplay), "SelectInventory", "SelectInventory_PissMeOn", false, true);
                }
                catch { }
            }
        }
        public static void PatchHarmonyMethodUnity(Type originalClass, string originalMethodName, string patchedMethodName, bool usePrefix, bool usePostfix, Type[] parameters = null)
        {
            string uniqueId = "com.wolfitdm.BitchlandExtremeWatersportsBepInEx";
            Type uniqueType = typeof(BitchlandExtremeWatersportsBepInEx);

            // Create a new Harmony instance with a unique ID
            var harmony = new Harmony(uniqueId);

            if (originalClass == null)
            {
                Logger.LogInfo($"GetType originalClass == null");
                return;
            }

            MethodInfo patched = null;

            try
            {
                patched = AccessTools.Method(uniqueType, patchedMethodName);
            }
            catch (Exception ex)
            {
                patched = null;
            }

            if (patched == null)
            {
                Logger.LogInfo($"AccessTool.Method patched {patchedMethodName} == null");
                return;

            }

            // Or apply patches manually
            MethodInfo original = null;

            try
            {
                if (parameters == null)
                {
                    original = AccessTools.Method(originalClass, originalMethodName);
                }
                else
                {
                    original = AccessTools.Method(originalClass, originalMethodName, parameters);
                }
            }
            catch (AmbiguousMatchException ex)
            {
                Type[] nullParameters = new Type[] { };
                try
                {
                    if (patched == null)
                    {
                        parameters = nullParameters;
                    }

                    ParameterInfo[] parameterInfos = patched.GetParameters();

                    if (parameterInfos == null || parameterInfos.Length == 0)
                    {
                        parameters = nullParameters;
                    }

                    List<Type> parametersN = new List<Type>();

                    for (int i = 0; i < parameterInfos.Length; i++)
                    {
                        ParameterInfo parameterInfo = parameterInfos[i];

                        if (parameterInfo == null)
                        {
                            continue;
                        }

                        if (parameterInfo.Name == null)
                        {
                            continue;
                        }

                        if (parameterInfo.Name.StartsWith("__"))
                        {
                            continue;
                        }

                        Type type = parameterInfos[i].ParameterType;

                        if (type == null)
                        {
                            continue;
                        }

                        parametersN.Add(type);
                    }

                    parameters = parametersN.ToArray();
                }
                catch (Exception ex2)
                {
                    parameters = nullParameters;
                }

                try
                {
                    original = AccessTools.Method(originalClass, originalMethodName, parameters);
                }
                catch (Exception ex2)
                {
                    original = null;
                }
            }
            catch (Exception ex)
            {
                original = null;
            }

            if (original == null)
            {
                Logger.LogInfo($"AccessTool.Method original {originalMethodName} == null");
                return;
            }

            HarmonyMethod patchedMethod = new HarmonyMethod(patched);
            var prefixMethod = usePrefix ? patchedMethod : null;
            var postfixMethod = usePostfix ? patchedMethod : null;

            ParameterInfo[] parameterInfosOriginal = original.GetParameters();
            ParameterInfo[] parameterInfosPatched = patched.GetParameters();

            List<ParameterInfo> parametersOriginal = new List<ParameterInfo>();
            List<ParameterInfo> parametersPatched = new List<ParameterInfo>();

            if (parameterInfosPatched != null)
            {
                for (int i = 0; i < parameterInfosPatched.Length; i++)
                {
                    if (parameterInfosPatched[i].Name.StartsWith("__"))
                    {
                        continue;
                    }

                    parametersPatched.Add(parameterInfosPatched[i]);
                }

                parameterInfosPatched = parametersPatched.ToArray();
            }

            if (parameterInfosOriginal != null)
            {
                for (int i = 0; i < parameterInfosOriginal.Length; i++)
                {
                    parametersOriginal.Add(parameterInfosOriginal[i]);
                }

                parameterInfosOriginal = parametersOriginal.ToArray();
            }

            if (parameterInfosPatched != null && parameterInfosOriginal != null)
            {
                if (parameterInfosOriginal.Length != parameterInfosPatched.Length)
                {
                    Logger.LogError($"[CRITICAL] Patched Method Parameters have Changed, patchedMethodName: {patchedMethodName}, originalMethodName {originalMethodName}");
                }
            }

            harmony.Patch(original,
                prefix: prefixMethod,
                postfix: postfixMethod);
        }
        public static bool int_Piss_Interact_PissMeOn(Person person, object __instance)
        {
            if (person.IsPlayer)
            {
                return true;
            }

            float distance = Vector3.Distance(Main.Instance.Player.transform.position, person.transform.position);

            if (distance < 0.70)
            {
                if (animatorHasAnimClip(Main.Instance.Player.Anim, "Anim_SquatSit") || animatorHasAnimClip(Main.Instance.Player.Anim, "urinal2idle"))
                {
                    playerPissedMe.Add(person.gameObject);
                    playerPissedMeState = true;
                }
            }

            return true;
        }
        public static bool int_Piss_StopInteracting_PissMeOn(object __instance, Person person)
        {
            if (person.IsPlayer)
            {
                return true;
            }

            if (playerPissedMe.Contains(person.gameObject))
            {
                playerPissedMe.Remove(person.gameObject);
            }

            return true;
        }
        public static void int_Bathe_StopInteracting_PissMeOn(object __instance)
        {
            int_Bathe _this = (int_Bathe)__instance;

            if (_this == null)
            {
                return;
            }

            Person person = _this.InteractingPerson;

            if (person == null)
            {
                return;
            }

            if (!person.IsPlayer)
            {
                return;
            }

            playerPissedMeState = false;
        }
        public static void SelectInventory_PissMeOn(object __instance)
        {
            if (__instance == null)
            {
                return;
            }

            UI_Gameplay _this = (UI_Gameplay)__instance;

            if (_this == null)
            {
                return;
            }

            string pissState = "Piss wet (-15 Sexy)";

            if (_this.StatesEntries == null)
            {
                return;
            }

            int stateEntriesLength = _this.StatesEntries.Count;

            for (int i = 0; i < stateEntriesLength; i++)
            {
                GameObject gameObjectX = _this.StatesEntries[i];

                if (gameObjectX == null)
                {
                    continue;
                }

                if (gameObjectX.transform == null)
                {
                    continue;
                }

                Transform textFind = gameObjectX.transform.Find("text");

                if (textFind == null)
                {
                    continue;
                }

                UnityEngine.UI.Text textComponent = textFind.GetComponent<UnityEngine.UI.Text>();

                if (textComponent == null)
                {
                    continue;
                }

                string text = textComponent.text;

                if (text == null)
                {
                    continue;
                }

                if (text == pissState)
                {
                    playerPissedMeState = true;
                    return;
                }
            }

            if (!playerPissedMeState)
            {
                return;
            }

            GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(_this.StatesEntry, _this.StatesEntry.transform.parent);
            gameObject.transform.Find("text").GetComponent<UnityEngine.UI.Text>().text = pissState;
            gameObject.SetActive(true);
            _this.StatesEntries.Add(gameObject);
        }
        public static bool WeaponSystem_Update(object __instance)
        {
            if (!enableMe)
            {
                return true;
            }

            if (!useHarmonyPissMeOnPatch)
            {
                return true;
            }

            if (!pissmode && !pissfacemode)
            {
                return true;
            }

            WeaponSystem _this = (WeaponSystem)__instance;

			try
            {
                RaycastHit hitInfo;
                if (Physics.Raycast(_this.transform.position, _this.transform.TransformDirection(Vector3.forward), out hitInfo, _this.RayDistance, (int)_this.PromptLayers))
                {
                    Interactible[] obj__ = hitInfo.transform.GetComponents<Interactible>();
                    Interactible[] obj2__ = hitInfo.transform.root.GetComponents<Interactible>();

                    if (obj__ != null)
                    {
                        for (int i = 0; i < obj__.Length; i++)
                        {
                            Interactible obj_ = obj__[i];

                            if (obj_ == null)
                            {
                                continue;
                            }

                            if (!(obj_ is int_Person))
                            {
                                continue;
                            }

                            int_Person obj = (int_Person)obj_;

                            if (obj != null)
                            {
                                Person person = obj.ThisPerson;

                                if (person != null)
                                {
                                    if (pissmode || pissfacemode)
                                    {
                                        if (obj_ is int_Person)
                                        {
                                            bool pissErect = pissfacemode;
                                            int_Person objP = (int_Person)obj_;
                                            Person objPerson = objP.ThisPerson;
                                            pissPerson(objPerson.gameObject, null, pissErect, pissDuration);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    if (obj2__ != null)
                    {
                        for (int i = 0; i < obj2__.Length; i++)
                        {
                            Interactible obj2_ = obj2__[i];

                            if (obj2_ == null)
                            {
                                continue;
                            }

                            if (!(obj2_ is int_Person))
                            {
                                continue;
                            }

                            int_Person obj2 = (int_Person)obj2_;

                            if (obj2 != null)
                            {
                                Person person = obj2.ThisPerson;

                                if (person != null)
                                {
                                    if (pissmode || pissfacemode)
                                    {
                                        if (obj2_ is int_Person)
                                        {
                                            bool pissErect = pissfacemode;
                                            int_Person objP = (int_Person)obj2_;
                                            Person objPerson = objP.ThisPerson;
                                            pissPerson(objPerson.gameObject, null, pissErect, pissDuration);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return true;
        }
    }
}