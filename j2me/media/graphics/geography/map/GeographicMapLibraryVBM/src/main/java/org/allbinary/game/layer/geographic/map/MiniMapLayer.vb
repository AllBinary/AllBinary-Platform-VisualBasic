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

    Public Class MiniMapLayer
        Inherits AllBinaryLayer
        Implements GeographicMapCellPositionEventListenerInterface
        Public f_allBinaryTiledLayer As AllBinaryTiledLayer
        Public f_geographicMapCellPositionFactory As BasicGeographicMapCellPositionFactory
        Public f_list As BasicArrayList
        Public f_basicColorList As BasicArrayList
        Public f_positionList As BasicArrayList
        Public f_animationInterface As CircleFilledAnimation
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal viewPosition As ViewPositionBase)
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, New Rectangle(PointFactory.getInstance().createXY(0, viewPosition.getY()), geographicMapInterface_.getAllBinaryTiledLayer().getWidth(), geographicMapInterface_.getAllBinaryTiledLayer().getHeight()), viewPosition)
        
        Me.f_allBinaryTiledLayer = geographicMapInterface_.getAllBinaryTiledLayer()
        Me.f_geographicMapCellPositionFactory = geographicMapInterface_.getGeographicMapCellPositionFactory()
        Me.f_animationInterface = New CircleFilledAnimation(Me.f_allBinaryTiledLayer.getCellWidth(), Me.f_allBinaryTiledLayer.getCellHeight(), BasicColorFactory.getInstance().f_WHITE)
        Me.f_list = New BasicArrayListD()
        Me.f_basicColorList = New BasicArrayListD()
        Me.f_positionList = New BasicArrayListD()
        GeographicMapCellPositionEventHandler.getInstance().addListener(Me)
        Me.init()
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_allBinaryTiledLayer.setPosition(Me.f_x, Me.f_y, Me.f_z)
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onRemoveGeographicMapCellPositionEvent(ByVal geographicMapCellPositionEvent_ As GeographicMapCellPositionEvent)
        Dim colorCompositeInterface_ As ColorCompositeInterface = CType(geographicMapCellPositionEvent_.getSource(), ColorCompositeInterface)
        Dim index As Integer = Me.f_list.indexOf(colorCompositeInterface_)
        If index >= 0 Then
            Me.f_list.removeAt(index)
            Me.f_basicColorList.removeAt(index)
            Me.f_positionList.removeAt(index)
        End If
        End Sub
    

        Public Overridable Overloads Sub onGeographicMapCellPositionEvent(ByVal geographicMapCellPositionEvent_ As GeographicMapCellPositionEvent)
        Dim colorCompositeInterface_ As ColorCompositeInterface = CType(geographicMapCellPositionEvent_.getSource(), ColorCompositeInterface)
        Dim layerIndex As Integer = -1
        Dim size As Integer = Me.f_list.size()
        Dim nextColorCompositeInterface As ColorCompositeInterface = Nothing
        If True Then
        Dim index As Integer = 0
        Do While index < size
            nextColorCompositeInterface = CType(Me.f_list.[get](index), ColorCompositeInterface)
            If JR.same(nextColorCompositeInterface, colorCompositeInterface_) Then
                layerIndex = index
                GoTo jbreak1
            End If
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        Dim geographicMapCellPosition_ As GeographicMapCellPosition = Me.f_geographicMapCellPositionFactory.getInstance(geographicMapCellPositionEvent_.getGeographicMapCellPosition())
        Dim point_ As GPoint = geographicMapCellPosition_.getPoint()
        If layerIndex = (-1) Then
            Me.f_list.add(colorCompositeInterface_)
            Dim basicColor_ As BasicColor = colorCompositeInterface_.getBasicColorP()
            Me.f_basicColorList.add(basicColor_)
            Me.f_positionList.add(point_)
            layerIndex = Me.f_basicColorList.size() - 1
        Else
            Me.f_positionList.[set](layerIndex, point_)
        End If
        End Sub
    

        Public Overridable Overloads Sub paintDots(ByVal graphics_ As Graphics)
        Dim localPositionList As BasicArrayList = Me.f_positionList
        Dim localBasicColorList As BasicArrayList = Me.f_basicColorList
        Dim length As Integer = localPositionList.size()
        Dim point_ As GPoint = Nothing
        Dim basicColor_ As BasicColor = Nothing
        If True Then
        Dim index As Integer = length
        Do While (JR.preDec(index)) >= 0
            point_ = CType(localPositionList.[get](index), GPoint)
            basicColor_ = CType(localBasicColorList.[get](index), BasicColor)
            graphics_.setColor(basicColor_.intValue())
            Me.f_animationInterface.setBasicColorP(basicColor_)
            Me.f_animationInterface.paintXY(graphics_, point_.getX() + Me.f_x, point_.getY() + Me.f_y)
        jcontinue2:
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        Me.f_allBinaryTiledLayer.paint(graphics_)
        Me.paintDots(graphics_)
        End Sub

        Private Sub jimpl_GeographicMapCellPositionEventListenerInterface_onGeographicMapCellPositionEvent_1(ByVal jp0 As GeographicMapCellPositionEvent) Implements GeographicMapCellPositionEventListenerInterface.onGeographicMapCellPositionEvent
            Me.onGeographicMapCellPositionEvent(jp0)
        End Sub

        Private Sub jimpl_GeographicMapCellPositionEventListenerInterface_onRemoveGeographicMapCellPositionEvent_2(ByVal jp0 As GeographicMapCellPositionEvent) Implements GeographicMapCellPositionEventListenerInterface.onRemoveGeographicMapCellPositionEvent
            Me.onRemoveGeographicMapCellPositionEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

