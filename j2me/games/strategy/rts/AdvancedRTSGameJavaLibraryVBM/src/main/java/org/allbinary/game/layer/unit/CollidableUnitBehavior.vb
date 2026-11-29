' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class CollidableUnitBehavior
        Inherits CollidableRTSBehavior
        Public f_layerPartialCellPositionsUtil As LayerPartialCellPositionsUtil
        Public f_simpleSteeringVisitor As SimpleSteeringVisitor

        Private Sub jfields_CollidableUnitBehavior()
            Me.f_layerPartialCellPositionsUtil = LayerPartialCellPositionsUtil.getInstance()
            Me.f_simpleSteeringVisitor = New SimpleSteeringVisitor()
        End Sub
    

        Public Sub New(ByVal collidable As Boolean)
            MyBase.New(collidable)
            Me.jfields_CollidableUnitBehavior()
        
        End Sub
    

        Public Overloads Overrides Sub collideNone(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer)
        Me.chase(ownerLayer, collidableInterfaceCompositeInterface)
        Dim rtsLayer As AdvancedRTSGameLayer = CType(collidableInterfaceCompositeInterface, AdvancedRTSGameLayer)
        If rtsLayer.[getType]() = UnitLayer.getStaticType() Then
            Me.collideUnit(ownerLayer, CType(rtsLayer, UnitLayer))
        End If
        End Sub
    

        Public Overloads Function steer(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer) As Boolean
        Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
        Dim unitLayer As UnitLayer = CType(collidableInterfaceCompositeInterface, UnitLayer)
        Dim angleInfo2 As AngleInfo = unitLayer.getRotationAnimationInterface().getAngleInfoP()
        Dim angleInfo As AngleInfo = ownerUnitLayer.getRotationAnimationInterface().getAngleInfoP()
        Dim angle As Integer = CInt(angleInfo.getAngle()) - CInt(angleInfo2.getAngle())
        If (angle < 90) OrElse (angle > 270) Then
            Return True
        ElseIf (angle >= 90) OrElse (angle <= 270) Then
            ownerUnitLayer.getGameKeyEventList().add(GameKeyEventFactory.getInstance().getInstanceForKey(ownerUnitLayer, Canvas.f_RIGHT))
            Return False
        End If
        Throw JR.toThrow(New JException("Error"))
        End Function
    

        Public Overloads Sub chase(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface As CollidableCompositeLayer)
        Dim rtsLayer As AdvancedRTSGameLayer = CType(collidableInterfaceCompositeInterface, AdvancedRTSGameLayer)
        If rtsLayer.[getType]() = UnitLayer.getStaticType() Then
            If Not (Me.f_simpleSteeringVisitor.getList().contains(collidableInterfaceCompositeInterface)) Then
                Me.f_simpleSteeringVisitor.getList().add(collidableInterfaceCompositeInterface)
            End If
            Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
            Dim list As BasicArrayList = ownerUnitLayer.getUnitWaypointBehavior().getSteeringVisitorList()
            If Not (list.contains(Me.f_simpleSteeringVisitor)) Then
                list.add(Me.f_simpleSteeringVisitor)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub collideUnit(ByVal ownerLayer As CollidableCompositeLayer, ByVal unitLayer As UnitLayer)
        Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
        Dim partialPositionList As BasicArrayList = UnitLayer.getPartialpositionlist()
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(ownerUnitLayer.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Dim basicGeographicMap As BasicGeographicMap = geographicMapInterface
        Dim dropCellPositionHistory As DropCellPositionHistory = DropCellPositionHistory.getInstance()
        Dim tiledLayerUtil As TiledLayerUtil = TiledLayerUtil.getInstance()
        Dim tiledLayer As AllBinaryTiledLayer = basicGeographicMap.getAllBinaryTiledLayer()
        If (ownerLayer.getXP() < unitLayer.getXP()) AndAlso (ownerLayer.getX2() > unitLayer.getXP()) Then
            Dim diff As Integer = ownerLayer.getWidth() + 1
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, ownerLayer, -(diff), 0, partialPositionList)
            If Not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer.getXP() - diff
                Dim y As Integer = ownerLayer.getYP()
                x = tiledLayerUtil.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y = tiledLayerUtil.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            End If
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, unitLayer, diff, 0, partialPositionList)
            If Not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer.getXP() + diff
                Dim y As Integer = unitLayer.getYP()
                x = tiledLayerUtil.keepOnMapX(tiledLayer, x, unitLayer.getWidth())
                y = tiledLayerUtil.keepOnMapY(tiledLayer, y, unitLayer.getHeight())
                unitLayer.setPosition(x, y, unitLayer.getZP())
            End If
        End If
        If (ownerLayer.getYP() < unitLayer.getYP()) AndAlso (ownerLayer.getY2() > unitLayer.getYP()) Then
            Dim diff As Integer = ownerLayer.getHeight() + 1
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, ownerLayer, 0, -(diff), partialPositionList)
            If Not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = ownerLayer.getXP()
                Dim y As Integer = unitLayer.getYP() - diff
                x = tiledLayerUtil.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y = tiledLayerUtil.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            End If
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap, unitLayer, 0, diff, partialPositionList)
            If Not (dropCellPositionHistory.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer.getXP()
                Dim y As Integer = unitLayer.getYP() + diff
                x = tiledLayerUtil.keepOnMapX(tiledLayer, x, unitLayer.getWidth())
                y = tiledLayerUtil.keepOnMapY(tiledLayer, y, unitLayer.getHeight())
                unitLayer.setPosition(x, y, unitLayer.getZP())
            End If
        End If
        End Sub
    End Class

    Public Class SimpleSteeringVisitor
        Inherits SteeringVisitor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
            Dim logUtil As LogUtil = LogUtil.getInstance()
            Try
                Dim ownerLayer As CollidableCompositeLayer = CType(anyType, CollidableCompositeLayer)
                If Me.getList().size() > 0 Then
                    Dim allbinaryLayer As CollidableCompositeLayer = CType(Me.getList().[get](0), CollidableCompositeLayer)
                    Dim clear As Boolean = Me.steer(ownerLayer, allbinaryLayer)
                    If clear Then
                        Me.getList().clear()
                        Return NullUtil.getInstance().f_NULL_OBJECT
                    End If
                    Return BooleanFactory.getInstance().f_TRUE
                End If
                Return NullUtil.getInstance().f_NULL_OBJECT
            Catch jex1 As System.Exception
                Dim jt1 As Object = JR.throwable(jex1)
                If TypeOf jt1 Is JException Then
                    Dim e As JException = jt1
                Dim commonStrings As CommonStrings = CommonStrings.getInstance()
                logUtil.put(commonStrings.f_EXCEPTION, Me, "visit", e)
                Return NullUtil.getInstance().f_NULL_OBJECT
                Else
                    Throw
                End If
            End Try
        End Function
    End Class

End Namespace

