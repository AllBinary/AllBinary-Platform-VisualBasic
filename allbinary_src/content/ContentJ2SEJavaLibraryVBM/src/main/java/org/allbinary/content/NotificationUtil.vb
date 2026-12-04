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

    Public Class NotificationUtil
        Public f_notificationManager As NotificationManager
        Public Shared f_SINGLETON As NotificationUtil

        Shared Sub New()
            NotificationUtil.f_SINGLETON = New NotificationUtil()
        End Sub

        Public Sub New()
            Me.jfields_NotificationUtil()
        End Sub

        Private Sub jfields_NotificationUtil()
            Me.f_notificationManager = CType(ResourceUtil.getInstance().getContext().getSystemService(Context.f_NOTIFICATION_SERVICE), NotificationManager)
        End Sub
    

        Public Shared Overloads Function getInstance() As NotificationUtil
        Return NotificationUtil.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub notify(ByVal command_ As Command, ByVal resource As String, ByVal message As String)
        Dim context As Context = ResourceUtil.getInstance().getContext()
        Dim intent As Intent = CommandUriAction.getInstance().getIntent(command_)
        Dim integer_ As Object = ResourceUtil.getInstance().getResourceId(resource)
        Dim notification As Notification = New Notification(JR.intValue(integer_), message, JSystem.currentTimeMillis())
        Dim pendingIntent As PendingIntent = PendingIntent.getActivity(context, 0, intent, 0)
        notification.setLatestEventInfo(context, command_.getLabel(), message, pendingIntent)
        Me.f_notificationManager.notify(TsUtil.getInstance().hashCode(command_), notification)
        End Sub
    End Class

End Namespace

