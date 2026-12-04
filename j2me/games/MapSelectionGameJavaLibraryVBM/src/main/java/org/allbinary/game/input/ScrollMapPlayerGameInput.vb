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

    Public Class ScrollMapPlayerGameInput
        Inherits PlayerGameInput
        Public f_inputProcessorArray As GameInputProcessor()
        Public f_border As Integer
        Public f_inputList As BasicArrayList
        Public f_isSingleKeyProcessing As Boolean
        Public f_geographicMapInterface As BasicGeographicMap
        Public f_maxBottom As Integer
        Public f_maxRight As Integer
        Public f_scrollMapEvent As ScrollMapEvent

        Private Sub jfields_ScrollMapPlayerGameInput()
            Me.f_inputProcessorArray = New GameInputProcessor((InputFactory.getInstance().f_MAX) - 1) {}
            Me.f_border = 150
            Me.f_isSingleKeyProcessing = Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_REPEAT_PRESS) OrElse Features.getInstance().isFeature(InputFeatureFactory.getInstance().f_SINGLE_KEY_PRESS)
            Me.f_scrollMapEvent = New ScrollMapEvent(Me)
        End Sub
    

        Public Sub New(ByVal geographicMapInterface_ As BasicGeographicMap, ByVal list As BasicArrayList, ByVal playerInputId As Integer)
            MyBase.New(list, New BasicArrayListD(), playerInputId)
            Me.jfields_ScrollMapPlayerGameInput()
        
        Me.initInputProcessors()
        Me.f_geographicMapInterface = geographicMapInterface_
        Me.f_inputList = list
        Me.init()
        End Sub
    

        Public Overloads Sub move(ByVal dx As Integer, ByVal dy As Integer)
        Dim terrainTiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        terrainTiledLayer.moveDXY(-(dx), -(dy))
        Me.f_scrollMapEvent.setDxDy(-(dx), -(dy))
        ScrollMapEventHandler.getInstance().fireEvent(Me.f_scrollMapEvent)
        End Sub
    

        Public Overridable Overloads Sub init()
        Me.f_maxBottom = Me.getSpecialHeight()
        Me.f_maxRight = Me.getSpecialWidth()
        End Sub
    

        Public Overridable Overloads Sub scrollMiddleX()
        Dim terrainTiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        Me.move(-(terrainTiledLayer.getXP()), 0)
        If terrainTiledLayer.getWidth() < displayInfo.getLastWidth() Then
            Dim diffX As Integer = ((displayInfo.getLastWidth() - terrainTiledLayer.getWidth()) >> 1)
            Me.move(-(diffX), 0)
        Else
            Dim diffX As Integer = ((terrainTiledLayer.getWidth() - displayInfo.getLastWidth()) >> 1)
            Me.move(diffX, 0)
        End If
        End Sub
    

        Public Overridable Overloads Sub scrollY(ByVal anchor As Integer)
        Dim terrainTiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If anchor = Graphics.f_TOP Then
            Me.f_logUtil.putF("Top", Me, "scrollY")
        ElseIf anchor = Graphics.f_BOTTOM Then
            Me.f_logUtil.putF("Bottom", Me, "scrollY")
            Dim diffY As Integer = (terrainTiledLayer.getHeight() - displayInfo.getLastHeight())
            Me.move(0, diffY)
        ElseIf anchor = Graphics.f_VCENTER Then
            Me.f_logUtil.putF("Center", Me, "scrollY")
            Dim diffY As Integer = (terrainTiledLayer.getHeight() - displayInfo.getLastHeight()) \ 2
            Me.move(0, diffY)
        Else
            Throw JR.toThrow(New JException("No Such Anchor Supported"))
        End If
        End Sub
    

        Public Overridable Overloads Sub up()
        Dim y As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP() - 10
        If Me.keepOnMapMinY(y) Then
            Me.move(0, -10)
        End If
        End Sub
    

        Public Overridable Overloads Sub down()
        Dim y As Integer = (-(Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP())) + 10
        If Me.keepOnMapMaxY(y) Then
            Me.move(0, 10)
        End If
        End Sub
    

        Public Overridable Overloads Sub right()
        Dim x As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP() + 10
        If Me.keepOnMapMinX(x) Then
            Me.move(10, 0)
        End If
        End Sub
    

        Public Overridable Overloads Sub left()
        Dim x As Integer = (-(Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP())) - 10
        If Me.keepOnMapMaxX(x) Then
            Me.move(-10, 0)
        End If
        End Sub
    

        Public Overridable Overloads Sub initInputProcessors()
        Me.f_inputProcessorArray(Canvas.f_UP) = New ScrollMapUpGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_DOWN) = New ScrollMapDownGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM9) = New ScrollMapRightGameInputProcessor(Me)
        Me.f_inputProcessorArray(Canvas.f_KEY_NUM7) = New ScrollMapLeftGameInputProcessor(Me)
        GameInputProcessorUtil.init(Me.f_inputProcessorArray)
        End Sub
    

        Public Overridable Overloads Sub processInputKey(ByVal key As Integer)
        Me.f_inputProcessorArray(key).processEvent(AllBinaryGameLayerManager.getNullInstance(), GameKeyEvent.f_NONE)
        End Sub
    

        Public Overridable Overloads Sub processInput(ByVal layerManager_ As AllBinaryLayerManager)
        Try
            Dim size As Integer = Me.f_inputList.size()
            Dim key As Integer = 0
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim gameKeyEvent_ As GameKeyEvent = CType(Me.f_inputList.[get](index), GameKeyEvent)
                key = gameKeyEvent_.getKey()
                Me.processInputKey(key)
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If Me.f_isSingleKeyProcessing Then
                Me.clear()
            Else
                Me.update()
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_gameInputStrings.f_PROCESS_INPUT, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Function getSpecialHeight() As Integer
        Dim terrainTiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If terrainTiledLayer.getHeight() > displayInfo.getLastHeight() Then
            Return terrainTiledLayer.getHeight() - displayInfo.getLastHeight()
        Else
            Return (displayInfo.getLastHeight() - terrainTiledLayer.getHeight()) + terrainTiledLayer.getCellHeight()
        End If
        End Function
    

        Public Overloads Function getSpecialWidth() As Integer
        Dim terrainTiledLayer As AllBinaryTiledLayer = Me.f_geographicMapInterface.getAllBinaryTiledLayer()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If terrainTiledLayer.getWidth() > displayInfo.getLastWidth() Then
            Return terrainTiledLayer.getWidth() - displayInfo.getLastWidth()
        Else
            Return (displayInfo.getLastWidth() - terrainTiledLayer.getWidth()) + terrainTiledLayer.getCellWidth()
        End If
        End Function
    

        Public Overridable Overloads Function keepOnMapMaxY(ByVal newY As Integer) As Boolean
        Dim y As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP()
        If y > (Me.f_maxBottom + Me.f_border) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function keepOnMapMinY(ByVal newY As Integer) As Boolean
        Dim y As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getYP()
        If y < (-(Me.f_border)) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function keepOnMapMaxX(ByVal newX As Integer) As Boolean
        Dim x As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getXP()
        If x < ((-(Me.f_maxRight)) - Me.f_border) Then
            Return False
        Else
            Return True
        End If
        End Function
    

        Public Overridable Overloads Function keepOnMapMinX(ByVal newX As Integer) As Boolean
        Dim x As Integer = Me.f_geographicMapInterface.getAllBinaryTiledLayer().getXP()
        If x > Me.f_border Then
            Return False
        Else
            Return True
        End If
        End Function
    End Class

End Namespace

