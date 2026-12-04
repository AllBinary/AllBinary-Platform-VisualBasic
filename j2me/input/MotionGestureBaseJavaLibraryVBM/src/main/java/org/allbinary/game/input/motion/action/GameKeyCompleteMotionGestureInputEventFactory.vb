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

    Public Class GameKeyCompleteMotionGestureInputEventFactory
        Public f_logUtil As LogUtil
        Public f_eventList As BasicArrayList
        Public Shared f_SINGLETON As GameKeyCompleteMotionGestureInputEventFactory

        Shared Sub New()
            GameKeyCompleteMotionGestureInputEventFactory.f_SINGLETON = New GameKeyCompleteMotionGestureInputEventFactory()
        End Sub

        Public Sub New()
            Me.jfields_GameKeyCompleteMotionGestureInputEventFactory()
        End Sub

        Private Sub jfields_GameKeyCompleteMotionGestureInputEventFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_eventList = New BasicArrayListD()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameKeyCompleteMotionGestureInputEventFactory
        Return GameKeyCompleteMotionGestureInputEventFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub add(ByVal gameKeyCompleteMotionGestureInputEvent_ As GameKeyCompleteMotionGestureInputEvent)
        Me.f_eventList.add(gameKeyCompleteMotionGestureInputEvent_)
        End Sub
    

        Public Overridable Overloads Sub updateAll()
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).appendint(Me.f_eventList.size())), Me, "updateAll")
        If True Then
        Dim index As Integer = Me.f_eventList.size() - 1
        Do While index >= 0
            Dim gameKeyCompleteMotionGestureInputEvent_ As GameKeyCompleteMotionGestureInputEvent = CType(Me.f_eventList.f_objectArray(index), GameKeyCompleteMotionGestureInputEvent)
            gameKeyCompleteMotionGestureInputEvent_.update()
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

