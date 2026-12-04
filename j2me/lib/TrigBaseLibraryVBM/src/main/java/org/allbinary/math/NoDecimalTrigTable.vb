' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class NoDecimalTrigTable
        Public f_mathUtil As MathUtil
        Public f_noDecimalSin As Long()
        Public f_noDecimalCos As Long()
        Public f_noDecimalTan As Long()
        Public f_SCALE As Integer
        Public Shared f_instance As NoDecimalTrigTable

        Shared Sub New()
            NoDecimalTrigTable.f_instance = New NoDecimalTrigTable()
        End Sub

        Private Sub jfields_NoDecimalTrigTable()
            Me.f_mathUtil = MathUtil.getInstance()
            Me.f_SCALE = 10000
        End Sub
    

        Public Shared Overloads Function getInstance() As NoDecimalTrigTable
        Return NoDecimalTrigTable.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_NoDecimalTrigTable()
        Dim TOTAL_ANGLE As Integer = CInt(AngleFactory.getInstance().f_TOTAL_ANGLE)
        Dim MAX_VALUE As Long = (CLng(JInteger.f_MAX_VALUE))
        Me.f_noDecimalSin = New Long((TOTAL_ANGLE) - 1) {}
        Me.f_noDecimalCos = New Long((TOTAL_ANGLE) - 1) {}
        Me.f_noDecimalTan = New Long((TOTAL_ANGLE + 1) - 1) {}
        Me.f_noDecimalSin(0) = 0
        Me.f_noDecimalSin(1) = 174
        Me.f_noDecimalSin(2) = 348
        Me.f_noDecimalSin(3) = 523
        Me.f_noDecimalSin(4) = 697
        Me.f_noDecimalSin(5) = 871
        Me.f_noDecimalSin(6) = 1045
        Me.f_noDecimalSin(7) = 1218
        Me.f_noDecimalSin(8) = 1391
        Me.f_noDecimalSin(9) = 1564
        Me.f_noDecimalSin(10) = 1736
        Me.f_noDecimalSin(11) = 1908
        Me.f_noDecimalSin(12) = 2079
        Me.f_noDecimalSin(13) = 2249
        Me.f_noDecimalSin(14) = 2419
        Me.f_noDecimalSin(15) = 2588
        Me.f_noDecimalSin(16) = 2756
        Me.f_noDecimalSin(17) = 2923
        Me.f_noDecimalSin(18) = 3090
        Me.f_noDecimalSin(19) = 3255
        Me.f_noDecimalSin(20) = 3420
        Me.f_noDecimalSin(21) = 3583
        Me.f_noDecimalSin(22) = 3746
        Me.f_noDecimalSin(23) = 3907
        Me.f_noDecimalSin(24) = 4067
        Me.f_noDecimalSin(25) = 4226
        Me.f_noDecimalSin(26) = 4383
        Me.f_noDecimalSin(27) = 4539
        Me.f_noDecimalSin(28) = 4694
        Me.f_noDecimalSin(29) = 4848
        Me.f_noDecimalSin(30) = 4999
        Me.f_noDecimalSin(31) = 5150
        Me.f_noDecimalSin(32) = 5299
        Me.f_noDecimalSin(33) = 5446
        Me.f_noDecimalSin(34) = 5591
        Me.f_noDecimalSin(35) = 5735
        Me.f_noDecimalSin(36) = 5877
        Me.f_noDecimalSin(37) = 6018
        Me.f_noDecimalSin(38) = 6156
        Me.f_noDecimalSin(39) = 6293
        Me.f_noDecimalSin(40) = 6427
        Me.f_noDecimalSin(41) = 6560
        Me.f_noDecimalSin(42) = 6691
        Me.f_noDecimalSin(43) = 6819
        Me.f_noDecimalSin(44) = 6946
        Me.f_noDecimalSin(45) = 7071
        Me.f_noDecimalSin(46) = 7193
        Me.f_noDecimalSin(47) = 7313
        Me.f_noDecimalSin(48) = 7431
        Me.f_noDecimalSin(49) = 7547
        Me.f_noDecimalSin(50) = 7660
        Me.f_noDecimalSin(51) = 7771
        Me.f_noDecimalSin(52) = 7880
        Me.f_noDecimalSin(53) = 7986
        Me.f_noDecimalSin(54) = 8090
        Me.f_noDecimalSin(55) = 8191
        Me.f_noDecimalSin(56) = 8290
        Me.f_noDecimalSin(57) = 8386
        Me.f_noDecimalSin(58) = 8480
        Me.f_noDecimalSin(59) = 8571
        Me.f_noDecimalSin(60) = 8660
        Me.f_noDecimalSin(61) = 8746
        Me.f_noDecimalSin(62) = 8829
        Me.f_noDecimalSin(63) = 8910
        Me.f_noDecimalSin(64) = 8987
        Me.f_noDecimalSin(65) = 9063
        Me.f_noDecimalSin(66) = 9135
        Me.f_noDecimalSin(67) = 9205
        Me.f_noDecimalSin(68) = 9271
        Me.f_noDecimalSin(69) = 9335
        Me.f_noDecimalSin(70) = 9396
        Me.f_noDecimalSin(71) = 9455
        Me.f_noDecimalSin(72) = 9510
        Me.f_noDecimalSin(73) = 9563
        Me.f_noDecimalSin(74) = 9612
        Me.f_noDecimalSin(75) = 9659
        Me.f_noDecimalSin(76) = 9702
        Me.f_noDecimalSin(77) = 9743
        Me.f_noDecimalSin(78) = 9781
        Me.f_noDecimalSin(79) = 9816
        Me.f_noDecimalSin(80) = 9848
        Me.f_noDecimalSin(81) = 9876
        Me.f_noDecimalSin(82) = 9902
        Me.f_noDecimalSin(83) = 9925
        Me.f_noDecimalSin(84) = 9945
        Me.f_noDecimalSin(85) = 9961
        Me.f_noDecimalSin(86) = 9975
        Me.f_noDecimalSin(87) = 9986
        Me.f_noDecimalSin(88) = 9993
        Me.f_noDecimalSin(89) = 9998
        Me.f_noDecimalSin(90) = 10000
        Me.f_noDecimalSin(91) = 9998
        Me.f_noDecimalSin(92) = 9993
        Me.f_noDecimalSin(93) = 9986
        Me.f_noDecimalSin(94) = 9975
        Me.f_noDecimalSin(95) = 9961
        Me.f_noDecimalSin(96) = 9945
        Me.f_noDecimalSin(97) = 9925
        Me.f_noDecimalSin(98) = 9902
        Me.f_noDecimalSin(99) = 9876
        Me.f_noDecimalSin(100) = 9848
        Me.f_noDecimalSin(101) = 9816
        Me.f_noDecimalSin(102) = 9781
        Me.f_noDecimalSin(103) = 9743
        Me.f_noDecimalSin(104) = 9702
        Me.f_noDecimalSin(105) = 9659
        Me.f_noDecimalSin(106) = 9612
        Me.f_noDecimalSin(107) = 9563
        Me.f_noDecimalSin(108) = 9510
        Me.f_noDecimalSin(109) = 9455
        Me.f_noDecimalSin(110) = 9396
        Me.f_noDecimalSin(111) = 9335
        Me.f_noDecimalSin(112) = 9271
        Me.f_noDecimalSin(113) = 9205
        Me.f_noDecimalSin(114) = 9135
        Me.f_noDecimalSin(115) = 9063
        Me.f_noDecimalSin(116) = 8987
        Me.f_noDecimalSin(117) = 8910
        Me.f_noDecimalSin(118) = 8829
        Me.f_noDecimalSin(119) = 8746
        Me.f_noDecimalSin(120) = 8660
        Me.f_noDecimalSin(121) = 8571
        Me.f_noDecimalSin(122) = 8480
        Me.f_noDecimalSin(123) = 8386
        Me.f_noDecimalSin(124) = 8290
        Me.f_noDecimalSin(125) = 8191
        Me.f_noDecimalSin(126) = 8090
        Me.f_noDecimalSin(127) = 7986
        Me.f_noDecimalSin(128) = 7880
        Me.f_noDecimalSin(129) = 7771
        Me.f_noDecimalSin(130) = 7660
        Me.f_noDecimalSin(131) = 7547
        Me.f_noDecimalSin(132) = 7431
        Me.f_noDecimalSin(133) = 7313
        Me.f_noDecimalSin(134) = 7193
        Me.f_noDecimalSin(135) = 7071
        Me.f_noDecimalSin(136) = 6946
        Me.f_noDecimalSin(137) = 6819
        Me.f_noDecimalSin(138) = 6691
        Me.f_noDecimalSin(139) = 6560
        Me.f_noDecimalSin(140) = 6427
        Me.f_noDecimalSin(141) = 6293
        Me.f_noDecimalSin(142) = 6156
        Me.f_noDecimalSin(143) = 6018
        Me.f_noDecimalSin(144) = 5877
        Me.f_noDecimalSin(145) = 5735
        Me.f_noDecimalSin(146) = 5591
        Me.f_noDecimalSin(147) = 5446
        Me.f_noDecimalSin(148) = 5299
        Me.f_noDecimalSin(149) = 5150
        Me.f_noDecimalSin(150) = 4999
        Me.f_noDecimalSin(151) = 4848
        Me.f_noDecimalSin(152) = 4694
        Me.f_noDecimalSin(153) = 4539
        Me.f_noDecimalSin(154) = 4383
        Me.f_noDecimalSin(155) = 4226
        Me.f_noDecimalSin(156) = 4067
        Me.f_noDecimalSin(157) = 3907
        Me.f_noDecimalSin(158) = 3746
        Me.f_noDecimalSin(159) = 3583
        Me.f_noDecimalSin(160) = 3420
        Me.f_noDecimalSin(161) = 3255
        Me.f_noDecimalSin(162) = 3090
        Me.f_noDecimalSin(163) = 2923
        Me.f_noDecimalSin(164) = 2756
        Me.f_noDecimalSin(165) = 2588
        Me.f_noDecimalSin(166) = 2419
        Me.f_noDecimalSin(167) = 2249
        Me.f_noDecimalSin(168) = 2079
        Me.f_noDecimalSin(169) = 1908
        Me.f_noDecimalSin(170) = 1736
        Me.f_noDecimalSin(171) = 1564
        Me.f_noDecimalSin(172) = 1391
        Me.f_noDecimalSin(173) = 1218
        Me.f_noDecimalSin(174) = 1045
        Me.f_noDecimalSin(175) = 871
        Me.f_noDecimalSin(176) = 697
        Me.f_noDecimalSin(177) = 523
        Me.f_noDecimalSin(178) = 348
        Me.f_noDecimalSin(179) = 174
        Me.f_noDecimalSin(180) = 0
        Me.f_noDecimalSin(181) = -174
        Me.f_noDecimalSin(182) = -348
        Me.f_noDecimalSin(183) = -523
        Me.f_noDecimalSin(184) = -697
        Me.f_noDecimalSin(185) = -871
        Me.f_noDecimalSin(186) = -1045
        Me.f_noDecimalSin(187) = -1218
        Me.f_noDecimalSin(188) = -1391
        Me.f_noDecimalSin(189) = -1564
        Me.f_noDecimalSin(190) = -1736
        Me.f_noDecimalSin(191) = -1908
        Me.f_noDecimalSin(192) = -2079
        Me.f_noDecimalSin(193) = -2249
        Me.f_noDecimalSin(194) = -2419
        Me.f_noDecimalSin(195) = -2588
        Me.f_noDecimalSin(196) = -2756
        Me.f_noDecimalSin(197) = -2923
        Me.f_noDecimalSin(198) = -3090
        Me.f_noDecimalSin(199) = -3255
        Me.f_noDecimalSin(200) = -3420
        Me.f_noDecimalSin(201) = -3583
        Me.f_noDecimalSin(202) = -3746
        Me.f_noDecimalSin(203) = -3907
        Me.f_noDecimalSin(204) = -4067
        Me.f_noDecimalSin(205) = -4226
        Me.f_noDecimalSin(206) = -4383
        Me.f_noDecimalSin(207) = -4539
        Me.f_noDecimalSin(208) = -4694
        Me.f_noDecimalSin(209) = -4848
        Me.f_noDecimalSin(210) = -5000
        Me.f_noDecimalSin(211) = -5150
        Me.f_noDecimalSin(212) = -5299
        Me.f_noDecimalSin(213) = -5446
        Me.f_noDecimalSin(214) = -5591
        Me.f_noDecimalSin(215) = -5735
        Me.f_noDecimalSin(216) = -5877
        Me.f_noDecimalSin(217) = -6018
        Me.f_noDecimalSin(218) = -6156
        Me.f_noDecimalSin(219) = -6293
        Me.f_noDecimalSin(220) = -6427
        Me.f_noDecimalSin(221) = -6560
        Me.f_noDecimalSin(222) = -6691
        Me.f_noDecimalSin(223) = -6819
        Me.f_noDecimalSin(224) = -6946
        Me.f_noDecimalSin(225) = -7071
        Me.f_noDecimalSin(226) = -7193
        Me.f_noDecimalSin(227) = -7313
        Me.f_noDecimalSin(228) = -7431
        Me.f_noDecimalSin(229) = -7547
        Me.f_noDecimalSin(230) = -7660
        Me.f_noDecimalSin(231) = -7771
        Me.f_noDecimalSin(232) = -7880
        Me.f_noDecimalSin(233) = -7986
        Me.f_noDecimalSin(234) = -8090
        Me.f_noDecimalSin(235) = -8191
        Me.f_noDecimalSin(236) = -8290
        Me.f_noDecimalSin(237) = -8386
        Me.f_noDecimalSin(238) = -8480
        Me.f_noDecimalSin(239) = -8571
        Me.f_noDecimalSin(240) = -8660
        Me.f_noDecimalSin(241) = -8746
        Me.f_noDecimalSin(242) = -8829
        Me.f_noDecimalSin(243) = -8910
        Me.f_noDecimalSin(244) = -8987
        Me.f_noDecimalSin(245) = -9063
        Me.f_noDecimalSin(246) = -9135
        Me.f_noDecimalSin(247) = -9205
        Me.f_noDecimalSin(248) = -9271
        Me.f_noDecimalSin(249) = -9335
        Me.f_noDecimalSin(250) = -9396
        Me.f_noDecimalSin(251) = -9455
        Me.f_noDecimalSin(252) = -9510
        Me.f_noDecimalSin(253) = -9563
        Me.f_noDecimalSin(254) = -9612
        Me.f_noDecimalSin(255) = -9659
        Me.f_noDecimalSin(256) = -9702
        Me.f_noDecimalSin(257) = -9743
        Me.f_noDecimalSin(258) = -9781
        Me.f_noDecimalSin(259) = -9816
        Me.f_noDecimalSin(260) = -9848
        Me.f_noDecimalSin(261) = -9876
        Me.f_noDecimalSin(262) = -9902
        Me.f_noDecimalSin(263) = -9925
        Me.f_noDecimalSin(264) = -9945
        Me.f_noDecimalSin(265) = -9961
        Me.f_noDecimalSin(266) = -9975
        Me.f_noDecimalSin(267) = -9986
        Me.f_noDecimalSin(268) = -9993
        Me.f_noDecimalSin(269) = -9998
        Me.f_noDecimalSin(270) = -10000
        Me.f_noDecimalSin(271) = -9998
        Me.f_noDecimalSin(272) = -9993
        Me.f_noDecimalSin(273) = -9986
        Me.f_noDecimalSin(274) = -9975
        Me.f_noDecimalSin(275) = -9961
        Me.f_noDecimalSin(276) = -9945
        Me.f_noDecimalSin(277) = -9925
        Me.f_noDecimalSin(278) = -9902
        Me.f_noDecimalSin(279) = -9876
        Me.f_noDecimalSin(280) = -9848
        Me.f_noDecimalSin(281) = -9816
        Me.f_noDecimalSin(282) = -9781
        Me.f_noDecimalSin(283) = -9743
        Me.f_noDecimalSin(284) = -9702
        Me.f_noDecimalSin(285) = -9659
        Me.f_noDecimalSin(286) = -9612
        Me.f_noDecimalSin(287) = -9563
        Me.f_noDecimalSin(288) = -9510
        Me.f_noDecimalSin(289) = -9455
        Me.f_noDecimalSin(290) = -9396
        Me.f_noDecimalSin(291) = -9335
        Me.f_noDecimalSin(292) = -9271
        Me.f_noDecimalSin(293) = -9205
        Me.f_noDecimalSin(294) = -9135
        Me.f_noDecimalSin(295) = -9063
        Me.f_noDecimalSin(296) = -8987
        Me.f_noDecimalSin(297) = -8910
        Me.f_noDecimalSin(298) = -8829
        Me.f_noDecimalSin(299) = -8746
        Me.f_noDecimalSin(300) = -8660
        Me.f_noDecimalSin(301) = -8571
        Me.f_noDecimalSin(302) = -8480
        Me.f_noDecimalSin(303) = -8386
        Me.f_noDecimalSin(304) = -8290
        Me.f_noDecimalSin(305) = -8191
        Me.f_noDecimalSin(306) = -8090
        Me.f_noDecimalSin(307) = -7986
        Me.f_noDecimalSin(308) = -7880
        Me.f_noDecimalSin(309) = -7771
        Me.f_noDecimalSin(310) = -7660
        Me.f_noDecimalSin(311) = -7547
        Me.f_noDecimalSin(312) = -7431
        Me.f_noDecimalSin(313) = -7313
        Me.f_noDecimalSin(314) = -7193
        Me.f_noDecimalSin(315) = -7071
        Me.f_noDecimalSin(316) = -6946
        Me.f_noDecimalSin(317) = -6819
        Me.f_noDecimalSin(318) = -6691
        Me.f_noDecimalSin(319) = -6560
        Me.f_noDecimalSin(320) = -6427
        Me.f_noDecimalSin(321) = -6293
        Me.f_noDecimalSin(322) = -6156
        Me.f_noDecimalSin(323) = -6018
        Me.f_noDecimalSin(324) = -5877
        Me.f_noDecimalSin(325) = -5735
        Me.f_noDecimalSin(326) = -5591
        Me.f_noDecimalSin(327) = -5446
        Me.f_noDecimalSin(328) = -5299
        Me.f_noDecimalSin(329) = -5150
        Me.f_noDecimalSin(330) = -5000
        Me.f_noDecimalSin(331) = -4848
        Me.f_noDecimalSin(332) = -4694
        Me.f_noDecimalSin(333) = -4539
        Me.f_noDecimalSin(334) = -4383
        Me.f_noDecimalSin(335) = -4226
        Me.f_noDecimalSin(336) = -4067
        Me.f_noDecimalSin(337) = -3907
        Me.f_noDecimalSin(338) = -3746
        Me.f_noDecimalSin(339) = -3583
        Me.f_noDecimalSin(340) = -3420
        Me.f_noDecimalSin(341) = -3255
        Me.f_noDecimalSin(342) = -3090
        Me.f_noDecimalSin(343) = -2923
        Me.f_noDecimalSin(344) = -2756
        Me.f_noDecimalSin(345) = -2588
        Me.f_noDecimalSin(346) = -2419
        Me.f_noDecimalSin(347) = -2249
        Me.f_noDecimalSin(348) = -2079
        Me.f_noDecimalSin(349) = -1908
        Me.f_noDecimalSin(350) = -1736
        Me.f_noDecimalSin(351) = -1564
        Me.f_noDecimalSin(352) = -1391
        Me.f_noDecimalSin(353) = -1218
        Me.f_noDecimalSin(354) = -1045
        Me.f_noDecimalSin(355) = -871
        Me.f_noDecimalSin(356) = -697
        Me.f_noDecimalSin(357) = -523
        Me.f_noDecimalSin(358) = -348
        Me.f_noDecimalSin(359) = -174
        Me.f_noDecimalCos(0) = 10000
        Me.f_noDecimalCos(1) = 9998
        Me.f_noDecimalCos(2) = 9993
        Me.f_noDecimalCos(3) = 9986
        Me.f_noDecimalCos(4) = 9975
        Me.f_noDecimalCos(5) = 9961
        Me.f_noDecimalCos(6) = 9945
        Me.f_noDecimalCos(7) = 9925
        Me.f_noDecimalCos(8) = 9902
        Me.f_noDecimalCos(9) = 9876
        Me.f_noDecimalCos(10) = 9848
        Me.f_noDecimalCos(11) = 9816
        Me.f_noDecimalCos(12) = 9781
        Me.f_noDecimalCos(13) = 9743
        Me.f_noDecimalCos(14) = 9702
        Me.f_noDecimalCos(15) = 9659
        Me.f_noDecimalCos(16) = 9612
        Me.f_noDecimalCos(17) = 9563
        Me.f_noDecimalCos(18) = 9510
        Me.f_noDecimalCos(19) = 9455
        Me.f_noDecimalCos(20) = 9396
        Me.f_noDecimalCos(21) = 9335
        Me.f_noDecimalCos(22) = 9271
        Me.f_noDecimalCos(23) = 9205
        Me.f_noDecimalCos(24) = 9135
        Me.f_noDecimalCos(25) = 9063
        Me.f_noDecimalCos(26) = 8987
        Me.f_noDecimalCos(27) = 8910
        Me.f_noDecimalCos(28) = 8829
        Me.f_noDecimalCos(29) = 8746
        Me.f_noDecimalCos(30) = 8660
        Me.f_noDecimalCos(31) = 8571
        Me.f_noDecimalCos(32) = 8480
        Me.f_noDecimalCos(33) = 8386
        Me.f_noDecimalCos(34) = 8290
        Me.f_noDecimalCos(35) = 8191
        Me.f_noDecimalCos(36) = 8090
        Me.f_noDecimalCos(37) = 7986
        Me.f_noDecimalCos(38) = 7880
        Me.f_noDecimalCos(39) = 7771
        Me.f_noDecimalCos(40) = 7660
        Me.f_noDecimalCos(41) = 7547
        Me.f_noDecimalCos(42) = 7431
        Me.f_noDecimalCos(43) = 7313
        Me.f_noDecimalCos(44) = 7193
        Me.f_noDecimalCos(45) = 7071
        Me.f_noDecimalCos(46) = 6946
        Me.f_noDecimalCos(47) = 6819
        Me.f_noDecimalCos(48) = 6691
        Me.f_noDecimalCos(49) = 6560
        Me.f_noDecimalCos(50) = 6427
        Me.f_noDecimalCos(51) = 6293
        Me.f_noDecimalCos(52) = 6156
        Me.f_noDecimalCos(53) = 6018
        Me.f_noDecimalCos(54) = 5877
        Me.f_noDecimalCos(55) = 5735
        Me.f_noDecimalCos(56) = 5591
        Me.f_noDecimalCos(57) = 5446
        Me.f_noDecimalCos(58) = 5299
        Me.f_noDecimalCos(59) = 5150
        Me.f_noDecimalCos(60) = 5000
        Me.f_noDecimalCos(61) = 4848
        Me.f_noDecimalCos(62) = 4694
        Me.f_noDecimalCos(63) = 4539
        Me.f_noDecimalCos(64) = 4383
        Me.f_noDecimalCos(65) = 4226
        Me.f_noDecimalCos(66) = 4067
        Me.f_noDecimalCos(67) = 3907
        Me.f_noDecimalCos(68) = 3746
        Me.f_noDecimalCos(69) = 3583
        Me.f_noDecimalCos(70) = 3420
        Me.f_noDecimalCos(71) = 3255
        Me.f_noDecimalCos(72) = 3090
        Me.f_noDecimalCos(73) = 2923
        Me.f_noDecimalCos(74) = 2756
        Me.f_noDecimalCos(75) = 2588
        Me.f_noDecimalCos(76) = 2419
        Me.f_noDecimalCos(77) = 2249
        Me.f_noDecimalCos(78) = 2079
        Me.f_noDecimalCos(79) = 1908
        Me.f_noDecimalCos(80) = 1736
        Me.f_noDecimalCos(81) = 1564
        Me.f_noDecimalCos(82) = 1391
        Me.f_noDecimalCos(83) = 1218
        Me.f_noDecimalCos(84) = 1045
        Me.f_noDecimalCos(85) = 871
        Me.f_noDecimalCos(86) = 697
        Me.f_noDecimalCos(87) = 523
        Me.f_noDecimalCos(88) = 348
        Me.f_noDecimalCos(89) = 174
        Me.f_noDecimalCos(90) = 0
        Me.f_noDecimalCos(91) = -174
        Me.f_noDecimalCos(92) = -348
        Me.f_noDecimalCos(93) = -523
        Me.f_noDecimalCos(94) = -697
        Me.f_noDecimalCos(95) = -871
        Me.f_noDecimalCos(96) = -1045
        Me.f_noDecimalCos(97) = -1218
        Me.f_noDecimalCos(98) = -1391
        Me.f_noDecimalCos(99) = -1564
        Me.f_noDecimalCos(100) = -1736
        Me.f_noDecimalCos(101) = -1908
        Me.f_noDecimalCos(102) = -2079
        Me.f_noDecimalCos(103) = -2249
        Me.f_noDecimalCos(104) = -2419
        Me.f_noDecimalCos(105) = -2588
        Me.f_noDecimalCos(106) = -2756
        Me.f_noDecimalCos(107) = -2923
        Me.f_noDecimalCos(108) = -3090
        Me.f_noDecimalCos(109) = -3255
        Me.f_noDecimalCos(110) = -3420
        Me.f_noDecimalCos(111) = -3583
        Me.f_noDecimalCos(112) = -3746
        Me.f_noDecimalCos(113) = -3907
        Me.f_noDecimalCos(114) = -4067
        Me.f_noDecimalCos(115) = -4226
        Me.f_noDecimalCos(116) = -4383
        Me.f_noDecimalCos(117) = -4539
        Me.f_noDecimalCos(118) = -4694
        Me.f_noDecimalCos(119) = -4848
        Me.f_noDecimalCos(120) = -4999
        Me.f_noDecimalCos(121) = -5150
        Me.f_noDecimalCos(122) = -5299
        Me.f_noDecimalCos(123) = -5446
        Me.f_noDecimalCos(124) = -5591
        Me.f_noDecimalCos(125) = -5735
        Me.f_noDecimalCos(126) = -5877
        Me.f_noDecimalCos(127) = -6018
        Me.f_noDecimalCos(128) = -6156
        Me.f_noDecimalCos(129) = -6293
        Me.f_noDecimalCos(130) = -6427
        Me.f_noDecimalCos(131) = -6560
        Me.f_noDecimalCos(132) = -6691
        Me.f_noDecimalCos(133) = -6819
        Me.f_noDecimalCos(134) = -6946
        Me.f_noDecimalCos(135) = -7071
        Me.f_noDecimalCos(136) = -7193
        Me.f_noDecimalCos(137) = -7313
        Me.f_noDecimalCos(138) = -7431
        Me.f_noDecimalCos(139) = -7547
        Me.f_noDecimalCos(140) = -7660
        Me.f_noDecimalCos(141) = -7771
        Me.f_noDecimalCos(142) = -7880
        Me.f_noDecimalCos(143) = -7986
        Me.f_noDecimalCos(144) = -8090
        Me.f_noDecimalCos(145) = -8191
        Me.f_noDecimalCos(146) = -8290
        Me.f_noDecimalCos(147) = -8386
        Me.f_noDecimalCos(148) = -8480
        Me.f_noDecimalCos(149) = -8571
        Me.f_noDecimalCos(150) = -8660
        Me.f_noDecimalCos(151) = -8746
        Me.f_noDecimalCos(152) = -8829
        Me.f_noDecimalCos(153) = -8910
        Me.f_noDecimalCos(154) = -8987
        Me.f_noDecimalCos(155) = -9063
        Me.f_noDecimalCos(156) = -9135
        Me.f_noDecimalCos(157) = -9205
        Me.f_noDecimalCos(158) = -9271
        Me.f_noDecimalCos(159) = -9335
        Me.f_noDecimalCos(160) = -9396
        Me.f_noDecimalCos(161) = -9455
        Me.f_noDecimalCos(162) = -9510
        Me.f_noDecimalCos(163) = -9563
        Me.f_noDecimalCos(164) = -9612
        Me.f_noDecimalCos(165) = -9659
        Me.f_noDecimalCos(166) = -9702
        Me.f_noDecimalCos(167) = -9743
        Me.f_noDecimalCos(168) = -9781
        Me.f_noDecimalCos(169) = -9816
        Me.f_noDecimalCos(170) = -9848
        Me.f_noDecimalCos(171) = -9876
        Me.f_noDecimalCos(172) = -9902
        Me.f_noDecimalCos(173) = -9925
        Me.f_noDecimalCos(174) = -9945
        Me.f_noDecimalCos(175) = -9961
        Me.f_noDecimalCos(176) = -9975
        Me.f_noDecimalCos(177) = -9986
        Me.f_noDecimalCos(178) = -9993
        Me.f_noDecimalCos(179) = -9998
        Me.f_noDecimalCos(180) = -10000
        Me.f_noDecimalCos(181) = -9998
        Me.f_noDecimalCos(182) = -9993
        Me.f_noDecimalCos(183) = -9986
        Me.f_noDecimalCos(184) = -9975
        Me.f_noDecimalCos(185) = -9961
        Me.f_noDecimalCos(186) = -9945
        Me.f_noDecimalCos(187) = -9925
        Me.f_noDecimalCos(188) = -9902
        Me.f_noDecimalCos(189) = -9876
        Me.f_noDecimalCos(190) = -9848
        Me.f_noDecimalCos(191) = -9816
        Me.f_noDecimalCos(192) = -9781
        Me.f_noDecimalCos(193) = -9743
        Me.f_noDecimalCos(194) = -9702
        Me.f_noDecimalCos(195) = -9659
        Me.f_noDecimalCos(196) = -9612
        Me.f_noDecimalCos(197) = -9563
        Me.f_noDecimalCos(198) = -9510
        Me.f_noDecimalCos(199) = -9455
        Me.f_noDecimalCos(200) = -9396
        Me.f_noDecimalCos(201) = -9335
        Me.f_noDecimalCos(202) = -9271
        Me.f_noDecimalCos(203) = -9205
        Me.f_noDecimalCos(204) = -9135
        Me.f_noDecimalCos(205) = -9063
        Me.f_noDecimalCos(206) = -8987
        Me.f_noDecimalCos(207) = -8910
        Me.f_noDecimalCos(208) = -8829
        Me.f_noDecimalCos(209) = -8746
        Me.f_noDecimalCos(210) = -8660
        Me.f_noDecimalCos(211) = -8571
        Me.f_noDecimalCos(212) = -8480
        Me.f_noDecimalCos(213) = -8386
        Me.f_noDecimalCos(214) = -8290
        Me.f_noDecimalCos(215) = -8191
        Me.f_noDecimalCos(216) = -8090
        Me.f_noDecimalCos(217) = -7986
        Me.f_noDecimalCos(218) = -7880
        Me.f_noDecimalCos(219) = -7771
        Me.f_noDecimalCos(220) = -7660
        Me.f_noDecimalCos(221) = -7547
        Me.f_noDecimalCos(222) = -7431
        Me.f_noDecimalCos(223) = -7313
        Me.f_noDecimalCos(224) = -7193
        Me.f_noDecimalCos(225) = -7071
        Me.f_noDecimalCos(226) = -6946
        Me.f_noDecimalCos(227) = -6819
        Me.f_noDecimalCos(228) = -6691
        Me.f_noDecimalCos(229) = -6560
        Me.f_noDecimalCos(230) = -6427
        Me.f_noDecimalCos(231) = -6293
        Me.f_noDecimalCos(232) = -6156
        Me.f_noDecimalCos(233) = -6018
        Me.f_noDecimalCos(234) = -5877
        Me.f_noDecimalCos(235) = -5735
        Me.f_noDecimalCos(236) = -5591
        Me.f_noDecimalCos(237) = -5446
        Me.f_noDecimalCos(238) = -5299
        Me.f_noDecimalCos(239) = -5150
        Me.f_noDecimalCos(240) = -5000
        Me.f_noDecimalCos(241) = -4848
        Me.f_noDecimalCos(242) = -4694
        Me.f_noDecimalCos(243) = -4539
        Me.f_noDecimalCos(244) = -4383
        Me.f_noDecimalCos(245) = -4226
        Me.f_noDecimalCos(246) = -4067
        Me.f_noDecimalCos(247) = -3907
        Me.f_noDecimalCos(248) = -3746
        Me.f_noDecimalCos(249) = -3583
        Me.f_noDecimalCos(250) = -3420
        Me.f_noDecimalCos(251) = -3255
        Me.f_noDecimalCos(252) = -3090
        Me.f_noDecimalCos(253) = -2923
        Me.f_noDecimalCos(254) = -2756
        Me.f_noDecimalCos(255) = -2588
        Me.f_noDecimalCos(256) = -2419
        Me.f_noDecimalCos(257) = -2249
        Me.f_noDecimalCos(258) = -2079
        Me.f_noDecimalCos(259) = -1908
        Me.f_noDecimalCos(260) = -1736
        Me.f_noDecimalCos(261) = -1564
        Me.f_noDecimalCos(262) = -1391
        Me.f_noDecimalCos(263) = -1218
        Me.f_noDecimalCos(264) = -1045
        Me.f_noDecimalCos(265) = -871
        Me.f_noDecimalCos(266) = -697
        Me.f_noDecimalCos(267) = -523
        Me.f_noDecimalCos(268) = -348
        Me.f_noDecimalCos(269) = -174
        Me.f_noDecimalCos(270) = 0
        Me.f_noDecimalCos(271) = 174
        Me.f_noDecimalCos(272) = 348
        Me.f_noDecimalCos(273) = 523
        Me.f_noDecimalCos(274) = 697
        Me.f_noDecimalCos(275) = 871
        Me.f_noDecimalCos(276) = 1045
        Me.f_noDecimalCos(277) = 1218
        Me.f_noDecimalCos(278) = 1391
        Me.f_noDecimalCos(279) = 1564
        Me.f_noDecimalCos(280) = 1736
        Me.f_noDecimalCos(281) = 1908
        Me.f_noDecimalCos(282) = 2079
        Me.f_noDecimalCos(283) = 2249
        Me.f_noDecimalCos(284) = 2419
        Me.f_noDecimalCos(285) = 2588
        Me.f_noDecimalCos(286) = 2756
        Me.f_noDecimalCos(287) = 2923
        Me.f_noDecimalCos(288) = 3090
        Me.f_noDecimalCos(289) = 3255
        Me.f_noDecimalCos(290) = 3420
        Me.f_noDecimalCos(291) = 3583
        Me.f_noDecimalCos(292) = 3746
        Me.f_noDecimalCos(293) = 3907
        Me.f_noDecimalCos(294) = 4067
        Me.f_noDecimalCos(295) = 4226
        Me.f_noDecimalCos(296) = 4383
        Me.f_noDecimalCos(297) = 4539
        Me.f_noDecimalCos(298) = 4694
        Me.f_noDecimalCos(299) = 4848
        Me.f_noDecimalCos(300) = 5000
        Me.f_noDecimalCos(301) = 5150
        Me.f_noDecimalCos(302) = 5299
        Me.f_noDecimalCos(303) = 5446
        Me.f_noDecimalCos(304) = 5591
        Me.f_noDecimalCos(305) = 5735
        Me.f_noDecimalCos(306) = 5877
        Me.f_noDecimalCos(307) = 6018
        Me.f_noDecimalCos(308) = 6156
        Me.f_noDecimalCos(309) = 6293
        Me.f_noDecimalCos(310) = 6427
        Me.f_noDecimalCos(311) = 6560
        Me.f_noDecimalCos(312) = 6691
        Me.f_noDecimalCos(313) = 6819
        Me.f_noDecimalCos(314) = 6946
        Me.f_noDecimalCos(315) = 7071
        Me.f_noDecimalCos(316) = 7193
        Me.f_noDecimalCos(317) = 7313
        Me.f_noDecimalCos(318) = 7431
        Me.f_noDecimalCos(319) = 7547
        Me.f_noDecimalCos(320) = 7660
        Me.f_noDecimalCos(321) = 7771
        Me.f_noDecimalCos(322) = 7880
        Me.f_noDecimalCos(323) = 7986
        Me.f_noDecimalCos(324) = 8090
        Me.f_noDecimalCos(325) = 8191
        Me.f_noDecimalCos(326) = 8290
        Me.f_noDecimalCos(327) = 8386
        Me.f_noDecimalCos(328) = 8480
        Me.f_noDecimalCos(329) = 8571
        Me.f_noDecimalCos(330) = 8660
        Me.f_noDecimalCos(331) = 8746
        Me.f_noDecimalCos(332) = 8829
        Me.f_noDecimalCos(333) = 8910
        Me.f_noDecimalCos(334) = 8987
        Me.f_noDecimalCos(335) = 9063
        Me.f_noDecimalCos(336) = 9135
        Me.f_noDecimalCos(337) = 9205
        Me.f_noDecimalCos(338) = 9271
        Me.f_noDecimalCos(339) = 9335
        Me.f_noDecimalCos(340) = 9396
        Me.f_noDecimalCos(341) = 9455
        Me.f_noDecimalCos(342) = 9510
        Me.f_noDecimalCos(343) = 9563
        Me.f_noDecimalCos(344) = 9612
        Me.f_noDecimalCos(345) = 9659
        Me.f_noDecimalCos(346) = 9702
        Me.f_noDecimalCos(347) = 9743
        Me.f_noDecimalCos(348) = 9781
        Me.f_noDecimalCos(349) = 9816
        Me.f_noDecimalCos(350) = 9848
        Me.f_noDecimalCos(351) = 9876
        Me.f_noDecimalCos(352) = 9902
        Me.f_noDecimalCos(353) = 9925
        Me.f_noDecimalCos(354) = 9945
        Me.f_noDecimalCos(355) = 9961
        Me.f_noDecimalCos(356) = 9975
        Me.f_noDecimalCos(357) = 9986
        Me.f_noDecimalCos(358) = 9993
        Me.f_noDecimalCos(359) = 9998
        Me.f_noDecimalTan(0) = 0
        Me.f_noDecimalTan(1) = 174
        Me.f_noDecimalTan(2) = 349
        Me.f_noDecimalTan(3) = 524
        Me.f_noDecimalTan(4) = 699
        Me.f_noDecimalTan(5) = 874
        Me.f_noDecimalTan(6) = 1051
        Me.f_noDecimalTan(7) = 1227
        Me.f_noDecimalTan(8) = 1405
        Me.f_noDecimalTan(9) = 1583
        Me.f_noDecimalTan(10) = 1763
        Me.f_noDecimalTan(11) = 1943
        Me.f_noDecimalTan(12) = 2125
        Me.f_noDecimalTan(13) = 2308
        Me.f_noDecimalTan(14) = 2493
        Me.f_noDecimalTan(15) = 2679
        Me.f_noDecimalTan(16) = 2867
        Me.f_noDecimalTan(17) = 3057
        Me.f_noDecimalTan(18) = 3249
        Me.f_noDecimalTan(19) = 3443
        Me.f_noDecimalTan(20) = 3639
        Me.f_noDecimalTan(21) = 3838
        Me.f_noDecimalTan(22) = 4040
        Me.f_noDecimalTan(23) = 4244
        Me.f_noDecimalTan(24) = 4452
        Me.f_noDecimalTan(25) = 4663
        Me.f_noDecimalTan(26) = 4877
        Me.f_noDecimalTan(27) = 5095
        Me.f_noDecimalTan(28) = 5317
        Me.f_noDecimalTan(29) = 5543
        Me.f_noDecimalTan(30) = 5773
        Me.f_noDecimalTan(31) = 6008
        Me.f_noDecimalTan(32) = 6248
        Me.f_noDecimalTan(33) = 6494
        Me.f_noDecimalTan(34) = 6745
        Me.f_noDecimalTan(35) = 7002
        Me.f_noDecimalTan(36) = 7265
        Me.f_noDecimalTan(37) = 7535
        Me.f_noDecimalTan(38) = 7812
        Me.f_noDecimalTan(39) = 8097
        Me.f_noDecimalTan(40) = 8390
        Me.f_noDecimalTan(41) = 8692
        Me.f_noDecimalTan(42) = 9004
        Me.f_noDecimalTan(43) = 9325
        Me.f_noDecimalTan(44) = 9656
        Me.f_noDecimalTan(45) = 9999
        Me.f_noDecimalTan(46) = 10355
        Me.f_noDecimalTan(47) = 10723
        Me.f_noDecimalTan(48) = 11106
        Me.f_noDecimalTan(49) = 11503
        Me.f_noDecimalTan(50) = 11917
        Me.f_noDecimalTan(51) = 12348
        Me.f_noDecimalTan(52) = 12799
        Me.f_noDecimalTan(53) = 13270
        Me.f_noDecimalTan(54) = 13763
        Me.f_noDecimalTan(55) = 14281
        Me.f_noDecimalTan(56) = 14825
        Me.f_noDecimalTan(57) = 15398
        Me.f_noDecimalTan(58) = 16003
        Me.f_noDecimalTan(59) = 16642
        Me.f_noDecimalTan(60) = 17320
        Me.f_noDecimalTan(61) = 18040
        Me.f_noDecimalTan(62) = 18807
        Me.f_noDecimalTan(63) = 19626
        Me.f_noDecimalTan(64) = 20503
        Me.f_noDecimalTan(65) = 21445
        Me.f_noDecimalTan(66) = 22460
        Me.f_noDecimalTan(67) = 23558
        Me.f_noDecimalTan(68) = 24750
        Me.f_noDecimalTan(69) = 26050
        Me.f_noDecimalTan(70) = 27474
        Me.f_noDecimalTan(71) = 29042
        Me.f_noDecimalTan(72) = 30776
        Me.f_noDecimalTan(73) = 32708
        Me.f_noDecimalTan(74) = 34874
        Me.f_noDecimalTan(75) = 37320
        Me.f_noDecimalTan(76) = 40107
        Me.f_noDecimalTan(77) = 43314
        Me.f_noDecimalTan(78) = 47046
        Me.f_noDecimalTan(79) = 51445
        Me.f_noDecimalTan(80) = 56712
        Me.f_noDecimalTan(81) = 63137
        Me.f_noDecimalTan(82) = 71153
        Me.f_noDecimalTan(83) = 81443
        Me.f_noDecimalTan(84) = 95143
        Me.f_noDecimalTan(85) = 114300
        Me.f_noDecimalTan(86) = 143006
        Me.f_noDecimalTan(87) = 190811
        Me.f_noDecimalTan(88) = 286362
        Me.f_noDecimalTan(89) = 572899
        Me.f_noDecimalTan(90) = MAX_VALUE
        Me.f_noDecimalTan(91) = -572899
        Me.f_noDecimalTan(92) = -286362
        Me.f_noDecimalTan(93) = -190811
        Me.f_noDecimalTan(94) = -143006
        Me.f_noDecimalTan(95) = -114300
        Me.f_noDecimalTan(96) = -95143
        Me.f_noDecimalTan(97) = -81443
        Me.f_noDecimalTan(98) = -71153
        Me.f_noDecimalTan(99) = -63137
        Me.f_noDecimalTan(100) = -56712
        Me.f_noDecimalTan(101) = -51445
        Me.f_noDecimalTan(102) = -47046
        Me.f_noDecimalTan(103) = -43314
        Me.f_noDecimalTan(104) = -40107
        Me.f_noDecimalTan(105) = -37320
        Me.f_noDecimalTan(106) = -34874
        Me.f_noDecimalTan(107) = -32708
        Me.f_noDecimalTan(108) = -30776
        Me.f_noDecimalTan(109) = -29042
        Me.f_noDecimalTan(110) = -27474
        Me.f_noDecimalTan(111) = -26050
        Me.f_noDecimalTan(112) = -24750
        Me.f_noDecimalTan(113) = -23558
        Me.f_noDecimalTan(114) = -22460
        Me.f_noDecimalTan(115) = -21445
        Me.f_noDecimalTan(116) = -20503
        Me.f_noDecimalTan(117) = -19626
        Me.f_noDecimalTan(118) = -18807
        Me.f_noDecimalTan(119) = -18040
        Me.f_noDecimalTan(120) = -17320
        Me.f_noDecimalTan(121) = -16642
        Me.f_noDecimalTan(122) = -16003
        Me.f_noDecimalTan(123) = -15398
        Me.f_noDecimalTan(124) = -14825
        Me.f_noDecimalTan(125) = -14281
        Me.f_noDecimalTan(126) = -13763
        Me.f_noDecimalTan(127) = -13270
        Me.f_noDecimalTan(128) = -12799
        Me.f_noDecimalTan(129) = -12348
        Me.f_noDecimalTan(130) = -11917
        Me.f_noDecimalTan(131) = -11503
        Me.f_noDecimalTan(132) = -11106
        Me.f_noDecimalTan(133) = -10723
        Me.f_noDecimalTan(134) = -10355
        Me.f_noDecimalTan(135) = -10000
        Me.f_noDecimalTan(136) = -9656
        Me.f_noDecimalTan(137) = -9325
        Me.f_noDecimalTan(138) = -9004
        Me.f_noDecimalTan(139) = -8692
        Me.f_noDecimalTan(140) = -8390
        Me.f_noDecimalTan(141) = -8097
        Me.f_noDecimalTan(142) = -7812
        Me.f_noDecimalTan(143) = -7535
        Me.f_noDecimalTan(144) = -7265
        Me.f_noDecimalTan(145) = -7002
        Me.f_noDecimalTan(146) = -6745
        Me.f_noDecimalTan(147) = -6494
        Me.f_noDecimalTan(148) = -6248
        Me.f_noDecimalTan(149) = -6008
        Me.f_noDecimalTan(150) = -5773
        Me.f_noDecimalTan(151) = -5543
        Me.f_noDecimalTan(152) = -5317
        Me.f_noDecimalTan(153) = -5095
        Me.f_noDecimalTan(154) = -4877
        Me.f_noDecimalTan(155) = -4663
        Me.f_noDecimalTan(156) = -4452
        Me.f_noDecimalTan(157) = -4244
        Me.f_noDecimalTan(158) = -4040
        Me.f_noDecimalTan(159) = -3838
        Me.f_noDecimalTan(160) = -3639
        Me.f_noDecimalTan(161) = -3443
        Me.f_noDecimalTan(162) = -3249
        Me.f_noDecimalTan(163) = -3057
        Me.f_noDecimalTan(164) = -2867
        Me.f_noDecimalTan(165) = -2679
        Me.f_noDecimalTan(166) = -2493
        Me.f_noDecimalTan(167) = -2308
        Me.f_noDecimalTan(168) = -2125
        Me.f_noDecimalTan(169) = -1943
        Me.f_noDecimalTan(170) = -1763
        Me.f_noDecimalTan(171) = -1583
        Me.f_noDecimalTan(172) = -1405
        Me.f_noDecimalTan(173) = -1227
        Me.f_noDecimalTan(174) = -1051
        Me.f_noDecimalTan(175) = -874
        Me.f_noDecimalTan(176) = -699
        Me.f_noDecimalTan(177) = -524
        Me.f_noDecimalTan(178) = -349
        Me.f_noDecimalTan(179) = -174
        Me.f_noDecimalTan(180) = 0
        Me.f_noDecimalTan(181) = 174
        Me.f_noDecimalTan(182) = 349
        Me.f_noDecimalTan(183) = 524
        Me.f_noDecimalTan(184) = 699
        Me.f_noDecimalTan(185) = 874
        Me.f_noDecimalTan(186) = 1051
        Me.f_noDecimalTan(187) = 1227
        Me.f_noDecimalTan(188) = 1405
        Me.f_noDecimalTan(189) = 1583
        Me.f_noDecimalTan(190) = 1763
        Me.f_noDecimalTan(191) = 1943
        Me.f_noDecimalTan(192) = 2125
        Me.f_noDecimalTan(193) = 2308
        Me.f_noDecimalTan(194) = 2493
        Me.f_noDecimalTan(195) = 2679
        Me.f_noDecimalTan(196) = 2867
        Me.f_noDecimalTan(197) = 3057
        Me.f_noDecimalTan(198) = 3249
        Me.f_noDecimalTan(199) = 3443
        Me.f_noDecimalTan(200) = 3639
        Me.f_noDecimalTan(201) = 3838
        Me.f_noDecimalTan(202) = 4040
        Me.f_noDecimalTan(203) = 4244
        Me.f_noDecimalTan(204) = 4452
        Me.f_noDecimalTan(205) = 4663
        Me.f_noDecimalTan(206) = 4877
        Me.f_noDecimalTan(207) = 5095
        Me.f_noDecimalTan(208) = 5317
        Me.f_noDecimalTan(209) = 5543
        Me.f_noDecimalTan(210) = 5773
        Me.f_noDecimalTan(211) = 6008
        Me.f_noDecimalTan(212) = 6248
        Me.f_noDecimalTan(213) = 6494
        Me.f_noDecimalTan(214) = 6745
        Me.f_noDecimalTan(215) = 7002
        Me.f_noDecimalTan(216) = 7265
        Me.f_noDecimalTan(217) = 7535
        Me.f_noDecimalTan(218) = 7812
        Me.f_noDecimalTan(219) = 8097
        Me.f_noDecimalTan(220) = 8390
        Me.f_noDecimalTan(221) = 8692
        Me.f_noDecimalTan(222) = 9004
        Me.f_noDecimalTan(223) = 9325
        Me.f_noDecimalTan(224) = 9656
        Me.f_noDecimalTan(225) = 9999
        Me.f_noDecimalTan(226) = 10355
        Me.f_noDecimalTan(227) = 10723
        Me.f_noDecimalTan(228) = 11106
        Me.f_noDecimalTan(229) = 11503
        Me.f_noDecimalTan(230) = 11917
        Me.f_noDecimalTan(231) = 12348
        Me.f_noDecimalTan(232) = 12799
        Me.f_noDecimalTan(233) = 13270
        Me.f_noDecimalTan(234) = 13763
        Me.f_noDecimalTan(235) = 14281
        Me.f_noDecimalTan(236) = 14825
        Me.f_noDecimalTan(237) = 15398
        Me.f_noDecimalTan(238) = 16003
        Me.f_noDecimalTan(239) = 16642
        Me.f_noDecimalTan(240) = 17320
        Me.f_noDecimalTan(241) = 18040
        Me.f_noDecimalTan(242) = 18807
        Me.f_noDecimalTan(243) = 19626
        Me.f_noDecimalTan(244) = 20503
        Me.f_noDecimalTan(245) = 21445
        Me.f_noDecimalTan(246) = 22460
        Me.f_noDecimalTan(247) = 23558
        Me.f_noDecimalTan(248) = 24750
        Me.f_noDecimalTan(249) = 26050
        Me.f_noDecimalTan(250) = 27474
        Me.f_noDecimalTan(251) = 29042
        Me.f_noDecimalTan(252) = 30776
        Me.f_noDecimalTan(253) = 32708
        Me.f_noDecimalTan(254) = 34874
        Me.f_noDecimalTan(255) = 37320
        Me.f_noDecimalTan(256) = 40107
        Me.f_noDecimalTan(257) = 43314
        Me.f_noDecimalTan(258) = 47046
        Me.f_noDecimalTan(259) = 51445
        Me.f_noDecimalTan(260) = 56712
        Me.f_noDecimalTan(261) = 63137
        Me.f_noDecimalTan(262) = 71153
        Me.f_noDecimalTan(263) = 81443
        Me.f_noDecimalTan(264) = 95143
        Me.f_noDecimalTan(265) = 114300
        Me.f_noDecimalTan(266) = 143006
        Me.f_noDecimalTan(267) = 190811
        Me.f_noDecimalTan(268) = 286362
        Me.f_noDecimalTan(269) = 572899
        Me.f_noDecimalTan(270) = MAX_VALUE
        Me.f_noDecimalTan(271) = -572899
        Me.f_noDecimalTan(272) = -286362
        Me.f_noDecimalTan(273) = -190811
        Me.f_noDecimalTan(274) = -143006
        Me.f_noDecimalTan(275) = -114300
        Me.f_noDecimalTan(276) = -95143
        Me.f_noDecimalTan(277) = -81443
        Me.f_noDecimalTan(278) = -71153
        Me.f_noDecimalTan(279) = -63137
        Me.f_noDecimalTan(280) = -56712
        Me.f_noDecimalTan(281) = -51445
        Me.f_noDecimalTan(282) = -47046
        Me.f_noDecimalTan(283) = -43314
        Me.f_noDecimalTan(284) = -40107
        Me.f_noDecimalTan(285) = -37320
        Me.f_noDecimalTan(286) = -34874
        Me.f_noDecimalTan(287) = -32708
        Me.f_noDecimalTan(288) = -30776
        Me.f_noDecimalTan(289) = -29042
        Me.f_noDecimalTan(290) = -27474
        Me.f_noDecimalTan(291) = -26050
        Me.f_noDecimalTan(292) = -24750
        Me.f_noDecimalTan(293) = -23558
        Me.f_noDecimalTan(294) = -22460
        Me.f_noDecimalTan(295) = -21445
        Me.f_noDecimalTan(296) = -20503
        Me.f_noDecimalTan(297) = -19626
        Me.f_noDecimalTan(298) = -18807
        Me.f_noDecimalTan(299) = -18040
        Me.f_noDecimalTan(300) = -17320
        Me.f_noDecimalTan(301) = -16642
        Me.f_noDecimalTan(302) = -16003
        Me.f_noDecimalTan(303) = -15398
        Me.f_noDecimalTan(304) = -14825
        Me.f_noDecimalTan(305) = -14281
        Me.f_noDecimalTan(306) = -13763
        Me.f_noDecimalTan(307) = -13270
        Me.f_noDecimalTan(308) = -12799
        Me.f_noDecimalTan(309) = -12348
        Me.f_noDecimalTan(310) = -11917
        Me.f_noDecimalTan(311) = -11503
        Me.f_noDecimalTan(312) = -11106
        Me.f_noDecimalTan(313) = -10723
        Me.f_noDecimalTan(314) = -10355
        Me.f_noDecimalTan(315) = -10000
        Me.f_noDecimalTan(316) = -9656
        Me.f_noDecimalTan(317) = -9325
        Me.f_noDecimalTan(318) = -9004
        Me.f_noDecimalTan(319) = -8692
        Me.f_noDecimalTan(320) = -8390
        Me.f_noDecimalTan(321) = -8097
        Me.f_noDecimalTan(322) = -7812
        Me.f_noDecimalTan(323) = -7535
        Me.f_noDecimalTan(324) = -7265
        Me.f_noDecimalTan(325) = -7002
        Me.f_noDecimalTan(326) = -6745
        Me.f_noDecimalTan(327) = -6494
        Me.f_noDecimalTan(328) = -6248
        Me.f_noDecimalTan(329) = -6008
        Me.f_noDecimalTan(330) = -5773
        Me.f_noDecimalTan(331) = -5543
        Me.f_noDecimalTan(332) = -5317
        Me.f_noDecimalTan(333) = -5095
        Me.f_noDecimalTan(334) = -4877
        Me.f_noDecimalTan(335) = -4663
        Me.f_noDecimalTan(336) = -4452
        Me.f_noDecimalTan(337) = -4244
        Me.f_noDecimalTan(338) = -4040
        Me.f_noDecimalTan(339) = -3838
        Me.f_noDecimalTan(340) = -3639
        Me.f_noDecimalTan(341) = -3443
        Me.f_noDecimalTan(342) = -3249
        Me.f_noDecimalTan(343) = -3057
        Me.f_noDecimalTan(344) = -2867
        Me.f_noDecimalTan(345) = -2679
        Me.f_noDecimalTan(346) = -2493
        Me.f_noDecimalTan(347) = -2308
        Me.f_noDecimalTan(348) = -2125
        Me.f_noDecimalTan(349) = -1943
        Me.f_noDecimalTan(350) = -1763
        Me.f_noDecimalTan(351) = -1583
        Me.f_noDecimalTan(352) = -1405
        Me.f_noDecimalTan(353) = -1227
        Me.f_noDecimalTan(354) = -1051
        Me.f_noDecimalTan(355) = -874
        Me.f_noDecimalTan(356) = -699
        Me.f_noDecimalTan(357) = -524
        Me.f_noDecimalTan(358) = -349
        Me.f_noDecimalTan(359) = -174
        Me.f_noDecimalTan(0) = -174
        End Sub
    

        Public Overridable Overloads Function sin(ByVal angle_ As Integer) As Long
        Return Me.f_noDecimalSin(angle_)
        End Function
    

        Public Overridable Overloads Function cos(ByVal angle_ As Integer) As Long
        Return Me.f_noDecimalCos(angle_)
        End Function
    

        Public Overridable Overloads Function tan(ByVal angle_ As Integer) As Long
        Return Me.f_noDecimalTan(angle_)
        End Function
    

        Public Overridable Overloads Function antiTan(ByVal dx As Integer, ByVal dy As Integer) As Short
        Dim MAX_VALUE As Long = (CLng(JInteger.f_MAX_VALUE))
        Dim MIN_VALUE As Long = (CLng(JInteger.f_MIN_VALUE))
        Dim ratio As Long = (MAX_VALUE - 1)
        If dy <> 0 Then
            Dim dxl As Long = (CLng(dx))
            ratio = (Me.f_SCALE * dxl) \ dy
            If (dx <= 0) AndAlso (dy < 0) Then
                ratio = Me.f_mathUtil.abslong(ratio)
            End If
        End If
        If ((dx >= 0) AndAlso (dy < 0)) Then
            If True Then
            Dim index As Integer = 180
            Do While index > 90
                If ratio <= Me.f_noDecimalTan(index) Then
                    If ratio > Me.f_noDecimalTan(index - 1) Then
                        Return (CShort(index))
                    ElseIf (Me.f_noDecimalTan(index - 1) = MAX_VALUE) AndAlso (ratio > MIN_VALUE) Then
                        Return (CShort(index))
                    End If
                End If
            jcontinue4:
                index -= 1
            Loop
            End If
            jbreak4:
        ElseIf ((dx < 0) AndAlso (dy <= 0)) Then
            If True Then
            Dim index As Integer = 270
            Do While index > 180
                If (ratio < Me.f_noDecimalTan(index)) AndAlso (ratio >= Me.f_noDecimalTan(index - 1)) Then
                    Return (CShort(index))
                End If
            jcontinue3:
                index -= 1
            Loop
            End If
            jbreak3:
        ElseIf ((dx < 0) AndAlso (dy > 0)) Then
            If True Then
            Dim index As Integer = (Me.f_noDecimalTan.Length - 1)
            Do While index > 270
                If ratio < Me.f_noDecimalTan(index) Then
                    If ratio >= Me.f_noDecimalTan(index - 1) Then
                        Return (CShort(index))
                    ElseIf (Me.f_noDecimalTan(index - 1) = MAX_VALUE) AndAlso (ratio >= MIN_VALUE) Then
                        Return (CShort(index))
                    End If
                End If
            jcontinue2:
                index -= 1
            Loop
            End If
            jbreak2:
        ElseIf ((dx >= 0) AndAlso (dy >= 0)) Then
            If True Then
            Dim index As Integer = 90
            Do While index > 0
                If (ratio < Me.f_noDecimalTan(index)) AndAlso (ratio >= Me.f_noDecimalTan(index - 1)) Then
                    Return (CShort(index))
                End If
            jcontinue1:
                index -= 1
            Loop
            End If
            jbreak1:
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Invalid Ratio: ")
        stringBuffer.appendlong(ratio)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(PositionStrings.getInstance().f_DX_LABEL)
        stringBuffer.appendint(dx)
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(PositionStrings.getInstance().f_DX_LABEL)
        stringBuffer.appendint(dy)
        Throw JR.toThrow(New JException(JR.toString(stringBuffer)))
        End Function
    

        Public Overridable Overloads Function antiTanDebug(ByVal screenX As Integer, ByVal screenY As Integer, ByVal targetX As Integer, ByVal targetY As Integer) As Short
        Dim METHOD_NAME As String = "antiTanDebug"
        Dim TARGET_ANGLE As String = " Targeting angle: "
        Dim stringMaker_ As StringMaker = New StringMaker()
        PreLogUtil.put(JR.toString(stringMaker_.append("screenX: ").appendint(screenX).append(" screenY: ").appendint(screenY).append(" targetX: ").appendint(targetX).append(" targetY: ").appendint(targetY)), Me, METHOD_NAME)
        Dim targetX2 As Integer = -(targetX)
        Dim targetY2 As Integer = -(targetY)
        Dim screenX2 As Integer = -(screenX)
        Dim screenY2 As Integer = -(screenY)
        Dim dx As Integer() = New Integer((4) - 1) {}
        dx(0) = (screenX - targetX)
        dx(1) = (screenX - targetX2)
        dx(2) = (screenX2 - targetX)
        dx(3) = (screenX2 - targetX2)
        Dim dy As Integer() = New Integer((4) - 1) {}
        dy(0) = (screenY - targetY)
        dy(1) = (screenY - targetY2)
        dy(2) = (screenY2 - targetY)
        dy(3) = (screenY2 - targetY2)
        Dim angleOfTarget As Short = 0S
        Dim angleFactory_ As AngleFactory = AngleFactory.getInstance()
        Dim angle_ As Angle = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < dx.Length
            If True Then
            Dim index2 As Integer = 0
            Do While index2 < dy.Length
                angleOfTarget = Me.antiTan(dx(index), dy(index2))
                angle_ = angleFactory_.getAt(CInt(angleOfTarget))
                stringMaker_.delete(0, stringMaker_.length())
                PreLogUtil.put(JR.toString(stringMaker_.append(CommonLabels.getInstance().f_INDEX_LABEL).appendint(index).append(" index2: ").appendint(index2).append(PositionStrings.getInstance().f_DX_LABEL).appendint(dx(index)).append(PositionStrings.getInstance().f_DY_LABEL).appendint(dy(index2)).append(TARGET_ANGLE).appendshort(angleOfTarget).append(CommonSeps.getInstance().f_EQUALS).appendshort(angle_.getValue())), Me, METHOD_NAME)
            jcontinue6:
                index2 += 1
            Loop
            End If
            jbreak6:
        jcontinue5:
            index += 1
        Loop
        End If
        jbreak5:
        angleOfTarget = Me.antiTan(dx(0), dy(0))
        Return angleOfTarget
        End Function
    End Class

End Namespace

