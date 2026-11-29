' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2002 AllBinary 
'  
' By agreeing to this license you and any business entity you represent are 
' legally bound to the AllBinary Open License Version 1 legal agreement. 
'  
' You may obtain the AllBinary Open License Version 1 legal agreement from 
' AllBinary or the root directory of AllBinary's AllBinary Platform repository. 
'  
' Created By: Travis Berthelot  
Namespace AllBinary

    Public Class UnitRTSFormInput
        Inherits RTSFormInput
        Public f_noMoneyGameNotificationEvent As GameNotificationEvent
        Public f_newUnitGameNotificationEvent As GameNotificationEvent
        Public Shared f_DECAL_ID As Object

        Shared Sub New()
            UnitRTSFormInput.f_DECAL_ID = SmallIntegerSingletonFactory.getInstance().getAt(23)
        End Sub
    

        Public Sub New(ByVal groupInterface As Group())
            MyBase.New(groupInterface)
        
        Dim smallIntegerSingletonFactory As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_newUnitGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NEW_UNIT, smallIntegerSingletonFactory.getAt(2), basicColorFactory.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.getHashtable().put(WorkWaypoint.f_ID, smallIntegerSingletonFactory.getAt(50))
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        Me.f_newUnitGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        MyBase.process(layerManager)
        Dim associatedRtsLayer2 As RTSLayer = CType(associatedRtsLayer, RTSLayer)
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = associatedRtsLayer2.f_geographicMapCellPositionAreaBase
        Dim geographicMapCellPosition As GeographicMapCellPosition = geographicMapCellPositionArea.getNextSurroundingGeographicMapCellPosition()
        Me.getHashtable().put(Layer.f_ID, associatedRtsLayer)
        Me.getHashtable().put(UnitRTSFormInput.f_DECAL_ID, (CType(rtsPlayerLayerInterface, AdvancedRTSPlayerLayerInterface)).getDecalBasicColor())
        If Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance() Then
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = Me.getInstance(layerManager, item, geographicMapCellPosition)
        Else
            Dim selectedCellPoint As GPoint = geographicMapCellPosition.getPoint()
            Dim positionedLayer As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
            positionedLayer.setPosition(selectedCellPoint.getX(), selectedCellPoint.getY(), positionedLayer.getZP())
            Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(positionedLayer.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
            positionedLayer.f_geographicMapCellPositionAreaBase.update(geographicMapInterface)
        End If
        Dim cellPoint As GPoint = geographicMapCellPosition.getMidPoint()
        Dim rtsLayer As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
        rtsLayer.setPosition(cellPoint.getX() - rtsLayer.getHalfWidth(), cellPoint.getY() - rtsLayer.getHalfHeight(), rtsLayer.getZP())
        Me.attemptBuild(associatedRtsLayer2, rtsPlayerLayerInterface, layerManager, CType(rtsLayer, RTSLayer), itemIndex)
        End Sub
    

        Public Overloads Sub attemptBuild(ByVal associatedRtsLayer As RTSLayer, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerManager As AllBinaryLayerManager, ByVal layerInterface As RTSLayer, ByVal itemIndex As Integer)
        Dim cost As Integer = layerInterface.getCost()
        Dim capital As Capital = rtsPlayerLayerInterface.getCapital()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Trying to Build: ")
        stringBuffer.append(layerInterface.getName())
        stringBuffer.append(" for: $")
        stringBuffer.appendint(cost)
        stringBuffer.append(" with ")
        stringBuffer.appendint(capital.getTotalMoney())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "attemptBuild")
        If cost <= capital.getTotalMoney() Then
            layerInterface.construct(rtsPlayerLayerInterface)
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance()
            rtsPlayerLayerInterface.add(BuildingSound.getInstance())
            capital.removeMoney(cost)
            AssignWaypointsUtil.getInstance().[set](CType(layerInterface, UnitLayer), CType(associatedRtsLayer, AdvancedRTSGameLayer))
            layerManager.appendAt(layerInterface, PlayersSingletonFactory.f_total)
            Dim advancedRTSPlayerLayerInterface As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface, AdvancedRTSPlayerLayerInterface)
            Dim advancedPlayerOwnedRTSLayers As AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface.getAdvancedPlayerOwnedRTSLayers()
            advancedPlayerOwnedRTSLayers.addUnit(layerInterface)
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_newUnitGameNotificationEvent)
            End If
        Else
            rtsPlayerLayerInterface.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
            End If
        End If
        End Sub
    End Class

End Namespace

