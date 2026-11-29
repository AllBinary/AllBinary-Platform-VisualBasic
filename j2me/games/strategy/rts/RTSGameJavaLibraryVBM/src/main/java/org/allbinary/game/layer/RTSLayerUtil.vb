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
    

        Public Overloads Function createWeaponProperties(ByVal weaponProperties As WeaponProperties, ByVal currentLevel As Integer, ByVal lastLevel As Integer) As WeaponProperties
        Dim reloadTime As Long = weaponProperties.getReloadTime()
        If lastLevel > currentLevel Then
            reloadTime = reloadTime + 50
        ElseIf lastLevel < currentLevel Then
            reloadTime = reloadTime - 50
        End If
        Dim newWeaponProperties As WeaponProperties = New WeaponProperties(reloadTime, weaponProperties.getTargetingTime(), weaponProperties.getSpeed().getUnscaled(), (weaponProperties.getDamage() \ lastLevel) * currentLevel, weaponProperties.getDissipation())
        Return newWeaponProperties
        End Function
    

        Public Overridable Overloads Sub downgrade(ByVal rtsLayer As RTSLayer)
        rtsLayer.setLevel(rtsLayer.getLevel() - 1)
        Dim partInterfaceArray As PartInterface() = rtsLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface As BasicWeaponPart = Nothing
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            partInterface = CType(partInterfaceArray(index), BasicWeaponPart)
            partInterface.setWeaponProperties(Me.createWeaponProperties(partInterface.getWeaponProperties(), rtsLayer.getLevel(), rtsLayer.getLevel() + 1))
        jcontinue1:
        Loop
        End If
        jbreak1:
        rtsLayer.[select]()
        End Sub
    

        Public Overridable Overloads Sub upgrade(ByVal rtsLayer As RTSLayer)
        rtsLayer.setLevel(rtsLayer.getLevel() + 1)
        Dim partInterfaceArray As PartInterface() = rtsLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface As BasicWeaponPart = Nothing
        If True Then
        Dim index As Integer = size
        Do While (JR.preDec(index)) >= 0
            partInterface = CType(partInterfaceArray(index), BasicWeaponPart)
            partInterface.setWeaponProperties(Me.createWeaponProperties(partInterface.getWeaponProperties(), rtsLayer.getLevel(), rtsLayer.getLevel() - 1))
        jcontinue2:
        Loop
        End If
        jbreak2:
        rtsLayer.[select]()
        End Sub
    

        Public Overridable Overloads Function getCostExponential(ByVal cost As Long) As Long
        Return (((cost * cost) * cost) \ (cost * 1000))
        End Function
    

        Public Overloads Function getWeaponPropertiesCost(ByVal weaponProperties As WeaponProperties) As Integer
        Dim cost As Long = ((weaponProperties.getDamage() + weaponProperties.getRange()) + ((Me.f_MAX_RELOAD_TIME \ weaponProperties.getReloadTime()) >> 1))
        cost = Me.getCostExponential(cost)
        Return CInt(cost)
        End Function
    

        Public Overridable Overloads Function getCost(ByVal rtsLayer As RTSLayer) As Integer
        Dim total As Integer = 0
        Dim partInterfaceArray As PartInterface() = rtsLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface As BasicWeaponPart = Nothing
        Dim weaponProperties As WeaponProperties = Nothing
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties = partInterface.getWeaponProperties()
            total = total + Me.getWeaponPropertiesCost(weaponProperties)
        jcontinue3:
            index -= 1
        Loop
        End If
        jbreak3:
        Return total
        End Function
    

        Public Overridable Overloads Function getDowngradeCost(ByVal rtsLayer As RTSLayer) As Integer
        Dim partInterfaceArray As PartInterface() = rtsLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim downgradeCost As Integer = 0
        Dim partInterface As BasicWeaponPart = Nothing
        Dim weaponProperties As WeaponProperties = Nothing
        Dim downgradeWeaponCost As Integer = 0
        Dim currentWeaponCost As Integer = 0
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties = partInterface.getWeaponProperties()
            downgradeWeaponCost = Me.getWeaponPropertiesCost(Me.createWeaponProperties(weaponProperties, rtsLayer.getLevel() - 1, rtsLayer.getLevel()))
            currentWeaponCost = Me.getWeaponPropertiesCost(weaponProperties)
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
    

        Public Overridable Overloads Function getUpgradeCost(ByVal rtsLayer As RTSLayer) As Integer
        Dim upgradeCost As Integer = 0
        Dim partInterfaceArray As PartInterface() = rtsLayer.getPartInterfaceArray()
        Dim size As Integer = partInterfaceArray.Length
        Dim partInterface As BasicWeaponPart = Nothing
        Dim weaponProperties As WeaponProperties = Nothing
        Dim upgradedWeaponCost As Integer = 0
        Dim currentWeaponCost As Integer = 0
        If True Then
        Dim index As Integer = size - 1
        Do While index >= 0
            partInterface = CType(partInterfaceArray(index), BasicWeaponPart)
            weaponProperties = partInterface.getWeaponProperties()
            upgradedWeaponCost = Me.getWeaponPropertiesCost(Me.createWeaponProperties(weaponProperties, rtsLayer.getLevel() + 1, rtsLayer.getLevel()))
            currentWeaponCost = Me.getWeaponPropertiesCost(weaponProperties)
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
        Dim rtsLayer As RTSLayer = Nothing
        If True Then
        Dim index As Integer = list.size() - 1
        Do While index >= 0
            rtsLayer = CType(list.[get](index), RTSLayer)
            rtsLayer.setDestroyed(True)
        jcontinue6:
            index -= 1
        Loop
        End If
        jbreak6:
        list.clear()
        End Sub
    

        Public Overloads Function createFakeRTSLayerHashtable(ByVal baseRaceTrackGeographicMap As BaseRaceTrackGeographicMap) As ABHashtable
        Dim hashtable As ABHashtable = StdUtil.getInstance().createHashtable()
        Dim layerManager As FakeLayerManager = New FakeLayerManager(GameInfo.f_NONE)
        layerManager.setGeographicMapInterface(New BasicGeographicMap() {baseRaceTrackGeographicMap})
        hashtable.put(AllBinaryGameLayerManager.f_ID, layerManager)
        hashtable.put(DirectionFactory.getInstance().f_NAME, DirectionFactory.getInstance().f_LEFT)
        hashtable.put(Me.f_groupCommonFactory.f_ID, BasicGroupFactory.getInstance().f_NONE_ARRAY)
        Return hashtable
        End Function
    End Class

End Namespace

