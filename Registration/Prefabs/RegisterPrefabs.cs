using CraterGeneratorsMod.Data;
using CraterGeneratorsMod.Extensions;
using CraterGeneratorsMod.MaterialModifiers;
using CraterGeneratorsMod.Mono;
using CraterGeneratorsMod.Mono.Util;
using CraterGeneratorsMod.Mono.VFX;
using CraterGeneratorsMod.PrefabFiles;
using Nautilus.Assets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Utility;
using Nautilus.Utility.MaterialModifiers;
using System;
using UnityEngine;

namespace CraterGeneratorsMod.Registration.Prefabs
{
    public static class RegisterPrefabs
    {
        public static void RegisterAllPrefabs()
        {
            RegisterCustomPazvatiiCubesGlobal();
            RegisterCustomPazvatiiCubesVeryFar();
            RegisterCustomASLPrefabs();
            RegisterCustomPrefabsNewOhShitHereWeGoAgain();
            RegisterCustomPosters();
            RegisterCustomPrefabsNew2();
            RegisterIndustrialMetalBuildings();
            RegisterCustomKillerFeatures();
            RegisterCustomPrefabsNew();
            RegisterNewLights();
            RegisterPrefabsGLOBAL();
            RegisterPrefabsVERYFAR();
            RegisterCustomPlatformsVeryFar();
            RegisterCustomPlatformsGlobal();
            RegisterCustomBlocksGlobal();
            RegisterCustomBlocksVeryFar();
            RegisterTentacles();
            RegisterCustomPrefabs1();
            RegisterCustomPrefabs2();
            RegisterVannilaVFXGLOBAL();
            RegisterVannilaVFXVERYFAR();
            RegisterPrefabssss();
            RegisterKalliesPropsGVF();
        }

