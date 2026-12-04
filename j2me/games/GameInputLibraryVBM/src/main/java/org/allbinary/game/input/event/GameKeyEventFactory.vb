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

    Public Class GameKeyEventFactory
        Public f_logUtil As LogUtil
        Public f_TOUCH_BUTTON_SOURCE_ID As Integer
        Public f_MOTION_GESTURE_SOURCE_ID As Integer
        Public f_MAX_SOURCES As Integer
        Public f_ARRAY As GameKeyEvent()()
        Public Shared f_instance As Object

        Shared Sub New()
            GameKeyEventFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_GameKeyEventFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_TOUCH_BUTTON_SOURCE_ID = 2
            Me.f_MOTION_GESTURE_SOURCE_ID = 3
            Me.f_MAX_SOURCES = 4
            Me.f_ARRAY = JR.newArray2(Of GameKeyEvent)(Me.f_MAX_SOURCES, InputFactory.getInstance().f_MAX)
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyEventFactory
        If JR.same(GameKeyEventFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            GameKeyEventFactory.f_instance = New GameKeyEventFactory()
        End If
        Return CType(GameKeyEventFactory.f_instance, GameKeyEventFactory)
        End Function
    

        Public Sub New()
            Me.jfields_GameKeyEventFactory()
        End Sub
    

        Public Overridable Overloads Sub init()
        Dim nullUtil_ As NullUtil = NullUtil.getInstance()
        Dim size As Integer = InputFactory.getInstance().f_MAX
        If True Then
        Dim index As Integer = Me.f_MAX_SOURCES
        Do While (JR.preDec(index)) >= 0
            If True Then
            Dim index2 As Integer = size
            Do While (JR.preDec(index2)) >= 0
                Me.f_ARRAY(index)(index2) = GameKeyEvent.createEvent(nullUtil_.f_NULL_OBJECT, index, index2)
            jcontinue2:
            Loop
            End If
            jbreak2:
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Function getInstanceForKey(ByVal anyType As GameKeyEventSourceInterface, ByVal key As Integer) As GameKeyEvent
        Dim gameKeyEvent_ As GameKeyEvent = Me.f_ARRAY(anyType.getSourceId())(key)
        Return gameKeyEvent_
        End Function
    

        Public Overridable Overloads Function getInstanceForInput(ByVal anyType As GameKeyEventSourceInterface, ByVal input_ As Input) As GameKeyEvent
        Dim gameKeyEvent_ As GameKeyEvent = Me.f_ARRAY(anyType.getSourceId())(input_.getId())
        Return gameKeyEvent_
        End Function
    End Class

End Namespace

