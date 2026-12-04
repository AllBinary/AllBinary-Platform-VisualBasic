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
    

        Public Overloads Overrides Sub collideNone(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Me.chase(ownerLayer, collidableInterfaceCompositeInterface_)
        Dim rtsLayer_ As AdvancedRTSGameLayer = CType(collidableInterfaceCompositeInterface_, AdvancedRTSGameLayer)
        If rtsLayer_.[getType]() = UnitLayer.getStaticType() Then
            Me.collideUnit(ownerLayer, CType(rtsLayer_, UnitLayer))
        End If
        End Sub
    

        Public Overloads Function steer(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer) As Boolean
        Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
        Dim unitLayer_ As UnitLayer = CType(collidableInterfaceCompositeInterface_, UnitLayer)
        Dim angleInfo2 As AngleInfo = unitLayer_.getRotationAnimationInterface().getAngleInfoP()
        Dim angleInfo_ As AngleInfo = ownerUnitLayer.getRotationAnimationInterface().getAngleInfoP()
        Dim angle_ As Integer = CInt(angleInfo_.getAngle()) - CInt(angleInfo2.getAngle())
        If (angle_ < 90) OrElse (angle_ > 270) Then
            Return True
        ElseIf (angle_ >= 90) OrElse (angle_ <= 270) Then
            ownerUnitLayer.getGameKeyEventList().add(GameKeyEventFactory.getInstance().getInstanceForKey(ownerUnitLayer, Canvas.f_RIGHT))
            Return False
        End If
        Throw JR.toThrow(New JException("Error"))
        End Function
    

        Public Overloads Sub chase(ByVal ownerLayer As CollidableCompositeLayer, ByVal collidableInterfaceCompositeInterface_ As CollidableCompositeLayer)
        Dim rtsLayer_ As AdvancedRTSGameLayer = CType(collidableInterfaceCompositeInterface_, AdvancedRTSGameLayer)
        If rtsLayer_.[getType]() = UnitLayer.getStaticType() Then
            If Not (Me.f_simpleSteeringVisitor.getList().contains(collidableInterfaceCompositeInterface_)) Then
                Me.f_simpleSteeringVisitor.getList().add(collidableInterfaceCompositeInterface_)
            End If
            Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
            Dim list As BasicArrayList = ownerUnitLayer.getUnitWaypointBehavior().getSteeringVisitorList()
            If Not (list.contains(Me.f_simpleSteeringVisitor)) Then
                list.add(Me.f_simpleSteeringVisitor)
            End If
        End If
        End Sub
    

        Public Overridable Overloads Sub collideUnit(ByVal ownerLayer As CollidableCompositeLayer, ByVal unitLayer_ As UnitLayer)
        Dim ownerUnitLayer As UnitLayer = CType(ownerLayer, UnitLayer)
        Dim partialPositionList As BasicArrayList = UnitLayer.getPartialpositionlist()
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(ownerUnitLayer.f_allBinaryGameLayerManagerP, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Dim basicGeographicMap_ As BasicGeographicMap = geographicMapInterface_
        Dim dropCellPositionHistory_ As DropCellPositionHistory = DropCellPositionHistory.getInstance()
        Dim tiledLayerUtil_ As TiledLayerUtil = TiledLayerUtil.getInstance()
        Dim tiledLayer As AllBinaryTiledLayer = basicGeographicMap_.getAllBinaryTiledLayer()
        If (ownerLayer.getXP() < unitLayer_.getXP()) AndAlso (ownerLayer.getX2() > unitLayer_.getXP()) Then
            Dim diff As Integer = ownerLayer.getWidth() + 1
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap_, ownerLayer, -(diff), 0, partialPositionList)
            If Not (dropCellPositionHistory_.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer_.getXP() - diff
                Dim y As Integer = ownerLayer.getYP()
                x = tiledLayerUtil_.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y = tiledLayerUtil_.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            End If
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap_, unitLayer_, diff, 0, partialPositionList)
            If Not (dropCellPositionHistory_.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer_.getXP() + diff
                Dim y As Integer = unitLayer_.getYP()
                x = tiledLayerUtil_.keepOnMapX(tiledLayer, x, unitLayer_.getWidth())
                y = tiledLayerUtil_.keepOnMapY(tiledLayer, y, unitLayer_.getHeight())
                unitLayer_.setPosition(x, y, unitLayer_.getZP())
            End If
        End If
        If (ownerLayer.getYP() < unitLayer_.getYP()) AndAlso (ownerLayer.getY2() > unitLayer_.getYP()) Then
            Dim diff As Integer = ownerLayer.getHeight() + 1
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap_, ownerLayer, 0, -(diff), partialPositionList)
            If Not (dropCellPositionHistory_.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = ownerLayer.getXP()
                Dim y As Integer = unitLayer_.getYP() - diff
                x = tiledLayerUtil_.keepOnMapX(tiledLayer, x, ownerLayer.getWidth())
                y = tiledLayerUtil_.keepOnMapY(tiledLayer, y, ownerLayer.getHeight())
                ownerLayer.setPosition(x, y, ownerLayer.getZP())
            End If
            Me.f_layerPartialCellPositionsUtil.getAllDXY(basicGeographicMap_, unitLayer_, 0, diff, partialPositionList)
            If Not (dropCellPositionHistory_.anyCellPositionWithDrop(partialPositionList)) Then
                Dim x As Integer = unitLayer_.getXP()
                Dim y As Integer = unitLayer_.getYP() + diff
                x = tiledLayerUtil_.keepOnMapX(tiledLayer, x, unitLayer_.getWidth())
                y = tiledLayerUtil_.keepOnMapY(tiledLayer, y, unitLayer_.getHeight())
                unitLayer_.setPosition(x, y, unitLayer_.getZP())
            End If
        End If
        End Sub
    End Class

    Public Class SimpleSteeringVisitor
        Inherits SteeringVisitor

        Public Sub New()
        End Sub
        

        Public Overridable Overloads Function visit(ByVal anyType As Object) As Object
            Dim logUtil_ As LogUtil = LogUtil.getInstance()
            Try
                Dim ownerLayer As CollidableCompositeLayer = CType(anyType, CollidableCompositeLayer)
                If Me.getList().size() > 0 Then
                    Dim allbinaryLayer_ As CollidableCompositeLayer = CType(Me.getList().[get](0), CollidableCompositeLayer)
                    Dim clear As Boolean = Me.steer(ownerLayer, allbinaryLayer_)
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
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                logUtil_.put(commonStrings_.f_EXCEPTION, Me, "visit", e)
                Return NullUtil.getInstance().f_NULL_OBJECT
                Else
                    Throw
                End If
            End Try
        End Function
    End Class

End Namespace

