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
    

        Public Sub New(ByVal groupInterface_ As Group())
            MyBase.New(groupInterface_)
        
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_noMoneyGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NO_MONEY, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.f_newUnitGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NEW_UNIT, smallIntegerSingletonFactory_.getAt(2), basicColorFactory_.f_WHITE, BooleanFactory.getInstance().f_FALSE)
        Me.getHashtable().put(WorkWaypoint.f_ID, smallIntegerSingletonFactory_.getAt(50))
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        MyBase.setAllBinaryGameLayerManager(allBinaryGameLayerManager_)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_noMoneyGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        Me.f_newUnitGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Overrides Sub processGameSpecific(ByVal associatedRtsLayer As CollidableDestroyableDamageableLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal item As ABCustomItem, ByVal itemIndex As Integer)
        MyBase.process(layerManager_)
        Dim associatedRtsLayer2 As RTSLayer = CType(associatedRtsLayer, RTSLayer)
        Dim geographicMapCellPositionArea As GeographicMapCellPositionAreaBase = associatedRtsLayer2.f_geographicMapCellPositionAreaBase
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = geographicMapCellPositionArea.getNextSurroundingGeographicMapCellPosition()
        Me.getHashtable().put(Layer.f_ID, associatedRtsLayer)
        Me.getHashtable().put(UnitRTSFormInput.f_DECAL_ID, (CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)).getDecalBasicColor())
        If JR.same(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = Me.getInstance(layerManager_, item, geographicMapCellPosition_)
        Else
            Dim selectedCellPoint As GPoint = geographicMapCellPosition_.getPoint()
            Dim positionedLayer As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
            positionedLayer.setPosition(selectedCellPoint.getX(), selectedCellPoint.getY(), positionedLayer.getZP())
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(positionedLayer.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            positionedLayer.f_geographicMapCellPositionAreaBase.update(geographicMapInterface_)
        End If
        Dim cellPoint As GPoint = geographicMapCellPosition_.getMidPoint()
        Dim rtsLayer_ As RTSLayer = CType(Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex), RTSLayer)
        rtsLayer_.setPosition(cellPoint.getX() - rtsLayer_.getHalfWidth(), cellPoint.getY() - rtsLayer_.getHalfHeight(), rtsLayer_.getZP())
        Me.attemptBuild(associatedRtsLayer2, rtsPlayerLayerInterface_, layerManager_, CType(rtsLayer_, RTSLayer), itemIndex)
        End Sub
    

        Public Overloads Sub attemptBuild(ByVal associatedRtsLayer As RTSLayer, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerManager_ As AllBinaryLayerManager, ByVal layerInterface_ As RTSLayer, ByVal itemIndex As Integer)
        Dim cost As Integer = layerInterface_.getCost()
        Dim capital_ As Capital = rtsPlayerLayerInterface_.getCapital()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Trying to Build: ")
        stringBuffer.append(layerInterface_.getName())
        stringBuffer.append(" for: $")
        stringBuffer.appendint(cost)
        stringBuffer.append(" with ")
        stringBuffer.appendint(capital_.getTotalMoney())
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "attemptBuild")
        If cost <= capital_.getTotalMoney() Then
            layerInterface_.construct(rtsPlayerLayerInterface_)
            Me.f_newUnconstructedRTSLayerInterfaceArray(itemIndex) = CollidableDestroyableDamageableLayer.getNullInstance()
            rtsPlayerLayerInterface_.add(BuildingSound.getInstance())
            capital_.removeMoney(cost)
            AssignWaypointsUtil.getInstance().[set](CType(layerInterface_, UnitLayer), CType(associatedRtsLayer, AdvancedRTSGameLayer))
            layerManager_.appendAt(layerInterface_, PlayersSingletonFactory.f_total)
            Dim advancedRTSPlayerLayerInterface_ As AdvancedRTSPlayerLayerInterface = CType(rtsPlayerLayerInterface_, AdvancedRTSPlayerLayerInterface)
            Dim advancedPlayerOwnedRTSLayers_ As AdvancedPlayerOwnedRTSLayers = advancedRTSPlayerLayerInterface_.getAdvancedPlayerOwnedRTSLayers()
            advancedPlayerOwnedRTSLayers_.addUnit(layerInterface_)
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_newUnitGameNotificationEvent)
            End If
        Else
            rtsPlayerLayerInterface_.add(ErrorSound.getInstance())
            If Not (rtsPlayerLayerInterface_.implmentsArtificialIntelligenceCompositeInterface()) Then
                GameNotificationEventHandler.getInstance().fireEvent(Me.f_noMoneyGameNotificationEvent)
            End If
        End If
        End Sub
    End Class

End Namespace

