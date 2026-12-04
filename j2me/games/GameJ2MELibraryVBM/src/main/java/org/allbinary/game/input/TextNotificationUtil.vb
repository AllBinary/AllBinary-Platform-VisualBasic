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

    Public Class TextNotificationUtil
        Public f_TWO As Object
        Public f_FALSE As Object
        Public f_gameNotificationEventHandler As GameNotificationEventHandler
        Public Shared f_instance As TextNotificationUtil

        Shared Sub New()
            TextNotificationUtil.f_instance = New TextNotificationUtil()
        End Sub

        Public Sub New()
            Me.jfields_TextNotificationUtil()
        End Sub

        Private Sub jfields_TextNotificationUtil()
            Me.f_TWO = SmallIntegerSingletonFactory.getInstance().getAt(2)
            Me.f_FALSE = BooleanFactory.getInstance().f_FALSE
            Me.f_gameNotificationEventHandler = GameNotificationEventHandler.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As TextNotificationUtil
        Return TextNotificationUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub fireError(ByVal message As String)
        PrimaryPlayerQueueFactory.getInstance().add(ErrorSound.getInstance())
        Me.fire(message)
        End Sub
    

        Public Overridable Overloads Sub fireNew(ByVal message As String)
        PrimaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
        Me.fire(message)
        End Sub
    

        Public Overridable Overloads Sub fireSuccess(ByVal message As String)
        PrimaryPlayerQueueFactory.getInstance().add(SelectSound.getInstance())
        Me.fire(message)
        End Sub
    

        Public Overridable Overloads Sub fire(ByVal message As String)
        Dim gameNotificationEvent_ As GameNotificationEvent = New GameNotificationEvent(Me, message, Me.f_TWO, BasicColorFactory.getInstance().f_RED, Me.f_FALSE)
        Me.f_gameNotificationEventHandler.fireEvent(gameNotificationEvent_)
        End Sub
    End Class

End Namespace

