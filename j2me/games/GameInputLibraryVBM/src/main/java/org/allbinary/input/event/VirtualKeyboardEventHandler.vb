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

    Public Class VirtualKeyboardEventHandler
        Inherits BasicEventHandler
        Public f_SHOW_EVENT As VirtualKeyboardEvent
        Public f_HIDE_EVENT As VirtualKeyboardEvent
        Public Shared f_gameKeyEventHandler As VirtualKeyboardEventHandler

        Shared Sub New()
            VirtualKeyboardEventHandler.f_gameKeyEventHandler = New VirtualKeyboardEventHandler()
        End Sub

        Private Sub jfields_VirtualKeyboardEventHandler()
            Me.f_SHOW_EVENT = New VirtualKeyboardEvent(BooleanFactory.getInstance().f_TRUE)
            Me.f_HIDE_EVENT = New VirtualKeyboardEvent(BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Sub New()
            Me.jfields_VirtualKeyboardEventHandler()
        End Sub
    

        Public Shared Overloads Function getInstance() As VirtualKeyboardEventHandler
        Return VirtualKeyboardEventHandler.f_gameKeyEventHandler
        End Function
    

        Public Overloads Overrides Sub process(ByVal eventObject As AllBinaryEventObject, ByVal eventListenerInterface_ As EventListenerInterface)
        Dim virtualKeyboardEventListenerInterface_ As VirtualKeyboardEventListenerInterface = CType(eventListenerInterface_, VirtualKeyboardEventListenerInterface)
        virtualKeyboardEventListenerInterface_.onVirtualKeyboardEvent(CType(eventObject, VirtualKeyboardEvent))
        End Sub
    

        Public Overridable Overloads Sub open()
        Try
            Thread.sleep(120)
            Me.fireEvent(Me.f_SHOW_EVENT)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "open", e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub close()
        Try
            Thread.sleep(120)
            Me.fireEvent(Me.f_HIDE_EVENT)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_CLOSE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

