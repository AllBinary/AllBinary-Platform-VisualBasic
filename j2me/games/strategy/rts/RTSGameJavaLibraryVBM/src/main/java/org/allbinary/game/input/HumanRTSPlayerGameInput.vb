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

    Public Class HumanRTSPlayerGameInput
        Inherits RTSPlayerGameInput
        Implements BaseMotionGestureEventListener
        Public f_isDragging As Boolean
        Public f_gameStateFactory As GameStateFactory
        Public f_rectangleCollisionUtil As RectangleCollisionUtil
        Public f_touchMotionGestureFactory As TouchMotionGestureFactory
        Public f_PRESSED As MotionGestureInput
        Public f_RELEASED As MotionGestureInput
        Public f_touchButtonsBuilderFactory As TouchButtonsBuilderFactory
        Public f_notYoursGameNotificationEvent As GameNotificationEvent
        Public f_selectedRtsLayer As CollidableDestroyableDamageableLayer
        Public f_startPoint As GPoint
        Public f_endPoint As GPoint
        Public f_POSSIBLE As String
        Public f_AT As String
        Public f_METHOD As String
        Public f_ADDING As String
        Public f_SPACE As String
        Public f_multiSelectPaintable As MultiSelectPaintable

        Private Sub jfields_HumanRTSPlayerGameInput()
            Me.f_isDragging = False
            Me.f_gameStateFactory = GameStateFactory.getInstance()
            Me.f_rectangleCollisionUtil = RectangleCollisionUtil.getInstance()
            Me.f_touchMotionGestureFactory = TouchMotionGestureFactory.getInstance()
            Me.f_PRESSED = Me.f_touchMotionGestureFactory.f_PRESSED
            Me.f_RELEASED = Me.f_touchMotionGestureFactory.f_RELEASED
            Me.f_selectedRtsLayer = CollidableDestroyableDamageableLayer.getNullInstance()
            Me.f_startPoint = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_endPoint = PointFactory.getInstance().f_ZERO_ZERO
            Me.f_POSSIBLE = "Possible: "
            Me.f_AT = "At: "
            Me.f_METHOD = "makeSelection"
            Me.f_ADDING = "Adding: "
            Me.f_SPACE = CommonSeps.getInstance().f_SPACE
            Me.f_multiSelectPaintable = New MultiSelectPaintable()
        End Sub
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas, ByVal inputList As BasicArrayList, ByVal playerInputId As Integer, ByVal towerInfoPaintable As RTSLayerInfoPaintable, ByVal rtsPlayerLayerInterface As RTSPlayerLayerInterface, ByVal layerPositionFinderInterface As LayerPositionFinderInterface, ByVal selectRTSLayerVisitorFactoryInterface As SelectRTSLayerVisitorFactoryInterface, ByVal touchButtonsBuilderFactory As TouchButtonsBuilderFactory)
            MyBase.New(gameCanvas, inputList, playerInputId, towerInfoPaintable, rtsPlayerLayerInterface, layerPositionFinderInterface, selectRTSLayerVisitorFactoryInterface)
            Me.jfields_HumanRTSPlayerGameInput()
        
        Me.f_touchButtonsBuilderFactory = touchButtonsBuilderFactory
        Dim basicColorFactory As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_notYoursGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NOT_YOURS, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory.f_PINK, BooleanFactory.getInstance().f_FALSE)
        BasicMotionGesturesHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager As AllBinaryGameLayerManager)
        Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager, GeographicMapCompositeInterface)
        Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
        Me.f_notYoursGameNotificationEvent.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
        End Sub
    

        Public Overloads Function processDraggingMotionInput(ByVal layerManager As AllBinaryLayerManager) As Boolean
        Dim motionGestureEvent As MotionGestureEvent = CType(Me.getMotionGestureInputList().[get](Me.getMotionGestureInputList().size() - 1), MotionGestureEvent)
        Dim motionGestureInput As MotionGestureInput = motionGestureEvent.getMotionGesture()
        Dim rtsFormInput As RTSFormInput = Me.getSelectedRtsFormInput()
        If JR.same(motionGestureInput, Me.f_PRESSED) Then
            Dim point As GPoint = motionGestureEvent.getCurrentPoint()
            If Me.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point) Then
                Me.f_isDragging = rtsFormInput.processSticky(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager, point)
            End If
        ElseIf JR.same(motionGestureInput, Me.f_RELEASED) Then
            Dim point As GPoint = motionGestureEvent.getCurrentPoint()
            If Me.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point) Then
                rtsFormInput.processAtPoint(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager, point)
            ElseIf rtsFormInput.isStickyItemSelected() Then
                Dim previousRtsFormInput As RTSFormInput = rtsFormInput
                Me.[select](motionGestureEvent)
                Me.getSelectedBuildingPlayerGameInput().selectAllPreselected()
                previousRtsFormInput.processAtPoint(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager, point)
                Me.getSelectedBuildingPlayerGameInput().deselectAllPreselected()
            Else
                Me.[select](motionGestureEvent)
            End If
            rtsFormInput.setStickyItemSelected(False)
            rtsFormInput.setSelectedStickyItem(ABCustomItem.getNullInstance())
            rtsFormInput.setSelectedStickyItemIndex(-1)
            Return True
        End If
        Return False
        End Function
    

        Public Overloads Sub makeSelection()
        Dim rtsLayerList As BasicArrayList = Me.getRtsPlayerLayerInterface().getPlayerOwnedRTSLayers().f_rtsLayerList
        Dim rectX1 As Integer = Me.f_startPoint.getX()
        Dim rectY1 As Integer = Me.f_startPoint.getY()
        Dim rectX2 As Integer = Me.f_endPoint.getX()
        Dim rectY2 As Integer = Me.f_endPoint.getY()
        If rectX1 > rectX2 Then
            rectX2 = rectX1
            rectX1 = Me.f_endPoint.getX()
        End If
        If rectY1 > rectY2 Then
            rectY2 = rectY1
            rectY1 = Me.f_endPoint.getY()
        End If
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(Me.f_AT)
        stringBuffer.appendint(rectX1)
        stringBuffer.append(Me.f_SPACE)
        stringBuffer.appendint(rectY1)
        stringBuffer.append(Me.f_SPACE)
        stringBuffer.appendint(rectX2)
        stringBuffer.append(Me.f_SPACE)
        stringBuffer.appendint(rectY2)
        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD)
        Dim rtsLayer As RTSLayer = Nothing
        If True Then
        Dim index As Integer = rtsLayerList.size() - 1
        Do While index >= 0
            rtsLayer = CType(rtsLayerList.[get](index), RTSLayer)
            stringBuffer.delete(0, stringBuffer.length())
            Dim viewPosition As ViewPositionBase = rtsLayer.getViewPosition()
            stringBuffer.append(Me.f_POSSIBLE)
            stringBuffer.append(rtsLayer.getName())
            stringBuffer.append(Me.f_SPACE)
            stringBuffer.append(Me.f_AT)
            stringBuffer.appendint((viewPosition.getX() + rtsLayer.getHalfWidth()))
            stringBuffer.append(Me.f_SPACE)
            stringBuffer.appendint((viewPosition.getY() + rtsLayer.getHalfHeight()))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD)
            If Me.f_rectangleCollisionUtil.isInside(rectX1, rectY1, rectX2, rectY2, viewPosition.getX() + rtsLayer.getHalfWidth(), viewPosition.getY() + rtsLayer.getHalfHeight()) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_ADDING).append(rtsLayer.getName())), Me, Me.f_METHOD)
                rtsLayer.[select]()
                Me.getSelectedBuildingPlayerGameInput().addSelectedRTSLayer(rtsLayer)
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Dim gameLayer As CollidableDestroyableDamageableLayer = Me.getSelectedBuildingPlayerGameInput().getLastSelectedRtsLayer()
        If Not JR.same(gameLayer, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Dim lastRTSLayer As RTSLayer = CType(gameLayer, RTSLayer)
            If Not JR.same(lastRTSLayer.getScrollSelectionForm(), ScrollSelectionForm.getNullScrollSelectionForm()) Then
                Me.updateForm(lastRTSLayer.getScrollSelectionForm(), lastRTSLayer.getRTSFormInput())
                Me.setSelectedRtsLayer(lastRTSLayer)
            End If
        End If
        Me.updatePaintable()
        End Sub
    

        Public Overloads Sub processSelectionBoxMotionInput(ByVal layerManager As AllBinaryLayerManager)
        If True Then
        Dim index As Integer = Me.getMotionGestureInputList().size() - 1
        Do While index >= 0
            Dim motionGestureEvent As MotionGestureEvent = CType(Me.getMotionGestureInputList().[get](index), MotionGestureEvent)
            Dim motionGestureInput As MotionGestureInput = motionGestureEvent.getMotionGesture()
            Dim point As GPoint = motionGestureEvent.getCurrentPoint()
            If JR.same(motionGestureInput, Me.f_touchMotionGestureFactory.f_PRESSED) Then
                Me.f_startPoint = point
                Me.f_endPoint = point
            ElseIf JR.same(motionGestureInput, Me.f_touchMotionGestureFactory.f_RELEASED) Then
                Me.f_endPoint = point
                Me.makeSelection()
                Me.f_startPoint = PointFactory.getInstance().f_ZERO_ZERO
                Me.f_endPoint = PointFactory.getInstance().f_ZERO_ZERO
            Else
                Me.f_endPoint = point
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub processMotionInput(ByVal layerManager As AllBinaryLayerManager)
        If Me.getMotionGestureInputList().size() > 0 Then
            Dim endDrag As Boolean = Me.processDraggingMotionInput(layerManager)
            If Not (Me.f_isDragging) Then
                Me.processSelectionBoxMotionInput(layerManager)
            End If
            If endDrag Then
                Me.f_isDragging = False
            End If
        End If
        Me.getMotionGestureInputList().clear()
        End Sub
    

        Public Overloads Overrides Sub setSelectedRtsFormInput(ByVal selectedRtsFormInput As RTSFormInput)
        Dim logUtil As LogUtil = LogUtil.getInstance()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START).append(StringUtil.getInstance().toString(selectedRtsFormInput))), Me, "setSelectedRtsFormInput")
        MyBase.setSelectedRtsFormInput(selectedRtsFormInput)
        Me.setSelectedRtsLayer(CollidableDestroyableDamageableLayer.getNullInstance())
        End Sub
    

        Public Overloads Sub updateFormForLayer(ByVal rtsLayer As RTSLayer)
        Dim scrollSelectionForm As ScrollSelectionForm = rtsLayer.getScrollSelectionForm()
        If (Not JR.same(scrollSelectionForm, ScrollSelectionForm.getNullScrollSelectionForm())) AndAlso (Me.getRtsPlayerLayerInterface().getGroupInterface()(0) = rtsLayer.getGroupInterface()(0)) Then
            Me.updateForm(scrollSelectionForm, rtsLayer.getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
            Me.setSelectedRtsLayer(rtsLayer)
        Else
            Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(Me.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
            Me.setSelectedRtsFormInput(Me.getRtsPlayerLayerInterface().getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
        End If
        End Sub
    

        Public Overloads Sub updateForm(ByVal scrollSelectionForm As ScrollSelectionForm, ByVal rtfFormInput As RTSFormInput)
        Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(scrollSelectionForm)
        Me.setSelectedRtsFormInput(rtfFormInput)
        End Sub
    

        Public Overloads Overrides Sub setSelectedRTSLayer(ByVal rtSLayer As CollidableDestroyableDamageableLayer, ByVal geographicMapCellPosition As GeographicMapCellPosition)
        If (Not JR.same(rtSLayer, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso (Me.getRtsPlayerLayerInterface().getGroupInterface()(0) <> rtSLayer.getGroupInterface()(0)) Then
            Me.getRtsPlayerLayerInterface().add(ErrorSound.getInstance())
            GameNotificationEventHandler.getInstance().fireEvent(Me.f_notYoursGameNotificationEvent)
            Return
        End If
        Dim gameCanvas As AllBinaryGameCanvas = Me.getGameCanvas()
        If Not JR.same(rtSLayer, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.getRtsPlayerLayerInterface().add(SelectBuildingSound.getInstance())
            Dim rtsLayer As RTSLayer = CType(rtSLayer, RTSLayer)
            rtsLayer.[select]()
            Me.updateFormForLayer(rtsLayer)
            If JR.same(gameCanvas.getGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE) Then
                If rtsLayer.isSelfUpgradeable() Then
                    gameCanvas.updateCurrentTouchInputFactory(New RTSTouchButtonsBuilder())
                Else
                    gameCanvas.updateCurrentTouchInputFactory(New NoBuildingSelectedTouchButtonsBuilder())
                End If
            Else
                Dim endLevelTouchButtonsBuilder As EndLevelTouchButtonsBuilder = New EndLevelTouchButtonsBuilder()
                If Me.f_touchButtonsBuilderFactory IsNot Nothing Then
                    endLevelTouchButtonsBuilder.add(Me.f_touchButtonsBuilderFactory.getInstance())
                End If
                gameCanvas.updateCurrentTouchInputFactory(endLevelTouchButtonsBuilder)
            End If
        Else
            Me.f_logUtil.putF("Set Player Default Form", Me, "setSelectedRTSLayer")
            Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(Me.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
            Me.setSelectedRtsFormInput(Me.getRtsPlayerLayerInterface().getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
            If JR.same(gameCanvas.getGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE) Then
                gameCanvas.updateCurrentTouchInputFactory(New NoBuildingSelectedTouchButtonsBuilder())
            Else
                Dim endLevelNoBuildingSelectedTouchButtonsBuilder As EndLevelNoBuildingSelectedTouchButtonsBuilder = New EndLevelNoBuildingSelectedTouchButtonsBuilder()
                If Me.f_touchButtonsBuilderFactory IsNot Nothing Then
                    endLevelNoBuildingSelectedTouchButtonsBuilder.add(Me.f_touchButtonsBuilderFactory.getInstance())
                End If
                gameCanvas.updateCurrentTouchInputFactory(endLevelNoBuildingSelectedTouchButtonsBuilder)
            End If
        End If
        Me.getSelectedRtsFormInput().setSelectedGeographicCellPosition(geographicMapCellPosition)
        Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(rtSLayer)
        Me.updatePaintable()
        End Sub
    

        Public Overloads Overrides Sub updatePaintable()
        Dim list As BasicArrayList = Me.getSelectedBuildingPlayerGameInput().getSelectedBasicArrayList()
        If list.size() > 1 Then
            Dim geographicMapCompositeInterface As GeographicMapCompositeInterface = CType(Me.getGameCanvas(), GeographicMapCompositeInterface)
            Dim geographicMapInterface As BasicGeographicMap = geographicMapCompositeInterface.getGeographicMapInterface()(0)
            Me.f_multiSelectPaintable.setBasicColorP(geographicMapInterface.getForegroundBasicColor())
            Me.f_multiSelectPaintable.update(list)
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(Me.f_multiSelectPaintable)
        ElseIf list.size() = 1 Then
            Dim rtsLayer As RTSLayer = CType(list.[get](0), RTSLayer)
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(rtsLayer.createHudPaintable())
        Else
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoInit(NullInitUpdatePaintable.getInstance())
        End If
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics As Graphics)
        MyBase.paint(graphics)
        If (Not JR.same(Me.f_startPoint, PointFactory.getInstance().f_ZERO_ZERO)) AndAlso (Not JR.same(Me.f_endPoint, PointFactory.getInstance().f_ZERO_ZERO)) Then
            graphics.setColor(BasicColorFactory.getInstance().f_RED.intValue())
            Dim rectX1 As Integer = Me.f_startPoint.getX()
            Dim rectY1 As Integer = Me.f_startPoint.getY()
            Dim rectX2 As Integer = Me.f_endPoint.getX()
            Dim rectY2 As Integer = Me.f_endPoint.getY()
            If rectX1 > rectX2 Then
                rectX2 = rectX1
                rectX1 = Me.f_endPoint.getX()
            End If
            If rectY1 > rectY2 Then
                rectY2 = rectY1
                rectY1 = Me.f_endPoint.getY()
            End If
            graphics.drawRect(rectX1, rectY1, rectX2 - rectX1, rectY2 - rectY1)
        End If
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureEvent(ByVal motionGestureEvent As MotionGestureEvent)
        Me.getMotionGestureInputList().add(motionGestureEvent)
        End Sub
    

        Public Overridable Overloads Sub onScrolledMotionGestureEvent(ByVal motionGestureEvent As MotionGestureEvent)
        End Sub
    

        Public Overloads Function getSelectedRtsLayer() As CollidableDestroyableDamageableLayer
        Return Me.f_selectedRtsLayer
        End Function
    

        Public Overloads Sub setSelectedRtsLayer(ByVal selectedRtsLayer As CollidableDestroyableDamageableLayer)
        Me.f_selectedRtsLayer = selectedRtsLayer
        End Sub

        Private Sub jimpl_BaseMotionGestureEventListener_onMotionGestureEvent_1(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onMotionGestureEvent
            Me.onMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_BaseMotionGestureEventListener_onScrolledMotionGestureEvent_2(ByVal jp0 As MotionGestureEvent) Implements BaseMotionGestureEventListener.onScrolledMotionGestureEvent
            Me.onScrolledMotionGestureEvent(jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