        #region SO MUCH PREFABS
        private static void RegisterKalliesPropsGVF()
        {
            CustomPrefab SCLRock1VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRock1-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplateVF = new CloneTemplate(SCLRock1VF.Info, "Kallies_SingleCellGround");
            CloneTemplate cloneTemplate1VF = cloneTemplateVF;
            cloneTemplate1VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate1VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRock1VF.SetGameObject(cloneTemplateVF);
            SCLRock1VF.Register();

            CustomPrefab SCLBlob1VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobFlat-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate2VF = new CloneTemplate(SCLBlob1VF.Info, "Kallies_SingleCell_Blob_Flat");
            CloneTemplate cloneTemplate3VF = cloneTemplate2VF;
            cloneTemplate3VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate3VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLBlob1VF.SetGameObject(cloneTemplate2VF);
            SCLBlob1VF.Register();

            CustomPrefab SCLBlob2VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobOblong-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate4VF = new CloneTemplate(SCLBlob2VF.Info, "Kallies_SingleCell_Blob_Oblong");
            CloneTemplate cloneTemplate5VF = cloneTemplate4VF;
            cloneTemplate5VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate5VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLBlob2VF.SetGameObject(cloneTemplate4VF);
            SCLBlob2VF.Register();

            CustomPrefab SCLBlob3VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobRound-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate6VF = new CloneTemplate(SCLBlob3VF.Info, "Kallies_SingleCell_Blob_Round");
            CloneTemplate cloneTemplate7VF = cloneTemplate6VF;
            cloneTemplate7VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate7VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLBlob3VF.SetGameObject(cloneTemplate6VF);
            SCLBlob3VF.Register();

            CustomPrefab SCLBlob4VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobTetrahedron-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate8VF = new CloneTemplate(SCLBlob4VF.Info, "Kallies_SingleCell_Blob_Tetrahedron");
            CloneTemplate cloneTemplate9VF = cloneTemplate8VF;
            cloneTemplate9VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate9VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLBlob4VF.SetGameObject(cloneTemplate8VF);
            SCLBlob4VF.Register();

            CustomPrefab SCLTentacle1VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesTentacle1-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate10VF = new CloneTemplate(SCLTentacle1VF.Info, "Kallies_SingleCell_Tentacle_1");
            CloneTemplate cloneTemplate11VF = cloneTemplate10VF;
            cloneTemplate11VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate11VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLTentacle1VF.SetGameObject(cloneTemplate10VF);
            SCLTentacle1VF.Register();

            CustomPrefab SCLTentacle2VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesTentacle2-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate12VF = new CloneTemplate(SCLTentacle2VF.Info, "Kallies_SingleCell_Tentacle_2");
            CloneTemplate cloneTemplate13VF = cloneTemplate12VF;
            cloneTemplate13VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate13VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLTentacle2VF.SetGameObject(cloneTemplate12VF);
            SCLTentacle2VF.Register();

            CustomPrefab SCLRib1VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib1-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate14VF = new CloneTemplate(SCLRib1VF.Info, "Kallies_SingleCellRib_01");
            CloneTemplate cloneTemplate15VF = cloneTemplate14VF;
            cloneTemplate15VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate15VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRib1VF.SetGameObject(cloneTemplate14VF);
            SCLRib1VF.Register();

            CustomPrefab SCLRib2VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib2-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate16VF = new CloneTemplate(SCLRib2VF.Info, "Kallies_SingleCellRib_02");
            CloneTemplate cloneTemplate17VF = cloneTemplate16VF;
            cloneTemplate17VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate17VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRib2VF.SetGameObject(cloneTemplate16VF);
            SCLRib2VF.Register();

            CustomPrefab SCLRib3VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib3-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate18VF = new CloneTemplate(SCLRib3VF.Info, "Kallies_SingleCellRib_03");
            CloneTemplate cloneTemplate19VF = cloneTemplate18VF;
            cloneTemplate19VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate19VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRib3VF.SetGameObject(cloneTemplate18VF);
            SCLRib3VF.Register();

            CustomPrefab SCLRib4VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib4-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate20VF = new CloneTemplate(SCLRib4VF.Info, "Kallies_SingleCellRib_04");
            CloneTemplate cloneTemplate21VF = cloneTemplate20VF;
            cloneTemplate21VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate21VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRib4VF.SetGameObject(cloneTemplate20VF);
            SCLRib4VF.Register();

            CustomPrefab SCLRock2VF = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRock-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate22VF = new CloneTemplate(SCLRock2VF.Info, "Kallies_SingleCellGround");
            CloneTemplate cloneTemplate23VF = cloneTemplate22VF;
            cloneTemplate23VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate23VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
            }));
            SCLRock2VF.SetGameObject(cloneTemplate22VF);
            SCLRock2VF.Register();




            CustomPrefab SCLRock1G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRock1-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplateG = new CloneTemplate(SCLRock1G.Info, "Kallies_SingleCellGround");
            CloneTemplate cloneTemplate1G = cloneTemplateG;
            cloneTemplate1G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate1G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRock1G.SetGameObject(cloneTemplateG);
            SCLRock1G.Register();

            CustomPrefab SCLBlob1G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobFlat-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate2G = new CloneTemplate(SCLBlob1G.Info, "Kallies_SingleCell_Blob_Flat");
            CloneTemplate cloneTemplate3G = cloneTemplate2G;
            cloneTemplate3G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate3G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLBlob1G.SetGameObject(cloneTemplate2G);
            SCLBlob1G.Register();

            CustomPrefab SCLBlob2G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobOblong-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate4G = new CloneTemplate(SCLBlob2G.Info, "Kallies_SingleCell_Blob_Oblong");
            CloneTemplate cloneTemplate5G = cloneTemplate4G;
            cloneTemplate5G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate5G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLBlob2G.SetGameObject(cloneTemplate4G);
            SCLBlob2G.Register();

            CustomPrefab SCLBlob3G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobRound-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate6G = new CloneTemplate(SCLBlob3G.Info, "Kallies_SingleCell_Blob_Round");
            CloneTemplate cloneTemplate7G = cloneTemplate6G;
            cloneTemplate7G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate7G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLBlob3G.SetGameObject(cloneTemplate6G);
            SCLBlob3G.Register();

            CustomPrefab SCLBlob4G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesBlobTetrahedron-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate8G = new CloneTemplate(SCLBlob4G.Info, "Kallies_SingleCell_Blob_Tetrahedron");
            CloneTemplate cloneTemplate9G = cloneTemplate8G;
            cloneTemplate9G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate9G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLBlob4G.SetGameObject(cloneTemplate8G);
            SCLBlob4G.Register();

            CustomPrefab SCLTentacle1G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesTentacle1-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate10G = new CloneTemplate(SCLTentacle1G.Info, "Kallies_SingleCell_Tentacle_1");
            CloneTemplate cloneTemplate11G = cloneTemplate10G;
            cloneTemplate11G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate11G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLTentacle1G.SetGameObject(cloneTemplate10G);
            SCLTentacle1G.Register();

            CustomPrefab SCLTentacle2G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesTentacle2-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate12G = new CloneTemplate(SCLTentacle2G.Info, "Kallies_SingleCell_Tentacle_2");
            CloneTemplate cloneTemplate13G = cloneTemplate12G;
            cloneTemplate13G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate13G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLTentacle2G.SetGameObject(cloneTemplate12G);
            SCLTentacle2G.Register();

            CustomPrefab SCLRib1G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib1-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate14G = new CloneTemplate(SCLRib1G.Info, "Kallies_SingleCellRib_01");
            CloneTemplate cloneTemplate15G = cloneTemplate14G;
            cloneTemplate15G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate15G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRib1G.SetGameObject(cloneTemplate14G);
            SCLRib1G.Register();

            CustomPrefab SCLRib2G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib2-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate16G = new CloneTemplate(SCLRib2G.Info, "Kallies_SingleCellRib_02");
            CloneTemplate cloneTemplate17G = cloneTemplate16G;
            cloneTemplate17G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate17G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRib2G.SetGameObject(cloneTemplate16G);
            SCLRib2G.Register();

            CustomPrefab SCLRib3G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib3-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate18G = new CloneTemplate(SCLRib3G.Info, "Kallies_SingleCellRib_03");
            CloneTemplate cloneTemplate19G = cloneTemplate18G;
            cloneTemplate19G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate19G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRib3G.SetGameObject(cloneTemplate18G);
            SCLRib3G.Register();

            CustomPrefab SCLRib4G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRib4-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate20G = new CloneTemplate(SCLRib4G.Info, "Kallies_SingleCellRib_04");
            CloneTemplate cloneTemplate21G = cloneTemplate20G;
            cloneTemplate21G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate21G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRib4G.SetGameObject(cloneTemplate20G);
            SCLRib4G.Register();

            CustomPrefab SCLRock2G = new CustomPrefab(PrefabInfo.WithTechType("SCLKalliesRock-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.SCL));
            CloneTemplate cloneTemplate22G = new CloneTemplate(SCLRock2G.Info, "Kallies_SingleCellGround");
            CloneTemplate cloneTemplate23G = cloneTemplate22G;
            cloneTemplate23G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate23G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            SCLRock2G.SetGameObject(cloneTemplate22G);
            SCLRock2G.Register();

            CustomPrefab pWarperPlatG = new CustomPrefab(PrefabInfo.WithTechType("KalliesPrecursorWarperPlatform-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            CloneTemplate cloneTemplate24G = new CloneTemplate(pWarperPlatG.Info, "Kallies_PrecursorWarperFactoryBase");
            CloneTemplate cloneTemplate25G = cloneTemplate24G;
            cloneTemplate25G.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate25G.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
                var boxC = go.GetComponentInChildren<BoxCollider>();
            }));
            pWarperPlatG.SetGameObject(cloneTemplate24G);
            pWarperPlatG.Register();

            CustomPrefab pWarperPlatVF = new CustomPrefab(PrefabInfo.WithTechType("KalliesPrecursorWarperPlatform-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
            CloneTemplate cloneTemplate24VF = new CloneTemplate(pWarperPlatVF.Info, "Kallies_PrecursorWarperFactoryBase");
            CloneTemplate cloneTemplate25VF = cloneTemplate24VF;
            cloneTemplate25VF.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate25VF.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
                var boxC = go.GetComponentInChildren<BoxCollider>();
            }));
            pWarperPlatVF.SetGameObject(cloneTemplate24VF);
            pWarperPlatVF.Register();
        }
        private static void RegisterPrefabssss()
        {
            string[] prefabsVF = { "AllHousesUSSR", "LargeHouse2", "Kolizey", "LargeHouse3", "LargeHouse4", "LargeHouse5", "Perekrestok", "ShoppingCentre", "Warehouse",
                "LargeHouse6", "LargeHouse7", "Pyaterochka", "LargeHouse8", "LargeHouse9", "LargeHouse10", "LargeHouse11", "LargeHouse12", "Theatre",
                "SnowMountain", "GeneratorsCable1", "OilRig", "OilRigFoundation1", "OilRigFoundation2", "CellArray", "CellArrays", "CNPPCrane", "DestroyedBuildingGray" };
            foreach (var name in prefabsVF)
            {
                CustomPrefab cpVF = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpVF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpVF.Info.ClassID, cpVF.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
                    }
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 320f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpVF.Register();
            }
            string[] prefabsF = { "MediumHouse1", "MediumHouse2", "MediumHouse3", "MediumHouse4", "MediumHouse5", "MediumHouse6",
                "MediumHouse7", "MediumHouse7.5", "MediumHouse8", "MediumHouse9", "MediumHouse10.5", "MediumHouse10", "MediumHouse11", "HL2House1", "HL2House2", "HL2House3" };
            foreach (var name in prefabsF)
            {
                CustomPrefab cpF = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpF.Info.ClassID, cpF.Info.TechType, LargeWorldEntity.CellLevel.Far);
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 320f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpF.Register();
            }
            string[] prefabsL = { "LimanskHouse1", "LimanskHouse2", "LimanskHouse3", "SmallHouse", "LimanskHouse4", "LimanskHouse5", "LimanskHouse6",
                "OilTranker", "LimanskHouseInsides2", "LimanskHouseInsides1" };
            foreach (var name in prefabsL)
            {
                CustomPrefab cpL = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpL.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpL.Info.ClassID, cpL.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 320f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpL.Register();
            }
            string[] prefabsDSF = { "ReactorCave", "USSRMonument" };
            foreach (var name in prefabsDSF)
            {
                CustomPrefab cpDSF = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpDSF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpDSF.Info.ClassID, cpDSF.Info.TechType, LargeWorldEntity.CellLevel.Far);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
                    }
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 360f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
                    return gameObject;
                });
                cpDSF.Register();
            }
            string[] prefabsDSM = { "Budka1", "Budka2DSMODIFIER", "OvergrownBricksDSMODIFIER" };
            foreach (var name in prefabsDSM)
            {
                CustomPrefab cpDSM = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpDSM.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpDSM.Info.ClassID, cpDSM.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 220f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
                    return gameObject;
                });
                cpDSM.Register();
            }
            string[] prefabsDSN = { "Fabric—over1", "Fabric—over2", "Fabric—over3", "Fabric—over4", "Fabric—over5", "Fabric—over6", "Fabric—over7" };
            foreach (var name in prefabsDSN)
            {
                CustomPrefab cpDSN = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpDSN.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpDSN.Info.ClassID, cpDSN.Info.TechType, LargeWorldEntity.CellLevel.Near);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.coral;
                    }
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
                    return gameObject;
                });
                cpDSN.Register();
            }
            string[] prefabsN = { "SheetMetal", "WoodPart", "OilBarrel", "WatterBarrel", "WineBarrel", "Brick", "CementBrick", "Crate",
                "MetalCrate", "MetalCrate2", "WoodCrate", "WoodCrate2", "Dumpster", "JerryCan", "BlueLocker", "OrangeLocker", "MetalPipe", "MetalPipePile", "WavesMetalSheet",
                "Pallet", "PileDebris", "PileTrash", "Plank", "PlankWide", "MiniRock", "Spool", "Tire", "Tires", "TransformerBox", "TrashCanIndustrial", "TrashContainer", "OfficeChair", "OfficeMetalLocker",
                "OfficeWoodTable", "BricksPack", "CementBricksPack", "Metalcelling" };
            foreach (var name in prefabsN)
            {
                CustomPrefab cpN = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpN.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpN.Info.ClassID, cpN.Info.TechType, LargeWorldEntity.CellLevel.Near);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpN.Register();
            }
            string[] prefabsM = { "Dengi", "kiosk", "HL2Car1", "HL2Car2", "HL2Car3", "HL2Car4", "HL2Car5", "HL2Car6", "CargoContainer", "ConcretePipe", "ConcretePipePile",
                "PortableGenerator", "GeneratorUnit", "PropaneTank", "PileOfGravel", "ClawOfDeath" };
            foreach (var name in prefabsM)
            {
                CustomPrefab cpM = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.NewVeryFar));
                cpM.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpM.Info.ClassID, cpM.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
                    }
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpM.Register();
            }
            string[] prefabsG = { "SheetMetal", "OilRig" };
            foreach (var name in prefabsG)
            {
                CustomPrefab cpG = new CustomPrefab(PrefabInfo.WithTechType(name + "-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.NewGlobal));
                cpG.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpG.Info.ClassID, cpG.Info.TechType, LargeWorldEntity.CellLevel.Global);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
                    }
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpG.Register();
            }
            string[] prefabsGLF = { "Barrier", "AllHousesUSSR","ShoppingCentre", "Pyaterochka", "Theatre", "SnowMountain", "Kolizey",
                "GeneratorsCable1", "OilRigFoundation1", "OilRigFoundation2", "CellArray", "CellArrays", "CNPPCrane", "DestroyedBuildingGray" };
            foreach (var name in prefabsGLF)
            {
                CustomPrefab cpGLF = new CustomPrefab(PrefabInfo.WithTechType(name + "-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.NewGlobal));
                cpGLF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpGLF.Info.ClassID, cpGLF.Info.TechType, LargeWorldEntity.CellLevel.Global);
                    var colliders = gameObject.GetComponentsInChildren<Collider>();
                    foreach (var collider in colliders)
                    {
                        collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
                    }
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 2200f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpGLF.Register();
            }
            string[] prefabsGLC = { "LargeHouse1", "LimanskHouse1", "LimanskHouse2",
                "LimanskHouse3", "LargeHouse2", "MediumHouse1", "MediumHouse2", "MediumHouse3", "LargeHouse3", "MediumHouse4", "LargeHouse4", "LargeHouse5", "SmallHouse", "MediumHouse5", "MediumHouse6",
                "LimanskHouse4", "Warehouse", "LimanskHouse5", "LimanskHouse6", "MediumHouse7", "MediumHouse7.5", "MediumHouse8", "MediumHouse9", "MediumHouse10.5", "MediumHouse10",
                "MediumHouse11", "LargeHouse6", "LargeHouse7", "LargeHouse8", "LargeHouse9", "LargeHouse10", "LargeHouse11", "LargeHouse12", "HL2House1", "HL2House2",
                "HL2House3", "OilTranker" };
            foreach (var name in prefabsGLC)
            {
                CustomPrefab cpGLC = new CustomPrefab(PrefabInfo.WithTechType(name + "-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.NewGlobal));
                cpGLC.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpGLC.Info.ClassID, cpGLC.Info.TechType, LargeWorldEntity.CellLevel.Global);
                    var lod = gameObject.AddComponent<LoadWhenGetCloser>();
                    lod.renderDistance = 600f;
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpGLC.Register();
            }

            new SarcophagusRadiation("RadiationTrigger100", 100f, 0.5f, LargeWorldEntity.CellLevel.VeryFar, "RadiationTrigger100").Register();
            new SarcophagusRadiation("RadiationTrigger150", 150f, 0.5f, LargeWorldEntity.CellLevel.VeryFar, "RadiationTrigger150").Register();
            new SarcophagusRadiation("RadiationTrigger50", 50f, 0.5f, LargeWorldEntity.CellLevel.Far, "RadiationTrigger50").Register();
            new SarcophagusRadiation("RadiationTrigger300", 300f, 0.5f, LargeWorldEntity.CellLevel.VeryFar, "RadiationTrigger300").Register();
            new SarcophagusRadiation("RadiationTrigger600", 600f, 0.5f, LargeWorldEntity.CellLevel.VeryFar, "RadiationTrigger600").Register();
            new DeadlyRadiation("DeadlyRadiationTrigger20", 20f, 1f, LargeWorldEntity.CellLevel.Near).Register();
            new DeadlyRadiation("DeadlyRadiationTrigger50", 50f, 1f, LargeWorldEntity.CellLevel.Far).Register();
            new DeadlyRadiation("DeadlyRadiationTrigger100", 100f, 1f, LargeWorldEntity.CellLevel.VeryFar).Register();


            string[] corpses = { "Corpse1", "Corpse2", "Corpse3" };
            foreach (var nameC in corpses)
            {
                CustomPrefab crpG = new CustomPrefab(PrefabInfo.WithTechType(nameC , false, null).WithFolderPath(CgmPrefabFolders.PeopleStaff));
                crpG.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(nameC));
                    PrefabUtils.AddBasicComponents(gameObject, crpG.Info.ClassID, crpG.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
                    return gameObject;
                });
                crpG.Register();
            }
        }
        private static void RegisterCustomPazvatiiCubesGlobal()
        {
            string[] prefabsG = { "CubeDeseny", "Rug", "CubeBrokenMonitorSceen", "CubeSoftWall", "Carton3", "Carton2", "Carton1", "CubeSmoothMetal3", "CubeSmoothMetal2", "CubeSmoothMetal1",
            "CubeSciFiLamp", "CubeOutlineMap", "CubeWhiteBricks", "CubeRoof", "Lockers", "CubeLinesWood", "GrassBlock2", "CubeMotherboard", "CubeGrayMetal", "CubeFlakeMetal",
            "CubeRustyMetal3", "CubeOldYellow", "CubeRustyMetal2", "CubeRustyMetal1", "MemoryBlock2", "MemoryBlock1", "CubeScifiLittice2", "CubeScifiLittice1", "Chain2", "Chain1",
            "CubeWindow", "CubeMetalSheat", "AlterraLogo", "CubeBrokenGlass", "CubeLightingGlass(TRANSPARENT)", "Parking", "CubeLittice", "CubeLightingGlass(CUTOUT)" };
            foreach (var name in prefabsG)
            {
                CustomPrefab cpG = new CustomPrefab(PrefabInfo.WithTechType(name + "-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Cubes));
                cpG.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpG.Info.ClassID, cpG.Info.TechType, LargeWorldEntity.CellLevel.Global);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpG.Register();
            }
    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("CNPPWallsCube1-GLOBAL", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeCNPPWalls"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab21.Info.ClassID, customPrefab21.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("CNPPWallsCube2-GLOBAL", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeCNPPWalls2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab24.Info.ClassID, customPrefab24.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab60 = new CustomPrefab(PrefabInfo.WithTechType("CubeIdkWtfIsThat-GLOBAL", false, null));
    customPrefab60.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeIdkwtfisthat"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab60.Info.ClassID, customPrefab60.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab60.Register();
}
        private static void RegisterCustomPazvatiiCubesVeryFar()
        {
            string[] prefabsVFM = { "CubeDeseny", "Rug", "CubeBrokenMonitorSceen", "Level0", "Level1", "Level2", "Level3", "CubeSoftWall", "Carton3", "Carton2", "Carton1", "CubeSciFiLamp", "CubeOutlineMap",
            "Lockers", "GrassBlock2", "CubeFlakeMetal", "MemoryBlock2", "MemoryBlock1", "CubeScifiLittice2", "CubeScifiLittice1", "CubeWindow", "CubeMetalSheat", "CubeBrokenGlass", "CubeIdkwtfisthat",
            "CubeLightingGlass(TRANSPARENT)", "CubeLittice", "CubeLightingGlass(CUTOUT)" };
            foreach (var name in prefabsVFM)
            {
                CustomPrefab cpVF1 = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Cubes));
                cpVF1.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpVF1.Info.ClassID, cpVF1.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpVF1.Register();
            }

            string[] prefabsVFN = { "ElevatorSign", "CubeInvisibleKeyboard", "CubeWarningSign", "ScienceMagazine", "Pizza", "AlterraRulesSign", "CubeEmergencyProtocolSign", "ExitSign", "EntrySign",
            "PoweredFloorSign", "PoweredWallSign", "Flag3", "Flag2", "Flag1", "SeamothSign", "PrawnSign", "CubePrawnWarning", "CyclopsSign", "WrongPlace", "AndersSign", "Chain2", "Chain1",
            "AlterraLogo", "CubeEastCorridor", "Parking" };
            foreach (var name in prefabsVFN)
            {
                CustomPrefab cpVF2 = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Cubes));
                cpVF2.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpVF2.Info.ClassID, cpVF2.Info.TechType, LargeWorldEntity.CellLevel.Near);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpVF2.Register();
            }

            string[] prefabsVFF = { "CubeSmoothMetal3", "CubeSmoothMetal2", "CubeSmoothMetal1", "CubeWhiteBricks", "CubeRoof", "CubeLinesWood", "CubeGrayMetal", "CubeRustyMetal3", "CubeRustyMetal2",
            "CubeRustyMetal1", "CubeOldYellow" };
            foreach (var name in prefabsVFF)
            {
                CustomPrefab cpVF3 = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Cubes));
                cpVF3.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, cpVF3.Info.ClassID, cpVF3.Info.TechType, LargeWorldEntity.CellLevel.Far);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                cpVF3.Register();
            }

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("CNPPWallsCube1-VERYFAR", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeCNPPWalls"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab21.Info.ClassID, customPrefab21.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("UpdatedCNPPFUCKINGAGAIN3-GLOBAL", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab22.Info.ClassID, customPrefab22.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("UpdatedCNPPFUCKINGAGAIN3-VERYFAR", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab23.Info.ClassID, customPrefab23.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("CNPPWallsCube2-VERYFAR", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeCNPPWalls2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab24.Info.ClassID, customPrefab24.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("CubeMotherboard-VERYFAR", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CubeMotherboard"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab29.Info.ClassID, customPrefab29.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab29.Register();
}
        private static void RegisterCustomASLPrefabs()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("ArmInterior", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ArmInterior"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("ArmInterior2", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ArmInterior2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab0 = new CustomPrefab(PrefabInfo.WithTechType("BedRoomOld", false, null));
    customPrefab0.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BedRoomOld"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab0.Register();

    CustomPrefab customPrefab06 = new CustomPrefab(PrefabInfo.WithTechType("BetaCitadel-VERYFAR", false, null));
    customPrefab06.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Betacitadeltoy"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab06.Info.ClassID, customPrefab06.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab06.Register();
    CustomPrefab customPrefab07 = new CustomPrefab(PrefabInfo.WithTechType("BetaCitadel-GLOBAL", false, null));
    customPrefab07.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Betacitadeltoy"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab07.Info.ClassID, customPrefab07.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab07.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Blood", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("BrokenGladosPillar", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BrokenGladosPillar"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("CellingDamaged", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Cellingdamaged"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab4.Info.ClassID, customPrefab4.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab4.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("BrokenTurret", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BrokenTurret"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("CellingDebris", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Cellingdebris"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("ChamberDebris1-VERYFAR", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ChamberDebris1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("ChamberDebris1-GLOBAL", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ChamberDebris1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("ChamberDebris2-GLOBAL", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ChamberDebris2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("ChamberDebris2-VERYFAR", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ChamberDebris2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("CompanionCube", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CompanionCube"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("Workstation", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Workstation"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("Wheatley", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wheatley"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("WheatleyDisks", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WheatleyDisks"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("Wallpart12-VERYFAR", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart12"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("Wallpart12-GLOBAL", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart12"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("WallHole", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallhole"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("WallClock", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallclock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("Vines5", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Vines5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("UpdatedArm", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Updatedarm"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("TurretSkeleton", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Turretskeleton"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("Turret", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Turret"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("Tubes-VERYFAR", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tubes"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("Tubes-GLOBAL", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tubes"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("Tube2-GLOBAL", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tube2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("Tube2-VERYFAR", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tube2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("Tube1-VERYFAR", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tube1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab28.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("Tube1-GLOBAL", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tube1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("Trash2", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Trash2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();

    CustomPrefab customPrefab31 = new CustomPrefab(PrefabInfo.WithTechType("Trash", false, null));
    customPrefab31.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Trash"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab31.Register();

    CustomPrefab customPrefab32 = new CustomPrefab(PrefabInfo.WithTechType("ToxicLiquid-GLOBAL", false, null));
    customPrefab32.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ToxicLiquid"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab32.Register();

    CustomPrefab customPrefab33 = new CustomPrefab(PrefabInfo.WithTechType("ToxicLiquid-VERYFAR", false, null));
    customPrefab33.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ToxicLiquid"));
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab33.Register();

    CustomPrefab customPrefab34 = new CustomPrefab(PrefabInfo.WithTechType("SystemArm", false, null));
    customPrefab34.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Systemarm"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab34.Register();

    CustomPrefab customPrefab35 = new CustomPrefab(PrefabInfo.WithTechType("StairsDestroyed", false, null));
    customPrefab35.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("StairsDestroyed"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab35.Register();

    CustomPrefab customPrefab36 = new CustomPrefab(PrefabInfo.WithTechType("Stairs", false, null));
    customPrefab36.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Stairs1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab36.Register();

    CustomPrefab customPrefab37 = new CustomPrefab(PrefabInfo.WithTechType("GLaDOSStairs", false, null));
    customPrefab37.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Stairs"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab37.Register();

    CustomPrefab customPrefab38 = new CustomPrefab(PrefabInfo.WithTechType("SpherePillar-VERYFAR", false, null));
    customPrefab38.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SpherePillar"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab38.Register();

    CustomPrefab customPrefab39 = new CustomPrefab(PrefabInfo.WithTechType("SpaceCore", false, null));
    customPrefab39.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SpaceCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab39.Register();

    CustomPrefab customPrefab40 = new CustomPrefab(PrefabInfo.WithTechType("SmallCabinet", false, null));
    customPrefab40.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Smallcabinet"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.wood;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab40.Register();

    CustomPrefab customPrefab41 = new CustomPrefab(PrefabInfo.WithTechType("Shields", false, null));
    customPrefab41.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Shields"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab41.Register();

    CustomPrefab customPrefab42 = new CustomPrefab(PrefabInfo.WithTechType("Server2", false, null));
    customPrefab42.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Server2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab42.Register();

    CustomPrefab customPrefab43 = new CustomPrefab(PrefabInfo.WithTechType("Server1", false, null));
    customPrefab43.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Server1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab43.Register();

    CustomPrefab customPrefab44 = new CustomPrefab(PrefabInfo.WithTechType("SecurityHelpCore", false, null));
    customPrefab44.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SecurityHelpCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab44.Register();

    CustomPrefab customPrefab50 = new CustomPrefab(PrefabInfo.WithTechType("RoomWithDoorsDamaged-VERYFAR", false, null));
    customPrefab50.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomWithDoorsDamaged"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab50.Register();

    CustomPrefab customPrefab51 = new CustomPrefab(PrefabInfo.WithTechType("RoomWithDoorsDamaged-GLOBAL", false, null));
    customPrefab51.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomWithDoorsDamaged"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab51.Register();

    CustomPrefab customPrefab52 = new CustomPrefab(PrefabInfo.WithTechType("RoomWithDoors-VERYFAR", false, null));
    customPrefab52.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomWithDoors"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab52.Register();

    CustomPrefab customPrefab53 = new CustomPrefab(PrefabInfo.WithTechType("RoomWithDoors-GLOBAL", false, null));
    customPrefab53.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomWithDoors"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab53.Register();

    CustomPrefab customPrefab54 = new CustomPrefab(PrefabInfo.WithTechType("RoomHands-VERYFAR", false, null));
    customPrefab54.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Roomhands"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab54.Register();

    CustomPrefab customPrefab55 = new CustomPrefab(PrefabInfo.WithTechType("RoomHands-GLOBAL", false, null));
    customPrefab55.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Roomhands"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab55.Register();

    CustomPrefab customPrefab56 = new CustomPrefab(PrefabInfo.WithTechType("RoomMoverHand", false, null));
    customPrefab56.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Roommoverhand"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab56.Register();

    CustomPrefab customPrefab57 = new CustomPrefab(PrefabInfo.WithTechType("RoomMover2", false, null));
    customPrefab57.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Roommover2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab57.Register();

    CustomPrefab customPrefab58 = new CustomPrefab(PrefabInfo.WithTechType("RoomnMover1", false, null));
    customPrefab58.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Roommover1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab58.Register();

    CustomPrefab customPrefab59 = new CustomPrefab(PrefabInfo.WithTechType("RoomDamaged-VERYFAR", false, null));
    customPrefab59.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomDamaged"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab59.Register();

    CustomPrefab customPrefab60 = new CustomPrefab(PrefabInfo.WithTechType("RoomDamaged-GLOBAL", false, null));
    customPrefab60.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomDamaged"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab60.Register();

    CustomPrefab customPrefab61 = new CustomPrefab(PrefabInfo.WithTechType("RoomNoFloor-VERYFAR", false, null));
    customPrefab61.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomNoFloor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab61.Register();

    CustomPrefab customPrefab62 = new CustomPrefab(PrefabInfo.WithTechType("RoomNoFloor-GLOBAL", false, null));
    customPrefab62.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RoomNoFloor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab62.Register();

    CustomPrefab customPrefab63 = new CustomPrefab(PrefabInfo.WithTechType("POTaTOS", false, null));
    customPrefab63.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("POTaTOS"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab63.Register();

    CustomPrefab customPrefab64 = new CustomPrefab(PrefabInfo.WithTechType("Plant1", false, null));
    customPrefab64.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Plant1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab64.Register();

    CustomPrefab customPrefab65 = new CustomPrefab(PrefabInfo.WithTechType("Plant2", false, null));
    customPrefab65.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Plant2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab65.Register();

    CustomPrefab customPrefab66 = new CustomPrefab(PrefabInfo.WithTechType("PillarJoiner-VERYFAR", false, null));
    customPrefab66.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Pillarjoiner"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab66.Register();

    CustomPrefab customPrefab67 = new CustomPrefab(PrefabInfo.WithTechType("PillarJoiner-GLOBAL", false, null));
    customPrefab67.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Pillarjoiner"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab67.Register();

    CustomPrefab customPrefab68 = new CustomPrefab(PrefabInfo.WithTechType("OutsideLamp", false, null));
    customPrefab68.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OutsideLamp"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab68.Register();

    CustomPrefab customPrefab69 = new CustomPrefab(PrefabInfo.WithTechType("OverheadCrane3", false, null));
    customPrefab69.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Overhead crane3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab69.Register();

    CustomPrefab customPrefab70 = new CustomPrefab(PrefabInfo.WithTechType("OldVines", false, null));
    customPrefab70.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Oldvines"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab70.Register();

    CustomPrefab customPrefab72 = new CustomPrefab(PrefabInfo.WithTechType("OldSphere-VERYFAR", false, null));
    customPrefab72.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSphere"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab72.Register();

    CustomPrefab customPrefab73 = new CustomPrefab(PrefabInfo.WithTechType("OldSphere-GLOBAL", false, null));
    customPrefab73.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSphere"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab73.Register();

    CustomPrefab customPrefab74 = new CustomPrefab(PrefabInfo.WithTechType("SCLRadio", false, null));
    customPrefab74.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldRadio"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab74.Register();

    CustomPrefab customPrefab77 = new CustomPrefab(PrefabInfo.WithTechType("OfficeDesk", false, null));
    customPrefab77.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Officedesk"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab77.Register();

    CustomPrefab customPrefab78 = new CustomPrefab(PrefabInfo.WithTechType("OfficeComputer", false, null));
    customPrefab78.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Officecomputer"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab78.Register();

    CustomPrefab customPrefab79 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeams", false, null));
    customPrefab79.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalBeams"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab79.Register();

    CustomPrefab customPrefab80 = new CustomPrefab(PrefabInfo.WithTechType("Ladder", false, null));
    customPrefab80.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Ladder"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab80.Register();

    CustomPrefab customPrefab81 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeam-VERYFAR", false, null));
    customPrefab81.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab81.Register();

    CustomPrefab customPrefab82 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeam-GLOBAL", false, null));
    customPrefab82.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 510f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab82.Register();

    CustomPrefab customPrefab83 = new CustomPrefab(PrefabInfo.WithTechType("Interior-VERYFAR", false, null));
    customPrefab83.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Interior"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab83.Register();

    CustomPrefab customPrefab84 = new CustomPrefab(PrefabInfo.WithTechType("Interior-GLOBAL", false, null));
    customPrefab84.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Interior"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab84.Register();

    CustomPrefab customPrefab85 = new CustomPrefab(PrefabInfo.WithTechType("LabMonitor", false, null));
    customPrefab85.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("LabMonitor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab85.Register();

    CustomPrefab customPrefab86 = new CustomPrefab(PrefabInfo.WithTechType("GlassFigure", false, null));
    customPrefab86.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GlassFigure"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.glass;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab86.Register();

    CustomPrefab customPrefab87 = new CustomPrefab(PrefabInfo.WithTechType("FileBox", false, null));
    customPrefab87.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Filebox"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.wood;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab87.Register();

    CustomPrefab customPrefab88 = new CustomPrefab(PrefabInfo.WithTechType("FactCore", false, null));
    customPrefab88.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("FactCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab88.Register();

    CustomPrefab customPrefab89 = new CustomPrefab(PrefabInfo.WithTechType("Debris1", false, null));
    customPrefab89.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Debris1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab89.Register();

    CustomPrefab customPrefab90 = new CustomPrefab(PrefabInfo.WithTechType("Debris2", false, null));
    customPrefab90.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Debris2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab90.Register();

    CustomPrefab customPrefab91 = new CustomPrefab(PrefabInfo.WithTechType("DefectiveTurret", false, null));
    customPrefab91.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DefectiveTurret"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab91.Register();

    CustomPrefab customPrefab92 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedWall3", false, null));
    customPrefab92.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Destroyedwall3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab92.Register();

    CustomPrefab customPrefab93 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedWall2", false, null));
    customPrefab93.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Destroyedwall2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab93.Register();

    CustomPrefab customPrefab94 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedWall1", false, null));
    customPrefab94.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Destroyedwall1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab94.Register();

    CustomPrefab customPrefab95 = new CustomPrefab(PrefabInfo.WithTechType("DamagedPipe", false, null));
    customPrefab95.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Damagedpipe"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab95.Register();

    CustomPrefab customPrefab96 = new CustomPrefab(PrefabInfo.WithTechType("Crane1", false, null));
    customPrefab96.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Crane1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab96.Register();

    CustomPrefab customPrefab97 = new CustomPrefab(PrefabInfo.WithTechType("Crane2", false, null));
    customPrefab97.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Crane2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab97.Register();

    CustomPrefab customPrefab98 = new CustomPrefab(PrefabInfo.WithTechType("CoreRoom-VERYFAR", false, null));
    customPrefab98.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoreRoom"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab98.Register();

    CustomPrefab customPrefab99 = new CustomPrefab(PrefabInfo.WithTechType("CoreRoom-GLOBAL", false, null));
    customPrefab99.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoreRoom"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab99.Register();

    CustomPrefab customPrefab101 = new CustomPrefab(PrefabInfo.WithTechType("CorePlug", false, null));
    customPrefab101.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CorePlug"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab101.Register();

    CustomPrefab customPrefab103 = new CustomPrefab(PrefabInfo.WithTechType("ComputerCabinet", false, null));
    customPrefab103.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Computercabinet"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab103.Register();

    CustomPrefab customPrefab104 = new CustomPrefab(PrefabInfo.WithTechType("Conly", false, null));
    customPrefab104.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Conly3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab104.Register();

    CustomPrefab customPrefab105 = new CustomPrefab(PrefabInfo.WithTechType("AdventureCore", false, null));
    customPrefab105.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AdventureCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab105.Register();

    CustomPrefab customPrefab106 = new CustomPrefab(PrefabInfo.WithTechType("DeadArmInterior", false, null));
    customPrefab106.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DeadArmInterior"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab106.Register();

    CustomPrefab customPrefab107 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedWall5", false, null));
    customPrefab107.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Destroyedwall5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab107.Register();

    CustomPrefab customPrefab108 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedWall4", false, null));
    customPrefab108.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Destroyedwall4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab108.Register();

    CustomPrefab customPrefab109 = new CustomPrefab(PrefabInfo.WithTechType("Droper", false, null));
    customPrefab109.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Droper"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab109.Register();

    CustomPrefab customPrefab110 = new CustomPrefab(PrefabInfo.WithTechType("Elevator", false, null));
    customPrefab110.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Elevator"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab110.Register();

    CustomPrefab customPrefab111 = new CustomPrefab(PrefabInfo.WithTechType("ExplosionCore", false, null));
    customPrefab111.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ExplosionCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab111.Register();
    CustomPrefab customPrefab113 = new CustomPrefab(PrefabInfo.WithTechType("Ep1Citadel-VERYFAR", false, null));
    customPrefab113.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Ep1citadeltoy"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab113.Register();

    CustomPrefab customPrefab114 = new CustomPrefab(PrefabInfo.WithTechType("Ep1Citadel-GLOBAL", false, null));
    customPrefab114.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Ep1citadeltoy"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab114.Register();

    CustomPrefab customPrefab115 = new CustomPrefab(PrefabInfo.WithTechType("MonolithUpdated-FAR", false, null));
    customPrefab115.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithUpdated"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab115.Register();

    CustomPrefab customPrefab116 = new CustomPrefab(PrefabInfo.WithTechType("MonolithUpdated-VERYFAR", false, null));
    customPrefab116.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithUpdated"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 60f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab116.Register();

    CustomPrefab customPrefab117 = new CustomPrefab(PrefabInfo.WithTechType("MonolithUpdated-GLOBAL", false, null));
    customPrefab117.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithUpdated"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab117.Register();

    CustomPrefab customPrefab118 = new CustomPrefab(PrefabInfo.WithTechType("UpdatedCNPPFUCKINGAGAIN2-VERYFAR", false, null));
    customPrefab118.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab118.Register();

    CustomPrefab customPrefab119 = new CustomPrefab(PrefabInfo.WithTechType("UpdatedCNPPFUCKINGAGAIN2-GLOBAL", false, null));
    customPrefab119.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab119.Register();

    CustomPrefab customPrefab120 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus9-GLOBAL", false, null));
    customPrefab120.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus9 (yes again)"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab120.Register();

    CustomPrefab customPrefab121 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus9-VERYFAR", false, null));
    customPrefab121.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus9 (yes again)"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab121.Register();

    CustomPrefab customPrefab122 = new CustomPrefab(PrefabInfo.WithTechType("WishGranter-FAR", false, null));
    customPrefab122.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WishGranter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab122.Info.ClassID, customPrefab122.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.electronic;
        }
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab122.Register();

    CustomPrefab customPrefab123 = new CustomPrefab(PrefabInfo.WithTechType("WishGranter-VERYFAR", false, null));
    customPrefab123.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WishGranter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab123.Info.ClassID, customPrefab123.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.electronic;
        }
        MaterialUtils.ApplySNShaders(gameObject, 60f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab123.Register();

    CustomPrefab customPrefab124 = new CustomPrefab(PrefabInfo.WithTechType("WishGranter-GLOBAL", false, null));
    customPrefab124.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WishGranter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab124.Info.ClassID, customPrefab124.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.electronic;
        }
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab124.Register();

    CustomPrefab customPrefab125 = new CustomPrefab(PrefabInfo.WithTechType("Blood2-VERYFAR", false, null));
    customPrefab125.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab125.Info.ClassID, customPrefab125.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 60f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab125.Register();

    CustomPrefab customPrefab126 = new CustomPrefab(PrefabInfo.WithTechType("Blood2-FAR", false, null));
    customPrefab126.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab126.Info.ClassID, customPrefab126.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab126.Register();

    CustomPrefab customPrefab127 = new CustomPrefab(PrefabInfo.WithTechType("Blood2-GLOBAL", false, null));
    customPrefab127.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab127.Info.ClassID, customPrefab127.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab127.Register();

    CustomPrefab customPrefab128 = new CustomPrefab(PrefabInfo.WithTechType("Blood2-MEDIUM", false, null));
    customPrefab128.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab128.Info.ClassID, customPrefab128.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab128.Register();

    CustomPrefab customPrefab129 = new CustomPrefab(PrefabInfo.WithTechType("Blood2-NEAR", false, null));
    customPrefab129.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Blood2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab129.Info.ClassID, customPrefab129.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 20f, 6f, 5f, new DSModifier());
        return gameObject;
    });
    customPrefab129.Register();
}
        private static void RegisterCustomPrefabsNewOhShitHereWeGoAgain()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(VERYLDM)-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ExplodedCHAES(LDM)"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(VERYLDM)-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ExplodedCHAES(LDM)"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab0 = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(SOLDM)-VERYFAR", false, null));
    customPrefab0.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab0.Register();

    CustomPrefab customPrefab05 = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(SOLDM)-GLOBAL", false, null));
    customPrefab05.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab05.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Antenna1-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("Antenna1-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("Antenna2-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("Antenna2-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("SignBicycle", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignBicycle"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("Antenna3-VERYFAR", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("Antenna3-GLOBAL", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Antenna3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("SignChemical", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignChemical"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("ElectrichkaTrain-GLOBAL", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ElectrichkaTrain"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("ElectrichkaTrain-VERYFAR", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ElectrichkaTrain"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus6-GLOBAL", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus6-VERYFAR", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("GaussRifle", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GaussRifle"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("SignHeavyDutyParking", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignHeavyDutyParking"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("SignHeavyDuty", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignHeavyDuty"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("SignHuman", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignHuman"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();
    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("SignNoOvertaking", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignNoOvertaking"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("SignNoParking", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignNoParking"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("SignOneWayTraffic", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignOneWayTraffic"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("SignPedestrian", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignPedestrian"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("RadarAntenna-VERYFAR", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RadarAntenna"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("RadarAntenna-GLOBAL", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RadarAntenna"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("SignRadiation2", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignRadiation2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("RustyTrain-VERYFAR", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyTrain"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab28.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("RustyTrain-GLOBAL", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyTrain"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("SignSkeleton", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignSkelet"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();

    CustomPrefab customPrefab31 = new CustomPrefab(PrefabInfo.WithTechType("Sputnikovka-VERYFAR", false, null));
    customPrefab31.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Sputnikovka"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab31.Register();

    CustomPrefab customPrefab32 = new CustomPrefab(PrefabInfo.WithTechType("Sputnikovka-GLOBAL", false, null));
    customPrefab32.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Sputnikovka"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab32.Register();

    CustomPrefab customPrefab33 = new CustomPrefab(PrefabInfo.WithTechType("SignStop", false, null));
    customPrefab33.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignStop"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab33.Register();

    CustomPrefab customPrefab34 = new CustomPrefab(PrefabInfo.WithTechType("TurbineCNPP", false, null));
    customPrefab34.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("TurbineCNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab34.Register();

    CustomPrefab customPrefab35 = new CustomPrefab(PrefabInfo.WithTechType("SignTurn", false, null));
    customPrefab35.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignTurn"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab35.Register();

    CustomPrefab customPrefab36 = new CustomPrefab(PrefabInfo.WithTechType("VillageHouse-VERYFAR", false, null));
    customPrefab36.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VillageHouse"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab36.Register();

    CustomPrefab customPrefab37 = new CustomPrefab(PrefabInfo.WithTechType("VillageHouse-GLOBAL", false, null));
    customPrefab37.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VillageHouse"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab37.Register();

    CustomPrefab customPrefab38 = new CustomPrefab(PrefabInfo.WithTechType("RBMK100Reaktor-VERYFAR", false, null));
    customPrefab38.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RBMK100Reaktor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab38.Register();

    CustomPrefab customPrefab39 = new CustomPrefab(PrefabInfo.WithTechType("RBMK100Reaktor-GLOBAL", false, null));
    customPrefab39.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RBMK100Reaktor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab39.Register();

    CustomPrefab customPrefab40 = new CustomPrefab(PrefabInfo.WithTechType("RBMK100Reaktor-FAR", false, null));
    customPrefab40.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RBMK100Reaktor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab40.Register();

    CustomPrefab customPrefab41 = new CustomPrefab(PrefabInfo.WithTechType("MI8Helicopter-GLOBAL", false, null));
    customPrefab41.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MI8Helicopter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 410f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab41.Register();

    CustomPrefab customPrefab42 = new CustomPrefab(PrefabInfo.WithTechType("MI8Helicopter-VERYFAR", false, null));
    customPrefab42.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MI8Helicopter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab42.Register();

    CustomPrefab customPrefab43 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus7-GLOBAL", false, null));
    customPrefab43.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab43.Register();

    CustomPrefab customPrefab44 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus7-VERYFAR", false, null));
    customPrefab44.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab44.Register();

    CustomPrefab customPrefab45 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus8-GLOBAL", false, null));
    customPrefab45.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab45.Register();

    CustomPrefab customPrefab46 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus8-VERYFAR", false, null));
    customPrefab46.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab46.Register();
}
        private static void RegisterCustomPosters()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("ScarPoster1-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ScarPoster1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("ScarPoster2-VERYFAR", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ScarPoster2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("CNPPPoster1-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CNPPPoster1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("CNPPPoster2-VERYFAR", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CNPPPoster2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();
}
        private static void RegisterCustomPrefabsNew2()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("BigWire1-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("BigWire1-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("BigWire2-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("BigWire2-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("BigWire3-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("BigWire3-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("BigWire4-VERYFAR", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("BigWire4-GLOBAL", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("BigWire5-VERYFAR", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("BigWire5-GLOBAL", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("BigWire6-VERYFAR", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("BigWire6-GLOBAL", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("BigWire7-VERYFAR", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("BigWire7-GLOBAL", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("BigWire8-VERYFAR", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire8"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("BigWire8-GLOBAL", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigWire8"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

            CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("DisabledLamp2", false, null));
            customPrefab17.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DisabledLamp2"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                return gameObject;
            });
            customPrefab17.Register();
        }
        private static void RegisterIndustrialMetalBuildings()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("MetalBeam1-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalBeam1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 260f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeam1-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalBeam1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 320f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Metalbeam2-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("Metalbeam2-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 320f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("Metalbeam3-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("Metalbeam3-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeam3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 320f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeamTiny-VERYFAR", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeamtiny"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("MetalBeamTiny-GLOBAL", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalbeamtiny"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 320f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("MetalFance", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfance"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

            CustomPrefab customPrefab91 = new CustomPrefab(PrefabInfo.WithTechType("MetalFance-NEAR", false, null));
            customPrefab91.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfance"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab91.Info.ClassID, customPrefab91.Info.TechType, LargeWorldEntity.CellLevel.Near);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                return gameObject;
            });
            customPrefab91.Register();
            CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("MetalFance2", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfance2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("MetalFance3", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfance3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("MetalFanceTrash", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfancetrash"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("MetalFanceTrash2", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalfancetrash2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("MetalPlatform-GLOBAL", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalplatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab14.Info.ClassID, customPrefab14.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 310f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("MetalPlatform-VERYFAR", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalplatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab15.Info.ClassID, customPrefab15.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 190f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("MetalRailing", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalrailing"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab16.Info.ClassID, customPrefab16.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("MetalStairs", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalstairs"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("MetalStairs2", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Metalstairs2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();
} 
        private static void RegisterCustomKillerFeatures()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus5-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus5-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("BigScrean-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigScrean"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("BigScrean-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BigScrean"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("CellingSkeleton-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CellingSkeleton"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("CellingSkeleton-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CellingSkeleton"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("CellingSkeletonSmallest", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("cellingskeletonsmallest"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("CellingSkeletonSmall", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CellingSkeletonSmall"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("Cone", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Cone"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("Container-VERYFAR", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Container"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("Container-GLOBAL", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Container"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("Crowbar", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Crowbar"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("Crusher", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Crusher"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("TheVault-GLOBAL", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HLAVault"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("VaultDoor-GLOBAL", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VaultDoor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("VaultDoor-VERYFAR", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VaultDoor"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("WallPart1-VERYFAR", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("WallPart1-GLOBAL", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("WallPart2-VERYFAR", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("WallPart3-VERYFAR", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("WallPart3-GLOBAL", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("WallPart4-VERYFAR", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("WallPart4-GLOBAL", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("WallPart5-VERYFAR", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("WallPart5-GLOBAL", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("WallPart6-VERYFAR", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("WallPart6-GLOBAL", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart6"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();

    CustomPrefab customPrefab31 = new CustomPrefab(PrefabInfo.WithTechType("WallPart7-GLOBAL", false, null));
    customPrefab31.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab31.Register();

    CustomPrefab customPrefab32 = new CustomPrefab(PrefabInfo.WithTechType("WallPart7-VERYFAR", false, null));
    customPrefab32.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart7"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab32.Register();

    CustomPrefab customPrefab33 = new CustomPrefab(PrefabInfo.WithTechType("WallPart8-VERYFAR", false, null));
    customPrefab33.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart8"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab33.Register();

    CustomPrefab customPrefab34 = new CustomPrefab(PrefabInfo.WithTechType("WallPart8-GLOBAL", false, null));
    customPrefab34.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart8"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab34.Register();

    CustomPrefab customPrefab35 = new CustomPrefab(PrefabInfo.WithTechType("WallPart9-VERYFAR", false, null));
    customPrefab35.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart9"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab35.Register();

    CustomPrefab customPrefab36 = new CustomPrefab(PrefabInfo.WithTechType("WallPart9-GLOBAL", false, null));
    customPrefab36.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart9"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab36.Register();

    CustomPrefab customPrefab37 = new CustomPrefab(PrefabInfo.WithTechType("WallPart10-VERYFAR", false, null));
    customPrefab37.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart10"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab37.Register();

    CustomPrefab customPrefab38 = new CustomPrefab(PrefabInfo.WithTechType("WallPart10-GLOBAL", false, null));
    customPrefab38.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart10"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab38.Register();

    CustomPrefab customPrefab39 = new CustomPrefab(PrefabInfo.WithTechType("WallPart11-VERYFAR", false, null));
    customPrefab39.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart11"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab39.Register();

    CustomPrefab customPrefab40 = new CustomPrefab(PrefabInfo.WithTechType("WallPart11-GLOBAL", false, null));
    customPrefab40.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Wallpart11"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab40.Register();

    CustomPrefab customPrefab41 = new CustomPrefab(PrefabInfo.WithTechType("Limansk-GLOBAL", false, null));
    customPrefab41.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Limansk"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab41.Register();

    CustomPrefab customPrefab42 = new CustomPrefab(PrefabInfo.WithTechType("Limansk-VERYFAR", false, null));
    customPrefab42.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Limansk"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab42.Register();

    CustomPrefab customPrefab43 = new CustomPrefab(PrefabInfo.WithTechType("SignLimansk", false, null));
    customPrefab43.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SignLimansk"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab43.Register();
}
        private static void RegisterCustomPrefabsNew()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(LDM)-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("ExplodedCHAES(LDM)-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UpdatedCNPPFUCKINGAGAIN3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1240f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus2-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus2-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("CHAESTube-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CHAESTube"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("CHAESTube-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CHAESTube"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 950f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("MonolithCHAES", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithCHAES"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus3-VERYFAR", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagusFINALE"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus3-GLOBAL", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagusFINALE"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1200f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("RailsClossingSignal-VERYFAR", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailsClossingSignal"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("RailsClossingSignal-GLOBAL", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailsClossingSignal"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus4-VERYFAR", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus4-GLOBAL", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("RailRight-GLOBAL", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailRight"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("StraightRailHigh-VERYFAR", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("StraightRailHigh"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("StraightRailHigh-GLOBAL", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("StraightRailHigh"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("StraightRail-VERYFAR", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("StraightRail"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("StraightRail-GLOBAL", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("StraightRail"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("RailRight-VERYFAR", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailRight"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("RailLeft-GLOBAL", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailLeft"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("RailLeft-VERYFAR", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RailLeft"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTower-VERYFAR", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTower"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTower-GLOBAL", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTower"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();
    

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("GeigerCounter", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GeigerCounter"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("GeigerCounterCNPPUNIT4", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GeigerCounterUNIT4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("PalletJack", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PalletJack"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab28.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("HoneyCombNPP-FAR", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HoneyCombNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("HoneyCombNPP-VERYFAR", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HoneyCombNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();

    CustomPrefab customPrefab31 = new CustomPrefab(PrefabInfo.WithTechType("HoneyCombNPP-GLOBAL", false, null));
    customPrefab31.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HoneyCombNPP"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab31.Register();

    CustomPrefab customPrefab32 = new CustomPrefab(PrefabInfo.WithTechType("MilitaryTower-VERYFAR", false, null));
    customPrefab32.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MilitaryTower"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab32.Register();

    CustomPrefab customPrefab33 = new CustomPrefab(PrefabInfo.WithTechType("MilitaryTower-GLOBAL", false, null));
    customPrefab33.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MilitaryTower"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab33.Register();

    CustomPrefab customPrefab34 = new CustomPrefab(PrefabInfo.WithTechType("NPPConsole", false, null));
    customPrefab34.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("NPPConsole"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab34.Register();

    CustomPrefab customPrefab35 = new CustomPrefab(PrefabInfo.WithTechType("UraniumBarrel", false, null));
    customPrefab35.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("UraniumBarrel"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab35.Register();

    CustomPrefab customPrefab36 = new CustomPrefab(PrefabInfo.WithTechType("RadioSony", false, null));
    customPrefab36.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RadioSony"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab36.Register();

    CustomPrefab customPrefab37 = new CustomPrefab(PrefabInfo.WithTechType("RedRadio", false, null));
    customPrefab37.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Radio"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab37.Register();

    CustomPrefab customPrefab38 = new CustomPrefab(PrefabInfo.WithTechType("VintageRadio", false, null));
    customPrefab38.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VintageRadio"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab38.Register();

    CustomPrefab customPrefab39 = new CustomPrefab(PrefabInfo.WithTechType("Lamp", false, null));
    customPrefab39.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Lamp"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab39.Register();

    CustomPrefab customPrefab40 = new CustomPrefab(PrefabInfo.WithTechType("WoodTable", false, null));
    customPrefab40.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WoodTable"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.wood;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab40.Register();

    CustomPrefab customPrefab41 = new CustomPrefab(PrefabInfo.WithTechType("Chair", false, null));
    customPrefab41.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Chair"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab41.Register();

    CustomPrefab customPrefab42 = new CustomPrefab(PrefabInfo.WithTechType("DisabledLamp", false, null));
    customPrefab42.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DisabledLamp"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab42.Register();

    CustomPrefab customPrefab43 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTowerWithHole-VERYFAR", false, null));
    customPrefab43.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTowerWithHole"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab43.Register();

    CustomPrefab customPrefab44 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTowerWithHole-GLOBAL", false, null));
    customPrefab44.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTowerWithHole"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab44.Register();

    CustomPrefab customPrefab45 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTowerUnfinished-VERYFAR", false, null));
    customPrefab45.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTowerUnfinished"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab45.Register();

    CustomPrefab customPrefab46 = new CustomPrefab(PrefabInfo.WithTechType("CoolingTowerUnfinished-GLOBAL", false, null));
    customPrefab46.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CoolingTowerUnfinished"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab46.Register();

    CustomPrefab customPrefab47 = new CustomPrefab(PrefabInfo.WithTechType("RadioSony-FAR", false, null));
    customPrefab47.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RadioSony"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab47.Register();

    CustomPrefab customPrefab48 = new CustomPrefab(PrefabInfo.WithTechType("RedRadio-FAR", false, null));
    customPrefab48.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Radio"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab48.Register();

    CustomPrefab customPrefab49 = new CustomPrefab(PrefabInfo.WithTechType("VintageRadio-FAR", false, null));
    customPrefab49.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("VintageRadio"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab49.Register();

    CustomPrefab customPrefab50 = new CustomPrefab(PrefabInfo.WithTechType("DKEnergetik-VERYFAR", false, null));
    customPrefab50.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DKEnergetik"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.rock;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab50.Register();
}
        private static void RegisterNewLights()
        {
            new CGMLight("OldHouseLight10", 10f, 1f, new Color(0.8353f, 0.8392f, 0.6863f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("OldHouseLight10DARK", 10f, 0.65f, new Color(0.8353f, 0.8392f, 0.6863f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("OldHouseLight6DARK", 6f, 0.65f, new Color(0.8353f, 0.8392f, 0.6863f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("OldHouseLight6", 6f, 1f, new Color(0.8353f, 0.8392f, 0.6863f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("LightWhite50-VERYFAR", 50f, 1.6f, new Color(1f, 1f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.VeryFar).Register();
            new CGMLight("LightWhite50", 50f, 1.6f, new Color(1f, 1f, 1f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Far).Register();
            new CGMLight("LightWhite20", 20f, 1f, new Color(1f, 1f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("LightWhite30", 30f, 1.2f, new Color(1f, 1f, 1f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("GreenLight20", 20f, 1f, new Color(0f, 1f, 0f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("GreenLight30", 30f, 1.2f, new Color(0f, 1f, 0f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("RedLight30", 30f, 1.2f, new Color(1f, 0f, 0f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("RedLight20", 20f, 1f, new Color(1f, 0f, 0f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Near).Register();
            new CGMLight("BlueLight40", 40f, 1.2f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Medium).Register();
            new CGMLight("BlueLight40FLASH", 40f, 2.5f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Medium).Register();
            new CGMLight("BlueLight40FLASH-VERYFAR", 40f, 2.5f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.VeryFar).Register();
            new CGMLight("BlueLight40FLASH-GLOBAL", 40f, 2.5f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Global).Register();
            new CGMLight("RedLight30-GLOBAL", 30f, 1.2f, new Color(1f, 0f, 0f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Global).Register();
            new CGMLight("BlueLight30", 30f, 1.2f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Medium).Register();
            new CGMLight("GreenLight30-FAR", 30f, 1.2f, new Color(0f, 1f, 0f), LightType.Point, LightShadows.None, LargeWorldEntity.CellLevel.Far).Register();
            new CGMLight("RedLight30-FAR", 30f, 1.2f, new Color(1f, 0f, 0f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Far).Register();
            new CGMLight("BlueLight40-FAR", 40f, 1.2f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Far).Register();
            new CGMLight("BlueLight40FLASH-FAR", 40f, 2.5f, new Color(0f, 0f, 1f), LightType.Point, LightShadows.Hard, LargeWorldEntity.CellLevel.Far).Register();

            string[] lightsVF = { "DamagedLightWhite50", "DamagedLightBlue50", "DamagedLightRed50", "FakeVolumetricLight" };
            foreach (var name in lightsVF)
            {
                CustomPrefab lVF = new CustomPrefab(PrefabInfo.WithTechType(name + "-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Lights));
                lVF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, lVF.Info.ClassID, lVF.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                lVF.Register();
            }
            string[] lightsG = { "DamagedLightWhite50", "DamagedLightBlue50", "DamagedLightRed50", "FakeVolumetricLight" };
            foreach (var name in lightsG)
            {
                CustomPrefab lG = new CustomPrefab(PrefabInfo.WithTechType(name + "-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Lights));
                lG.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, lG.Info.ClassID, lG.Info.TechType, LargeWorldEntity.CellLevel.Global);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                lG.Register();
            }
            string[] lightsF = { "DamagedLightWhite20", "DamagedLightBlue20", "DamagedLightRed20", "FakeVolumetricLight" };
            foreach (var name in lightsF)
            {
                CustomPrefab lF = new CustomPrefab(PrefabInfo.WithTechType(name, false, null).WithFolderPath(CgmPrefabFolders.Lights));
                lF.SetGameObject(delegate ()
                {
                    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>(name));
                    PrefabUtils.AddBasicComponents(gameObject, lF.Info.ClassID, lF.Info.TechType, LargeWorldEntity.CellLevel.Medium);
                    MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                    return gameObject;
                });
                lF.Register();
            }
        }
        private static void RegisterPrefabsGLOBAL()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock1-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate = new CloneTemplate(customPrefab.Info, "f72d8e76-691f-4ddb-a274-0fcc236dd43d");
    CloneTemplate cloneTemplate2 = cloneTemplate;
    cloneTemplate2.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate2.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab.SetGameObject(cloneTemplate);
    customPrefab.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorCube-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate3 = new CloneTemplate(customPrefab2.Info, "6b0104e8-979e-46e5-bc17-57c4ac2e6e39");
    CloneTemplate cloneTemplate4 = cloneTemplate3;
    cloneTemplate4.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate4.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        UnityEngine.Object.DestroyImmediate(go.GetComponent<DisableEmissiveOnStoryGoal>());
        go.transform.Find("CullVolumeManager").gameObject.SetActive(false);
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab2.SetGameObject(cloneTemplate3);
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock2-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate5 = new CloneTemplate(customPrefab3.Info, "2a836e22-26fc-4853-98c8-fcb1f639f9ad");
    CloneTemplate cloneTemplate6 = cloneTemplate5;
    cloneTemplate6.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate6.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab3.SetGameObject(cloneTemplate5);
    customPrefab3.Register();

    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock3-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate7 = new CloneTemplate(customPrefab4.Info, "5ecd846d-1629-4d3c-9119-f4f16179a408");
    CloneTemplate cloneTemplate8 = cloneTemplate7;
    cloneTemplate8.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate8.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab4.SetGameObject(cloneTemplate7);
    customPrefab4.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock4-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate9 = new CloneTemplate(customPrefab5.Info, "fa5e644a-777b-4b54-a92a-0241752b8e06");
    CloneTemplate cloneTemplate10 = cloneTemplate9;
    cloneTemplate10.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate10.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab5.SetGameObject(cloneTemplate9);
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock5-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate11 = new CloneTemplate(customPrefab6.Info, "b7950b62-8f0b-46a5-903b-7f31480eb88b");
    CloneTemplate cloneTemplate12 = cloneTemplate11;
    cloneTemplate12.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate12.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab6.SetGameObject(cloneTemplate11);
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock6-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate13 = new CloneTemplate(customPrefab7.Info, "b7950b62-8f0b-46a5-903b-7f31480eb88b");
    CloneTemplate cloneTemplate14 = cloneTemplate13;
    cloneTemplate14.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate14.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab7.SetGameObject(cloneTemplate13);
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock7-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate15 = new CloneTemplate(customPrefab8.Info, "96edb813-c7c7-4c44-9bf4-5f1975edeff8");
    CloneTemplate cloneTemplate16 = cloneTemplate15;
    cloneTemplate16.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate16.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab8.SetGameObject(cloneTemplate15);
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock8-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate17 = new CloneTemplate(customPrefab9.Info, "d3e933a0-1ba0-4f38-9733-9f81ca8ba444");
    CloneTemplate cloneTemplate18 = cloneTemplate17;
    cloneTemplate18.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate18.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab9.SetGameObject(cloneTemplate17);
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("LargeFloater-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate19 = new CloneTemplate(customPrefab10.Info, "37ea521a-6be4-437c-8ed7-6b453d9218a8");
    CloneTemplate cloneTemplate20 = cloneTemplate19;
    cloneTemplate20.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate20.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
        var lod = go.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 780f;
    }));
    customPrefab10.SetGameObject(cloneTemplate19);
    customPrefab10.Register();
}
        private static void RegisterPrefabsVERYFAR()
        {

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock1-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate19 = new CloneTemplate(customPrefab10.Info, "f72d8e76-691f-4ddb-a274-0fcc236dd43d");
    CloneTemplate cloneTemplate20 = cloneTemplate19;
    cloneTemplate20.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate20.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab10.SetGameObject(cloneTemplate19);
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorCube-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate21 = new CloneTemplate(customPrefab11.Info, "6b0104e8-979e-46e5-bc17-57c4ac2e6e39");
    CloneTemplate cloneTemplate22 = cloneTemplate21;
    cloneTemplate22.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate22.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        UnityEngine.Object.DestroyImmediate(go.GetComponent<DisableEmissiveOnStoryGoal>());
        go.transform.Find("CullVolumeManager").gameObject.SetActive(false);
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab11.SetGameObject(cloneTemplate21);
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock2-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate23 = new CloneTemplate(customPrefab12.Info, "2a836e22-26fc-4853-98c8-fcb1f639f9ad");
    CloneTemplate cloneTemplate24 = cloneTemplate23;
    cloneTemplate24.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate24.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab12.SetGameObject(cloneTemplate23);
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock3-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate25 = new CloneTemplate(customPrefab13.Info, "5ecd846d-1629-4d3c-9119-f4f16179a408");
    CloneTemplate cloneTemplate26 = cloneTemplate25;
    cloneTemplate26.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate26.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab13.SetGameObject(cloneTemplate25);
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock4-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate27 = new CloneTemplate(customPrefab14.Info, "fa5e644a-777b-4b54-a92a-0241752b8e06");
    CloneTemplate cloneTemplate28 = cloneTemplate27;
    cloneTemplate28.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate28.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab14.SetGameObject(cloneTemplate27);
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock5-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate29 = new CloneTemplate(customPrefab15.Info, "b7950b62-8f0b-46a5-903b-7f31480eb88b");
    CloneTemplate cloneTemplate30 = cloneTemplate29;
    cloneTemplate30.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate30.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab15.SetGameObject(cloneTemplate29);
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock6-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate31 = new CloneTemplate(customPrefab16.Info, "b7950b62-8f0b-46a5-903b-7f31480eb88b");
    CloneTemplate cloneTemplate32 = cloneTemplate31;
    cloneTemplate32.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate32.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab16.SetGameObject(cloneTemplate31);
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock7-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate33 = new CloneTemplate(customPrefab17.Info, "96edb813-c7c7-4c44-9bf4-5f1975edeff8");
    CloneTemplate cloneTemplate34 = cloneTemplate33;
    cloneTemplate34.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate34.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab17.SetGameObject(cloneTemplate33);
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorBlock8-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate35 = new CloneTemplate(customPrefab18.Info, "d3e933a0-1ba0-4f38-9733-9f81ca8ba444");
    CloneTemplate cloneTemplate36 = cloneTemplate35;
    cloneTemplate36.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate36.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab18.SetGameObject(cloneTemplate35);
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("LargeFloater-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Precursor));
    CloneTemplate cloneTemplate37 = new CloneTemplate(customPrefab19.Info, "37ea521a-6be4-437c-8ed7-6b453d9218a8");
    CloneTemplate cloneTemplate38 = cloneTemplate37;
    cloneTemplate38.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate38.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
        var lod = go.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 340f;
    }));
    customPrefab19.SetGameObject(cloneTemplate37);
    customPrefab19.Register();

}
        private static void RegisterCustomPlatformsVeryFar()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("RockPlatform-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RockPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("SnowPlatform-VERYFAR", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SnowPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("GrassPlatform-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GrassPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("DirtPlatform-VERYFAR", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DirtPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("SandPlatform-VERYFAR", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SandPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 310f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform1-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();


    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform2-VERYFAR", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();


    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform3-VERYFAR", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();


    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("BlackPlatform-VERYFAR", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BlackPlatform0"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.none;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();
}
        private static void RegisterCustomPlatformsGlobal()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("RockPlatform-GLOBAL", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RockPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 400f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("SnowPlatform-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SnowPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("GrassPlatform-GLOBAL", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GrassPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 400f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("DirtPlatform-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DirtPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 100f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("SandPlatform-GLOBAL", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SandPlatform"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1310f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform1-GLOBAL", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 500f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();


    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform2-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 500f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();


    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("AshPlatform3-GLOBAL", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshPlatform3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 500f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.sand;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();


    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("BlackPlatform-GLOBAL", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BlackPlatform0"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.none;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 500f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();
}
        private static void RegisterCustomBlocksGlobal()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("RockBlock-GLOBAL", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RockBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("SandBlock-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SandBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("SnowBlock-GLOBAL", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SnowBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("DirtBlock-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DirtBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("GrassBlock-GLOBAL", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GrassBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock1-GLOBAL", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();


    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock2-GLOBAL", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();


    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock3-GLOBAL", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();


    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("BlackBlock-GLOBAL", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BlackBlock0"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.none;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("CargoBlock-GLOBAL", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CargoBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("MetalLinesBlock-GLOBAL", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalLinesBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("MetalHolesBlock-GLOBAL", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalHolesBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("SmoothMetalBlock-GLOBAL", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SmoothMetalBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("HQMBlock-GLOBAL", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HQMBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("HeatBlancketBlock-GLOBAL", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HeatBlancketBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("ConcreteBlock-GLOBAL", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ConcreteBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 200f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("MachineryBlock-GLOBAL", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MachineryBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("ControlPanelBlock-GLOBAL", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ControlPanelBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("MetalFloorBlock-GLOBAL", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalFloorBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("MetalPanelBlock-GLOBAL", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalPanelBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("MetalWallThingsBlock-GLOBAL", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalWallThingsBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("MoonSandBlock-GLOBAL", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonSand"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("MoonRockBlock-GLOBAL", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonRock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("MoonDustBlock-GLOBAL", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonDust"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("WreckBlock-GLOBAL", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WreckBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1020f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock1-GLOBAL", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock2-GLOBAL", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab265 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock3-GLOBAL", false, null));
    customPrefab265.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab265.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock4-GLOBAL", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        gameObject.AddComponent<KeepTextureScale>();
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock5-GLOBAL", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2100f;
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab28.Register();
}
        private static void RegisterCustomBlocksVeryFar()
        {
    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("RockBlock-VERYFAR", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RockBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("SandBlock-VERYFAR", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SandBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("SnowBlock-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SnowBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("DirtBlock-VERYFAR", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DirtBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("GrassBlock-VERYFAR", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("GrassBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock1-VERYFAR", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();


    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock2-VERYFAR", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();


    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("AshBlock3-VERYFAR", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AshBlock3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();


    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("BlackBlock-VERYFAR", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("BlackBlock0"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.none;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("CargoBlock-VERYFAR", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("CargoBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("MetalLinesBlock-VERYFAR", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalLinesBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("MetalHolesBlock-VERYFAR", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalHolesBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("SmoothMetalBlock-VERYFAR", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SmoothMetalBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("HQMBlock-VERYFAR", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HQMBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("HeatBlancketBlock-VERYFAR", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("HeatBlancketBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("ConcreteBlock-VERYFAR", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ConcreteBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

            CustomPrefab customPrefab151 = new CustomPrefab(PrefabInfo.WithTechType("ConcreteBlock-TRUEVERYFAR", false, null));
            customPrefab151.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ConcreteBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                gameObject.AddComponent<KeepTextureScale>();
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                return gameObject;
            });
            customPrefab151.Register();

            CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("MachineryBlock-VERYFAR", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MachineryBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("ControlPanelBlock-VERYFAR", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ControlPanelBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("MetalFloorBlock-VERYFAR", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalFloorBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("MetalPanelBlock-VERYFAR", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalPanelBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("MetalWallThingsBlock-VERYFAR", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MetalWallThingsBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("MoonSandBlock-VERYFAR", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonSand"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("MoonRockBlock-VERYFAR", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonRock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("MoonDustBlock-VERYFAR", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MoonDust"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        gameObject.AddComponent<KeepTextureScale>();
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("WreckBlock-VERYFAR", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WreckBlock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 310f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

            CustomPrefab customPrefab241 = new CustomPrefab(PrefabInfo.WithTechType("WreckBlock-TRUEVERYFAR", false, null));
            customPrefab241.SetGameObject(delegate ()
            {
                GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("WreckBlock"));
                PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
                MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
                return gameObject;
            });
            customPrefab241.Register();

            CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock1-VERYFAR", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock2-VERYFAR", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab265 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock3-VERYFAR", false, null));
    customPrefab265.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab265.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock4-VERYFAR", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        gameObject.AddComponent<KeepTextureScale>();
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("RustyMetalBlock5-VERYFAR", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RustyMetalBlock5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab28.Register();
}
        #endregion
        #region tentacles
        private static void RegisterTentacles()
        {

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("Tentacle-GLOBAL", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tentacle1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Global);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Tentacle-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Tentacle1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();
}
        #endregion
        #region first prefabs
        private static void RegisterCustomPrefabs1()
        {

    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("Capsule1", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Capsule"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("Capsule2", false, null));
    customPrefab1.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Capsule2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab1.Info.ClassID, customPrefab1.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorCore1", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorCore"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorCore2", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorCore2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("CraterGenerators2-GLOBAL", false, null));
    customPrefab4.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorCraterGenerators2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab4.Info.ClassID, customPrefab4.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 3360f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab4.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("CraterGenerators2", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorCraterGenerators2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorGiantClaw", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorGiantClaw"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorGiantClawDisabled", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorGiantClawDisabled"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorMiniBase-TOP", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecursorMiniBase(TOP)"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab8.Info.ClassID, customPrefab8.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus-VERYFAR", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("OldSarcophagus-GLOBAL", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("OldSarcophagus"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1000f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("NewSarcophagus-VERYFAR", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("NewSarcophagus"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("NewSarcophagus-GLOBAL", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("NewSarcophagus"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 2000f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("DUGA-VERYFAR", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DUGAV2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab265 = new CustomPrefab(PrefabInfo.WithTechType("DUGA-GLOBAL", false, null));
    customPrefab265.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DUGAV2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 340f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab265.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedGeneratorsSphere-VERYFAR", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DestroyedGeneratorsSphere"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab275 = new CustomPrefab(PrefabInfo.WithTechType("DestroyedGeneratorsSphere-GLOBAL", false, null));
    customPrefab275.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DestroyedGeneratorsSphere"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 310f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab275.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("PripyatFerrisWheel-VERYFAR", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PripyatFerrisWheel"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab28.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("PripyatFerrisWheel-GLOBAL", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PripyatFerrisWheel"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 400f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("SpeedBump", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SpeedBump"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();

    CustomPrefab customPrefab31 = new CustomPrefab(PrefabInfo.WithTechType("MonolithRock", false, null));
    customPrefab31.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MonolithRock"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab31.Register();

    CustomPrefab customPrefab32 = new CustomPrefab(PrefabInfo.WithTechType("Monolith2", false, null));
    customPrefab32.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Monolith2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab32.Register();

    CustomPrefab customPrefab33 = new CustomPrefab(PrefabInfo.WithTechType("Monolith", false, null));
    customPrefab33.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("Monolith"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab33.Register();

    CustomPrefab customPrefab34 = new CustomPrefab(PrefabInfo.WithTechType("PrecChair", false, null));
    customPrefab34.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecChair"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab34.Register();

    CustomPrefab customPrefab35 = new CustomPrefab(PrefabInfo.WithTechType("AnomalyRoom", false, null));
    customPrefab35.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AnomalyRoom"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab35.Register();

    CustomPrefab customPrefab36 = new CustomPrefab(PrefabInfo.WithTechType("PrecTubes", false, null));
    customPrefab36.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecTubes"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab36.Register();

    CustomPrefab customPrefab37 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorSatelite-VERYFAR", false, null));
    customPrefab37.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecSatelite"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab37.Register();

    CustomPrefab customPrefab38 = new CustomPrefab(PrefabInfo.WithTechType("PrecursorSatelite-GLOBAL", false, null));
    customPrefab38.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PrecSatelite"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 3000f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab38.Register();
}
        private static void RegisterCustomPrefabs2()
        {

    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("AboundedMilitaryHouse", false, null));
    customPrefab.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("AboundedMilitaryHouse"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("ConcreteFence-VERYFAR", false, null));
    customPrefab2.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ConcreteFence"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab2.Info.ClassID, customPrefab2.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab2.Register();

    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("ConcreteFence-GLOBAL", false, null));
    customPrefab3.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("ConcreteFence"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab3.Info.ClassID, customPrefab3.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 400f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab3.Register();

    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("DamagedChurch1", false, null));
    customPrefab5.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DamagedChurch1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab5.Info.ClassID, customPrefab5.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab5.Register();

    CustomPrefab customPrefab6 = new CustomPrefab(PrefabInfo.WithTechType("DamagedChurch2", false, null));
    customPrefab6.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DamagedChurch2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab6.Info.ClassID, customPrefab6.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab6.Register();

    CustomPrefab customPrefab7 = new CustomPrefab(PrefabInfo.WithTechType("DKEnergetik", false, null));
    customPrefab7.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("DKEnergetik"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab7.Info.ClassID, customPrefab7.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1000f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab7.Register();

    CustomPrefab customPrefab8 = new CustomPrefab(PrefabInfo.WithTechType("MilitaryBlockpost", false, null));
    customPrefab8.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("MilitaryBlockpost"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab8.Info.ClassID, customPrefab8.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, new DSModifier());
        return gameObject;
    });
    customPrefab8.Register();

    CustomPrefab customPrefab9 = new CustomPrefab(PrefabInfo.WithTechType("PripyatSign", false, null));
    customPrefab9.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("PripyatSign"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab9.Info.ClassID, customPrefab9.Info.TechType, LargeWorldEntity.CellLevel.Medium);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab9.Register();

    CustomPrefab customPrefab10 = new CustomPrefab(PrefabInfo.WithTechType("RadiationSign", false, null));
    customPrefab10.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("RadiationSign"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab10.Info.ClassID, customPrefab10.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab10.Register();

    CustomPrefab customPrefab11 = new CustomPrefab(PrefabInfo.WithTechType("SHASHLIK", false, null));
    customPrefab11.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SHASHLIK"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab11.Info.ClassID, customPrefab11.Info.TechType, LargeWorldEntity.CellLevel.Near);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab11.Register();

    CustomPrefab customPrefab12 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse1-VERYFAR", false, null));
    customPrefab12.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab12.Info.ClassID, customPrefab12.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab12.Register();

    CustomPrefab customPrefab13 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse1-GLOBAL", false, null));
    customPrefab13.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab13.Info.ClassID, customPrefab13.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab13.Register();

    CustomPrefab customPrefab14 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse2-VERYFAR", false, null));
    customPrefab14.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab14.Info.ClassID, customPrefab14.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab14.Register();

    CustomPrefab customPrefab15 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse2-GLOBAL", false, null));
    customPrefab15.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab15.Info.ClassID, customPrefab15.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab15.Register();

    CustomPrefab customPrefab16 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse3-GLOBAL", false, null));
    customPrefab16.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab16.Info.ClassID, customPrefab16.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab16.Register();

    CustomPrefab customPrefab17 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse3-VERYFAR", false, null));
    customPrefab17.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab17.Info.ClassID, customPrefab17.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab17.Register();

    CustomPrefab customPrefab18 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse4-VERYFAR", false, null));
    customPrefab18.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab18.Info.ClassID, customPrefab18.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab18.Register();

    CustomPrefab customPrefab19 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse4-GLOBAL", false, null));
    customPrefab19.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab19.Info.ClassID, customPrefab19.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab19.Register();

    CustomPrefab customPrefab20 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse5-VERYFAR", false, null));
    customPrefab20.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab20.Info.ClassID, customPrefab20.Info.TechType, LargeWorldEntity.CellLevel.Far);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab20.Register();

    CustomPrefab customPrefab21 = new CustomPrefab(PrefabInfo.WithTechType("SovietHouse5-GLOBAL", false, null));
    customPrefab21.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("SovietHouse5"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab21.Info.ClassID, customPrefab21.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 600f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab21.Register();

    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("USSRBattleMonument", false, null));
    customPrefab22.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRBattleMonument"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Far);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab22.Register();

    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("USSRGarage1", false, null));
    customPrefab23.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRGarage1"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab23.Register();

    CustomPrefab customPrefab24 = new CustomPrefab(PrefabInfo.WithTechType("USSRGarage2", false, null));
    customPrefab24.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRGarage2"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab24.Register();

    CustomPrefab customPrefab25 = new CustomPrefab(PrefabInfo.WithTechType("USSRGarage3", false, null));
    customPrefab25.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRGarage3"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab25.Register();

    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("USSRGarage4", false, null));
    customPrefab26.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRGarage4"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Near);
        var colliders = gameObject.GetComponentsInChildren<Collider>();
        foreach (var collider in colliders)
        {
            collider.gameObject.EnsureComponent<VFXSurface>().surfaceType = VFXSurfaceTypes.metal;
        }
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab26.Register();

    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("USSRResidentialBuilding-GLOBAL", false, null));
    customPrefab27.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRResidentialBuilding"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1140f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab27.Register();

    CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("USSRResidentialBuilding-VERYFAR", false, null));
    customPrefab28.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRResidentialBuilding"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab28.Register();

    CustomPrefab customPrefab29 = new CustomPrefab(PrefabInfo.WithTechType("USSRVillage-GLOBAL", false, null));
    customPrefab29.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRVillage"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.Global);
        var lod = gameObject.AddComponent<LoadWhenGetCloser>();
        lod.renderDistance = 1500f;
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab29.Register();

    CustomPrefab customPrefab30 = new CustomPrefab(PrefabInfo.WithTechType("USSRVillage-VERYFAR", false, null));
    customPrefab30.SetGameObject(delegate ()
    {
        GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Plugin.AssetBundle.LoadAsset<GameObject>("USSRVillage"));
        PrefabUtils.AddBasicComponents(gameObject, customPrefab.Info.ClassID, customPrefab.Info.TechType, LargeWorldEntity.CellLevel.VeryFar);
        MaterialUtils.ApplySNShaders(gameObject, 4f, 1f, 1f, Array.Empty<MaterialModifier>());
        return gameObject;
    });
    customPrefab30.Register();
}
        #endregion
        #region VFX
        private static void RegisterVannilaVFXGLOBAL()
        {
    CustomPrefab customPrefab22 = new CustomPrefab(PrefabInfo.WithTechType("Elec1-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate43 = new CloneTemplate(customPrefab22.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
    CloneTemplate cloneTemplate44 = cloneTemplate43;
    cloneTemplate44.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate44.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        GameObject fx = go.transform.GetChild(1).gameObject;
        GameObject fx2 = go.transform.GetChild(2).gameObject;
        GameObject fx3 = go.transform.GetChild(0).gameObject;
        foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>())
            foreach (var ls2 in fx2.GetComponentsInChildren<Light>())
                foreach (var ps3 in fx3.GetComponentsInChildren<ParticleSystem>())
                {
                    var main = ps.main;
                    var main3 = ps3.main;
                    main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                    main3.scalingMode = ParticleSystemScalingMode.Hierarchy;
                }
        fx3.transform.localScale = Vector3.one * 15f;
        fx2.transform.localScale = Vector3.one * 15f;
        fx.transform.localScale = Vector3.one * 15f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab22.SetGameObject(cloneTemplate43);
    customPrefab22.Register();


    CustomPrefab customPrefab23 = new CustomPrefab(PrefabInfo.WithTechType("Elec2-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate45 = new CloneTemplate(customPrefab23.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
    CloneTemplate cloneTemplate46 = cloneTemplate45;
    cloneTemplate46.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate46.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 1500f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab23.SetGameObject(cloneTemplate45);
            customPrefab23.Register();


            CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("Elec3-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
            CloneTemplate cloneTemplate49 = new CloneTemplate(customPrefab27.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
            CloneTemplate cloneTemplate50 = cloneTemplate49;
            cloneTemplate50.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate50.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                GameObject fx = go.transform.GetChild(1).gameObject;
                GameObject fx2 = go.transform.GetChild(2).gameObject;
                GameObject fx3 = go.transform.GetChild(0).gameObject;
                foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>())
                    foreach (var ls2 in fx2.GetComponentsInChildren<Light>())
                        foreach (var ps3 in fx3.GetComponentsInChildren<ParticleSystem>())
                        {
                            var main = ps.main;
                            var main3 = ps3.main;
                            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                            main3.scalingMode = ParticleSystemScalingMode.Hierarchy;
                        }
                fx3.transform.localScale = Vector3.one * 15f;
                fx2.transform.localScale = Vector3.one * 15f;
                fx.transform.localScale = Vector3.one * 15f;
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            customPrefab27.SetGameObject(cloneTemplate50);
            customPrefab27.Register();


            CustomPrefab customPrefab28 = new CustomPrefab(PrefabInfo.WithTechType("Elec4-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
            CloneTemplate cloneTemplate51 = new CloneTemplate(customPrefab28.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
            CloneTemplate cloneTemplate52 = cloneTemplate51;
            cloneTemplate52.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate52.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
            {
                go.transform.localScale = Vector3.one * 1500f;
                go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
            }));
            customPrefab28.SetGameObject(cloneTemplate52);
            customPrefab28.Register();


            CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("Fire1CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate = new CloneTemplate(customPrefab.Info, "14bbf7f0-4276-48bf-868b-317b366edd16");
    CloneTemplate cloneTemplate1 = cloneTemplate;
    cloneTemplate1.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate1.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab.SetGameObject(cloneTemplate);
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("Fire2CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate2 = new CloneTemplate(customPrefab1.Info, "afe53ea1-d2a8-4f76-8ffb-d41ff6046b52");
    CloneTemplate cloneTemplate3 = cloneTemplate2;
    cloneTemplate3.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate3.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab1.SetGameObject(cloneTemplate2);
    customPrefab1.Register();


    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Fire3CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate4 = new CloneTemplate(customPrefab2.Info, "3877d31d-37a5-4c94-8eef-881a500c58bc");
    CloneTemplate cloneTemplate5 = cloneTemplate2;
    cloneTemplate5.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate5.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab2.SetGameObject(cloneTemplate5);
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("Fire4CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate6 = new CloneTemplate(customPrefab3.Info, "14bbf7f0-4276-48bf-868b-317b366edd16");
    CloneTemplate cloneTemplate7 = cloneTemplate6;
    cloneTemplate7.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate7.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 5f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab3.SetGameObject(cloneTemplate6);
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("Fire5CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate8 = new CloneTemplate(customPrefab4.Info, "afe53ea1-d2a8-4f76-8ffb-d41ff6046b52");
    CloneTemplate cloneTemplate9 = cloneTemplate8;
    cloneTemplate9.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate9.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 3f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab4.SetGameObject(cloneTemplate8);
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("Fire6CGM-GLOBAL", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate10 = new CloneTemplate(customPrefab5.Info, "3877d31d-37a5-4c94-8eef-881a500c58bc");
    CloneTemplate cloneTemplate11 = cloneTemplate10;
    cloneTemplate11.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate11.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 10f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Global;
    }));
    customPrefab5.SetGameObject(cloneTemplate10);
    customPrefab5.Register();
        }
        private static void RegisterVannilaVFXVERYFAR()
        {
    CustomPrefab customPrefab26 = new CustomPrefab(PrefabInfo.WithTechType("Elec1-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate51 = new CloneTemplate(customPrefab26.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
    CloneTemplate cloneTemplate52 = cloneTemplate51;
    cloneTemplate52.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate52.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        GameObject fx = go.transform.GetChild(1).gameObject;
        GameObject fx2 = go.transform.GetChild(2).gameObject;
        GameObject fx3 = go.transform.GetChild(0).gameObject;
        foreach (var ps in fx.GetComponentsInChildren<ParticleSystem>())
            foreach (var ls2 in fx2.GetComponentsInChildren<Light>())
                foreach (var ps3 in fx3.GetComponentsInChildren<ParticleSystem>())
                {
                    var main = ps.main;
                    var main3 = ps3.main;
                    main.scalingMode = ParticleSystemScalingMode.Hierarchy;
                    main3.scalingMode = ParticleSystemScalingMode.Hierarchy;
                }
        fx3.transform.localScale = Vector3.one * 10f;
        fx2.transform.localScale = Vector3.one * 10f;
        fx.transform.localScale = Vector3.one * 10f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab26.SetGameObject(cloneTemplate51);
    customPrefab26.Register();


    CustomPrefab customPrefab27 = new CustomPrefab(PrefabInfo.WithTechType("Elec2-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate53 = new CloneTemplate(customPrefab27.Info, "ff8e782e-e6f3-40a6-9837-d5b6dcce92bc");
    CloneTemplate cloneTemplate54 = cloneTemplate53;
    cloneTemplate54.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate54.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 50f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab27.SetGameObject(cloneTemplate53);
    customPrefab27.Register();


    CustomPrefab customPrefab = new CustomPrefab(PrefabInfo.WithTechType("Fire1CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate = new CloneTemplate(customPrefab.Info, "14bbf7f0-4276-48bf-868b-317b366edd16");
    CloneTemplate cloneTemplate1 = cloneTemplate;
    cloneTemplate1.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate1.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab.SetGameObject(cloneTemplate);
    customPrefab.Register();


    CustomPrefab customPrefab1 = new CustomPrefab(PrefabInfo.WithTechType("Fire2CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate2 = new CloneTemplate(customPrefab1.Info, "afe53ea1-d2a8-4f76-8ffb-d41ff6046b52");
    CloneTemplate cloneTemplate3 = cloneTemplate2;
    cloneTemplate3.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate3.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab1.SetGameObject(cloneTemplate2);
    customPrefab1.Register();

    CustomPrefab customPrefab2 = new CustomPrefab(PrefabInfo.WithTechType("Fire3CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate4 = new CloneTemplate(customPrefab2.Info, "3877d31d-37a5-4c94-8eef-881a500c58bc");
    CloneTemplate cloneTemplate5 = cloneTemplate4;
    cloneTemplate5.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate5.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab2.SetGameObject(cloneTemplate5);
    customPrefab2.Register();


    CustomPrefab customPrefab3 = new CustomPrefab(PrefabInfo.WithTechType("Fire4CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate6 = new CloneTemplate(customPrefab3.Info, "14bbf7f0-4276-48bf-868b-317b366edd16");
    CloneTemplate cloneTemplate7 = cloneTemplate6;
    cloneTemplate7.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate7.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 5f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab3.SetGameObject(cloneTemplate6);
    customPrefab3.Register();


    CustomPrefab customPrefab4 = new CustomPrefab(PrefabInfo.WithTechType("Fire5CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate8 = new CloneTemplate(customPrefab4.Info, "afe53ea1-d2a8-4f76-8ffb-d41ff6046b52");
    CloneTemplate cloneTemplate9 = cloneTemplate8;
    cloneTemplate9.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate9.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 3f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Far;
    }));
    customPrefab4.SetGameObject(cloneTemplate8);
    customPrefab4.Register();


    CustomPrefab customPrefab5 = new CustomPrefab(PrefabInfo.WithTechType("Fire6CGM-VERYFAR", false, null).WithFolderPath(CgmPrefabFolders.Vfx));
    CloneTemplate cloneTemplate10 = new CloneTemplate(customPrefab5.Info, "3877d31d-37a5-4c94-8eef-881a500c58bc");
    CloneTemplate cloneTemplate11 = cloneTemplate10;
    cloneTemplate11.ModifyPrefab = (Action<GameObject>)Delegate.Combine(cloneTemplate11.ModifyPrefab, new Action<GameObject>(delegate (GameObject go)
    {
        go.transform.localScale = Vector3.one * 10f;
        go.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.VeryFar;
    }));
    customPrefab5.SetGameObject(cloneTemplate10);
    customPrefab5.Register();
        }
        #endregion
    }
}