using System;

namespace BenVang.Core
{
    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        Dialogue,
        Journal,
        RadioTuner,
        Ending,
        Caught
    }

    public enum WaterLevelState
    {
        Low = 0,
        Normal = 1,
        High = 2
    }

    public enum ChapterId
    {
        Chapter1_CaTruc = 1,
        Chapter2_ChuyenSo17 = 2,
        Chapter3_ConRachCu = 3,
        Chapter4_DemNuocLon = 4,
        Chapter5_HanhKhachSo9 = 5,
        Chapter6_BenCuoi = 6
    }

    public enum ClueType
    {
        Document,
        Testimony,
        RadioSignal,
        Evidence,
        Memory
    }

    public enum EntityAIState
    {
        Dormant,
        Warning,
        Searching,
        Pursuing,
        LostTarget,
        Reset
    }

    public enum EndingType
    {
        RoiBen = 1,
        ChuyenDoHoanTat = 2,
        NguoiGiuBen = 3,
        NguoiChuaTungCapBen = 4
    }
}
