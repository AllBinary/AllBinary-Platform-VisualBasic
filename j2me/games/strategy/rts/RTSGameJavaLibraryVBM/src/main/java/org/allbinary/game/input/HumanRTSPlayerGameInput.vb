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
    

        Public Sub New(ByVal gameCanvas As AllBinaryGameCanvas, ByVal inputList As BasicArrayList, ByVal playerInputId As Integer, ByVal towerInfoPaintable As RTSLayerInfoPaintable, ByVal rtsPlayerLayerInterface_ As RTSPlayerLayerInterface, ByVal layerPositionFinderInterface_ As LayerPositionFinderInterface, ByVal selectRTSLayerVisitorFactoryInterface_ As SelectRTSLayerVisitorFactoryInterface, ByVal touchButtonsBuilderFactory_ As TouchButtonsBuilderFactory)
            MyBase.New(gameCanvas, inputList, playerInputId, towerInfoPaintable, rtsPlayerLayerInterface_, layerPositionFinderInterface_, selectRTSLayerVisitorFactoryInterface_)
            Me.jfields_HumanRTSPlayerGameInput()
        
        Me.f_touchButtonsBuilderFactory = touchButtonsBuilderFactory_
        Dim basicColorFactory_ As BasicColorFactory = BasicColorFactory.getInstance()
        Me.f_notYoursGameNotificationEvent = New GameNotificationEvent(Me, RTSGameStrings.getInstance().f_NOT_YOURS, SmallIntegerSingletonFactory.getInstance().getAt(2), basicColorFactory_.f_PINK, BooleanFactory.getInstance().f_FALSE)
        BasicMotionGesturesHandler.getInstance().addListenerInterface(Me)
        End Sub
    

        Public Overloads Overrides Sub setAllBinaryGameLayerManager(ByVal allBinaryGameLayerManager_ As AllBinaryGameLayerManager)
        Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(allBinaryGameLayerManager_, GeographicMapCompositeInterface)
        Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
        Me.f_notYoursGameNotificationEvent.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
        End Sub
    

        Public Overloads Function processDraggingMotionInput(ByVal layerManager_ As AllBinaryLayerManager) As Boolean
        Dim motionGestureEvent_ As MotionGestureEvent = CType(Me.getMotionGestureInputList().[get](Me.getMotionGestureInputList().size() - 1), MotionGestureEvent)
        Dim motionGestureInput_ As MotionGestureInput = motionGestureEvent_.getMotionGesture()
        Dim rtsFormInput_ As RTSFormInput = Me.getSelectedRtsFormInput()
        If JR.same(motionGestureInput_, Me.f_PRESSED) Then
            Dim point_ As GPoint = motionGestureEvent_.getCurrentPoint()
            If Me.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point_) Then
                Me.f_isDragging = rtsFormInput_.processSticky(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager_, point_)
            End If
        ElseIf JR.same(motionGestureInput_, Me.f_RELEASED) Then
            Dim point_ As GPoint = motionGestureEvent_.getCurrentPoint()
            If Me.getRtsPlayerLayerInterface().getCurrentScrollSelectionForm().isInForm(point_) Then
                rtsFormInput_.processAtPoint(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager_, point_)
            ElseIf rtsFormInput_.isStickyItemSelected() Then
                Dim previousRtsFormInput As RTSFormInput = rtsFormInput_
                Me.[select](motionGestureEvent_)
                Me.getSelectedBuildingPlayerGameInput().selectAllPreselected()
                previousRtsFormInput.processAtPoint(Me.getSelectedRtsLayer(), Me.getRtsPlayerLayerInterface(), layerManager_, point_)
                Me.getSelectedBuildingPlayerGameInput().deselectAllPreselected()
            Else
                Me.[select](motionGestureEvent_)
            End If
            rtsFormInput_.setStickyItemSelected(False)
            rtsFormInput_.setSelectedStickyItem(ABCustomItem.getNullInstance())
            rtsFormInput_.setSelectedStickyItemIndex(-1)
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
        Dim rtsLayer_ As RTSLayer = Nothing
        If True Then
        Dim index As Integer = rtsLayerList.size() - 1
        Do While index >= 0
            rtsLayer_ = CType(rtsLayerList.[get](index), RTSLayer)
            stringBuffer.delete(0, stringBuffer.length())
            Dim viewPosition As ViewPositionBase = rtsLayer_.getViewPosition()
            stringBuffer.append(Me.f_POSSIBLE)
            stringBuffer.append(rtsLayer_.getName())
            stringBuffer.append(Me.f_SPACE)
            stringBuffer.append(Me.f_AT)
            stringBuffer.appendint((viewPosition.getX() + rtsLayer_.getHalfWidth()))
            stringBuffer.append(Me.f_SPACE)
            stringBuffer.appendint((viewPosition.getY() + rtsLayer_.getHalfHeight()))
            Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_METHOD)
            If Me.f_rectangleCollisionUtil.isInside(rectX1, rectY1, rectX2, rectY2, viewPosition.getX() + rtsLayer_.getHalfWidth(), viewPosition.getY() + rtsLayer_.getHalfHeight()) Then
                Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_ADDING).append(rtsLayer_.getName())), Me, Me.f_METHOD)
                rtsLayer_.[select]()
                Me.getSelectedBuildingPlayerGameInput().addSelectedRTSLayer(rtsLayer_)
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
    

        Public Overloads Sub processSelectionBoxMotionInput(ByVal layerManager_ As AllBinaryLayerManager)
        If True Then
        Dim index As Integer = Me.getMotionGestureInputList().size() - 1
        Do While index >= 0
            Dim motionGestureEvent_ As MotionGestureEvent = CType(Me.getMotionGestureInputList().[get](index), MotionGestureEvent)
            Dim motionGestureInput_ As MotionGestureInput = motionGestureEvent_.getMotionGesture()
            Dim point_ As GPoint = motionGestureEvent_.getCurrentPoint()
            If JR.same(motionGestureInput_, Me.f_touchMotionGestureFactory.f_PRESSED) Then
                Me.f_startPoint = point_
                Me.f_endPoint = point_
            ElseIf JR.same(motionGestureInput_, Me.f_touchMotionGestureFactory.f_RELEASED) Then
                Me.f_endPoint = point_
                Me.makeSelection()
                Me.f_startPoint = PointFactory.getInstance().f_ZERO_ZERO
                Me.f_endPoint = PointFactory.getInstance().f_ZERO_ZERO
            Else
                Me.f_endPoint = point_
            End If
        jcontinue2:
            index -= 1
        Loop
        End If
        jbreak2:
        End Sub
    

        Public Overloads Overrides Sub processMotionInput(ByVal layerManager_ As AllBinaryLayerManager)
        If Me.getMotionGestureInputList().size() > 0 Then
            Dim endDrag As Boolean = Me.processDraggingMotionInput(layerManager_)
            If Not (Me.f_isDragging) Then
                Me.processSelectionBoxMotionInput(layerManager_)
            End If
            If endDrag Then
                Me.f_isDragging = False
            End If
        End If
        Me.getMotionGestureInputList().clear()
        End Sub
    

        Public Overloads Overrides Sub setSelectedRtsFormInput(ByVal selectedRtsFormInput As RTSFormInput)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START).append(StringUtil.getInstance().toString(selectedRtsFormInput))), Me, "setSelectedRtsFormInput")
        MyBase.setSelectedRtsFormInput(selectedRtsFormInput)
        Me.setSelectedRtsLayer(CollidableDestroyableDamageableLayer.getNullInstance())
        End Sub
    

        Public Overloads Sub updateFormForLayer(ByVal rtsLayer_ As RTSLayer)
        Dim scrollSelectionForm_ As ScrollSelectionForm = rtsLayer_.getScrollSelectionForm()
        If (Not JR.same(scrollSelectionForm_, ScrollSelectionForm.getNullScrollSelectionForm())) AndAlso (JR.same(Me.getRtsPlayerLayerInterface().getGroupInterface()(0), rtsLayer_.getGroupInterface()(0))) Then
            Me.updateForm(scrollSelectionForm_, rtsLayer_.getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
            Me.setSelectedRtsLayer(rtsLayer_)
        Else
            Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(Me.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
            Me.setSelectedRtsFormInput(Me.getRtsPlayerLayerInterface().getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
        End If
        End Sub
    

        Public Overloads Sub updateForm(ByVal scrollSelectionForm_ As ScrollSelectionForm, ByVal rtfFormInput As RTSFormInput)
        Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(scrollSelectionForm_)
        Me.setSelectedRtsFormInput(rtfFormInput)
        End Sub
    

        Public Overloads Overrides Sub setSelectedRTSLayer(ByVal rtSLayer_u2_ As CollidableDestroyableDamageableLayer, ByVal geographicMapCellPosition_ As GeographicMapCellPosition)
        If (Not JR.same(rtSLayer_u2_, CollidableDestroyableDamageableLayer.getNullInstance())) AndAlso (Not JR.same(Me.getRtsPlayerLayerInterface().getGroupInterface()(0), rtSLayer_u2_.getGroupInterface()(0))) Then
            Me.getRtsPlayerLayerInterface().add(ErrorSound.getInstance())
            GameNotificationEventHandler.getInstance().fireEvent(Me.f_notYoursGameNotificationEvent)
            Return
        End If
        Dim gameCanvas As AllBinaryGameCanvas = Me.getGameCanvas()
        If Not JR.same(rtSLayer_u2_, CollidableDestroyableDamageableLayer.getNullInstance()) Then
            Me.getRtsPlayerLayerInterface().add(SelectBuildingSound.getInstance())
            Dim rtsLayer_u1_ As RTSLayer = CType(rtSLayer_u2_, RTSLayer)
            rtsLayer_u1_.[select]()
            Me.updateFormForLayer(rtsLayer_u1_)
            If JR.same(gameCanvas.getGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE) Then
                If rtsLayer_u1_.isSelfUpgradeable() Then
                    gameCanvas.updateCurrentTouchInputFactory(New RTSTouchButtonsBuilder())
                Else
                    gameCanvas.updateCurrentTouchInputFactory(New NoBuildingSelectedTouchButtonsBuilder())
                End If
            Else
                Dim endLevelTouchButtonsBuilder_ As EndLevelTouchButtonsBuilder = New EndLevelTouchButtonsBuilder()
                If Me.f_touchButtonsBuilderFactory IsNot Nothing Then
                    endLevelTouchButtonsBuilder_.add(Me.f_touchButtonsBuilderFactory.getInstance())
                End If
                gameCanvas.updateCurrentTouchInputFactory(endLevelTouchButtonsBuilder_)
            End If
        Else
            Me.f_logUtil.putF("Set Player Default Form", Me, "setSelectedRTSLayer")
            Me.getRtsPlayerLayerInterface().setCurrentScrollSelectionForm(Me.getRtsPlayerLayerInterface().getBuildingScrollSelectionForm())
            Me.setSelectedRtsFormInput(Me.getRtsPlayerLayerInterface().getRTSFormInput())
            Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(CollidableDestroyableDamageableLayer.getNullInstance())
            If JR.same(gameCanvas.getGameState(), Me.f_gameStateFactory.f_PLAYING_GAME_STATE) Then
                gameCanvas.updateCurrentTouchInputFactory(New NoBuildingSelectedTouchButtonsBuilder())
            Else
                Dim endLevelNoBuildingSelectedTouchButtonsBuilder_ As EndLevelNoBuildingSelectedTouchButtonsBuilder = New EndLevelNoBuildingSelectedTouchButtonsBuilder()
                If Me.f_touchButtonsBuilderFactory IsNot Nothing Then
                    endLevelNoBuildingSelectedTouchButtonsBuilder_.add(Me.f_touchButtonsBuilderFactory.getInstance())
                End If
                gameCanvas.updateCurrentTouchInputFactory(endLevelNoBuildingSelectedTouchButtonsBuilder_)
            End If
        End If
        Me.getSelectedRtsFormInput().setSelectedGeographicCellPosition(geographicMapCellPosition_)
        Me.getSelectedBuildingPlayerGameInput().setSelectedRTSLayer(rtSLayer_u2_)
        Me.updatePaintable()
        End Sub
    

        Public Overloads Overrides Sub updatePaintable()
        Dim list As BasicArrayList = Me.getSelectedBuildingPlayerGameInput().getSelectedBasicArrayList()
        If list.size() > 1 Then
            Dim geographicMapCompositeInterface_ As GeographicMapCompositeInterface = CType(Me.getGameCanvas(), GeographicMapCompositeInterface)
            Dim geographicMapInterface_ As BasicGeographicMap = geographicMapCompositeInterface_.getGeographicMapInterface()(0)
            Me.f_multiSelectPaintable.setBasicColorP(geographicMapInterface_.getForegroundBasicColor())
            Me.f_multiSelectPaintable.update(list)
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(Me.f_multiSelectPaintable)
        ElseIf list.size() = 1 Then
            Dim rtsLayer_ As RTSLayer = CType(list.[get](0), RTSLayer)
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoSelection(rtsLayer_.createHudPaintable())
        Else
            Me.getRTSLayerInfoPaintable().updateRTSLayerInfoInit(NullInitUpdatePaintable.getInstance())
        End If
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        If (Not JR.same(Me.f_startPoint, PointFactory.getInstance().f_ZERO_ZERO)) AndAlso (Not JR.same(Me.f_endPoint, PointFactory.getInstance().f_ZERO_ZERO)) Then
            graphics_.setColor(BasicColorFactory.getInstance().f_RED.intValue())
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
            graphics_.drawRect(rectX1, rectY1, rectX2 - rectX1, rectY2 - rectY1)
        End If
        End Sub
    

        Public Overridable Overloads Sub onMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
        Me.getMotionGestureInputList().add(motionGestureEvent_)
        End Sub
    

        Public Overridable Overloads Sub onScrolledMotionGestureEvent(ByVal motionGestureEvent_ As MotionGestureEvent)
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

