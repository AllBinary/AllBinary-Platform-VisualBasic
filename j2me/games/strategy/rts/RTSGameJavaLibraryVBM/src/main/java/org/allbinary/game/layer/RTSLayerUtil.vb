' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSLayerUtil
        Public f_logUtil As LogUtil
        Public f_groupCommonFactory As GroupCommonFactory
        Public f_MAX_RELOAD_TIME As Long
        Public Shared f_instance As RTSLayerUtil

        Shared Sub New()
            RTSLayerUtil.f_instance = New RTSLayerUtil()
        End Sub

        Public Sub New()
            Me.jfields_RTSLayerUtil()
        End Sub

        Private Sub jfields_RTSLayerUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_groupCommonFactory = GroupCommonFactory.getInstance()
            Me.f_MAX_RELOAD_TIME = (CLng(JInteger.f_MAX_VALUE)) \ 100000
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSLayerUtil
        Return RTSLayerUtil.f_instance
        End Function
    

        Public Overloads Function createWeaponProperties(ByVal weaponProperties_ As WeaponProperties, ByVal currentLevel As Integer, ByVal lastLevel As Integer) As WeaponProperties
        Dim reloadTime As Long = weaponProperties_.getReloadTime()
        If lastLevel > currentLevel Then
            reloadTime = reloadTime + 50
        ElseIf lastLevel < currentLevel Then
            reloadTime = reloadTime - 50
        End If
        Dim newWeaponProperties As WeaponProperties = New WeaponProperties(reloadTime, weaponProperties_.getTargetingTime(), weaponProperties_.getSpeed().getUnscaled(), (weaponProperties_.getDamage() \ lastLevel) * currentLevel, weaponProperties_.getDissipation())
        Return newWeaponProperties
        End Function
    

        Public Overridable Overloads Sub downgrade(ByVal rtsLayer_ As RTSLayer)
        rtsLayer_.setLevel(rtsLayer_.getLevel() - 1)
        Dim partInterfaceArray As PartInterface() = rtsLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface_ As BasicWeaponPart = Nothing
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            partInterface_ = CType(partInterfaceArray(index), BasicWeaponPart)
            partInterface_.setWeaponProperties(Me.createWeaponProperties(partInterface_.getWeaponProperties(), rtsLayer_.getLevel(), rtsLayer_.getLevel() + 1))
        jcontinue1:
        Loop
        End If
        jbreak1:
        rtsLayer_.[select]()
        End Sub
    

        Public Overridable Overloads Sub upgrade(ByVal rtsLayer_ As RTSLayer)
        rtsLayer_.setLevel(rtsLayer_.getLevel() + 1)
        Dim partInterfaceArray As PartInterface() = rtsLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface_ As BasicWeaponPart = Nothing
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            partInterface_ = CType(partInterfaceArray(index), BasicWeaponPart)
            partInterface_.setWeaponProperties(Me.createWeaponProperties(partInterface_.getWeaponProperties(), rtsLayer_.getLevel(), rtsLayer_.getLevel() - 1))
        jcontinue2:
        Loop
        End If
        jbreak2:
        rtsLayer_.[select]()
        End Sub
    

        Public Overridable Overloads Function getCostExponential(ByVal cost As Long) As Long
        Return (((cost * cost) * cost) \ (cost * 1000))
        End Function
    

        Public Overloads Function getWeaponPropertiesCost(ByVal weaponProperties_ As WeaponProperties) As Integer
        Dim cost As Long = ((weaponProperties_.getDamage() + weaponProperties_.getRange()) + ((Me.f_MAX_RELOAD_TIME \ weaponProperties_.getReloadTime()) >> 1))
        cost = Me.getCostExponential(cost)
        Return CInt(cost)
        End Function
    

        Public Overridable Overloads Function getCost(ByVal rtsLayer_ As RTSLayer) As Integer
        Dim total As Integer = 0
        Dim partInterfaceArray As PartInterface() = rtsLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface_ As BasicWeaponPart = Nothing
        Dim weaponProperties_ As WeaponProperties = Nothing
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface_ = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties_ = partInterface_.getWeaponProperties()
            total = total + Me.getWeaponPropertiesCost(weaponProperties_)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return total
        End Function
    

        Public Overridable Overloads Function getDowngradeCost(ByVal rtsLayer_ As RTSLayer) As Integer
        Dim partInterfaceArray As PartInterface() = rtsLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim downgradeCost As Integer = 0
        Dim partInterface_ As BasicWeaponPart = Nothing
        Dim weaponProperties_ As WeaponProperties = Nothing
        Dim downgradeWeaponCost As Integer = 0
        Dim currentWeaponCost As Integer = 0
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface_ = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties_ = partInterface_.getWeaponProperties()
            downgradeWeaponCost = Me.getWeaponPropertiesCost(Me.createWeaponProperties(weaponProperties_, rtsLayer_.getLevel() - 1, rtsLayer_.getLevel()))
            currentWeaponCost = Me.getWeaponPropertiesCost(weaponProperties_)
            downgradeCost = downgradeCost + (currentWeaponCost - downgradeWeaponCost)
        jcontinue4:
            index -= 1
        Loop
        End If
        jbreak4:
        downgradeCost = (downgradeCost * 9) \ 10
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Total Cost: ").appendint(downgradeCost)), Me, "getDowngradeCost")
        Return downgradeCost
        End Function
    

        Public Overridable Overloads Function getUpgradeCost(ByVal rtsLayer_ As RTSLayer) As Integer
        Dim upgradeCost As Integer = 0
        Dim partInterfaceArray As PartInterface() = rtsLayer_.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface_ As BasicWeaponPart = Nothing
        Dim weaponProperties_ As WeaponProperties = Nothing
        Dim upgradedWeaponCost As Integer = 0
        Dim currentWeaponCost As Integer = 0
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface_ = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties_ = partInterface_.getWeaponProperties()
            upgradedWeaponCost = Me.getWeaponPropertiesCost(Me.createWeaponProperties(weaponProperties_, rtsLayer_.getLevel() + 1, rtsLayer_.getLevel()))
            currentWeaponCost = Me.getWeaponPropertiesCost(weaponProperties_)
            upgradeCost = upgradeCost + (upgradedWeaponCost - currentWeaponCost)
        jcontinue5:
            index -= 1
        Loop
        End If
        jbreak5:
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Total Cost: ").appendint(upgradeCost)), Me, "getUpgradeCost")
        Return upgradeCost
        End Function
    

        Public Overloads Sub destroyAndClear(ByVal list As BasicArrayList)
        Dim rtsLayer_ As RTSLayer = Nothing
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            rtsLayer_ = CType(list.[get](index), RTSLayer)
            rtsLayer_.setDestroyed(True)
        jcontinue6:
            index -= 1
        Loop
        End If
        jbreak6:
        list.clear()
        End Sub
    

        Public Overloads Function createFakeRTSLayerHashtable(ByVal baseRaceTrackGeographicMap_ As BaseRaceTrackGeographicMap) As ABHashtable
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim layerManager_ As FakeLayerManager = New FakeLayerManager(GameInfo.f_NONE)
        layerManager_.setGeographicMapInterface(New BasicGeographicMap() {baseRaceTrackGeographicMap_})
        hashtable_.put(AllBinaryGameLayerManager.f_ID, layerManager_)
        hashtable_.put(DirectionFactory.getInstance().f_NAME, DirectionFactory.getInstance().f_LEFT)
        hashtable_.put(Me.f_groupCommonFactory.f_ID, BasicGroupFactory.getInstance().f_NONE_ARRAY)
        Return hashtable_
        End Function
    End Class

End Namespace

