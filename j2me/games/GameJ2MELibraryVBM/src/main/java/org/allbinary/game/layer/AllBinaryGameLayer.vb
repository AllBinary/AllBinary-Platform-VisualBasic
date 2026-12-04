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

    Public Class AllBinaryGameLayer
        Inherits AllBinaryLayer
        Implements ViewPositionEventListenerInterface, OpenGLSurfaceChangedInterface
        Public f_commonStrings As CommonStrings
        Public f_basicSetColorUtil As BasicColorSetUtil
        Public f_RED As BasicColor
        Public f_paintable As Paintable
        Public f_gameKeyEventList As BasicArrayList

        Private Sub jfields_AllBinaryGameLayer()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_basicSetColorUtil = BasicColorSetUtil.getInstance()
            Me.f_RED = BasicColorFactory.getInstance().f_RED
            Me.f_paintable = AllBinaryGameLayer.createPaintable()
            Me.f_gameKeyEventList = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function createPaintable() As Paintable
        If SWTUtil.f_isSWT Then
            Return New SWTBlackPaintable()
        End If
        Return NullPaintable.getInstance()
        End Function
    

        Public Sub New(ByVal name As String, ByVal layerInfo As Rectangle, ByVal viewPosition As ViewPositionBase)
            MyBase.New(name, layerInfo, viewPosition)
            Me.jfields_AllBinaryGameLayer()
        
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal gl_ As GL)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub move()
        End Sub
    

        Public Overridable Overloads Function getGameKeyEventList() As BasicArrayList
        Return Me.f_gameKeyEventList
        End Function
    

        Public Overridable Overloads Sub processInput(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub processTick(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Throw JR.toThrow(New JException(Me.f_commonStrings.f_NOT_IMPLEMENTED))
        End Sub
    

        Public Overridable Overloads Sub onEvent(ByVal eventObject As AllBinaryEventObject)
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub onViewPositionChangeEvent()
        Me.onChangeEvent(Me.f_viewPositionEvent)
        End Sub
    

        Public Overloads Overrides Sub onChangeEvent(ByVal layerManagerEvent_ As ViewPositionEvent)
        If GameLayerUtil.isOnScreen(Me) Then
            Me.setVisible(True)
        Else
            Me.setVisible(False)
        End If
        End Sub
    

        Public Overridable Overloads Sub paintFirst(ByVal graphics_ As Graphics)
        Me.f_paintable.paint(graphics_)
        End Sub
    

        Public Overridable Overloads Sub paintDebug(ByVal graphics_ As Graphics)
        Dim viewPosition As ViewPositionBase = Me.getViewPosition()
        Dim viewX As Integer = viewPosition.getX()
        Dim viewY As Integer = viewPosition.getY()
        Me.f_basicSetColorUtil.setBasicColorP(graphics_, Me.f_RED)
        graphics_.drawRect(viewX, viewY, Me.getWidth(), Me.getHeight())
        End Sub
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        MyBase.setLayerWidth(width)
        Me.setHalfWidth(width >> 1)
        End Sub
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        MyBase.setLayerHeight(height)
        Me.setHalfHeight(height >> 1)
        End Sub

        Private Sub jimpl_ViewPositionEventListenerInterface_onChangeEvent_1(ByVal jp0 As ViewPositionEvent) Implements ViewPositionEventListenerInterface.onChangeEvent
            Me.onChangeEvent(jp0)
        End Sub

        Private Sub jimpl_OpenGLSurfaceChangedInterface_set_1(ByVal jp0 As GL) Implements OpenGLSurfaceChangedInterface.[set]
            Me.[set](jp0)
        End Sub

        Private Sub jimpl_EventListenerInterface_onEvent_1(ByVal jp0 As AllBinaryEventObject) Implements EventListenerInterface.onEvent
            Me.onEvent(jp0)
        End Sub
    End Class

End Namespace

