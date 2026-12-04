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
        Public f_logUtil As LogUtil
        Public f_notificationManager As NotificationManager
        Public f_notificationBuilder As NotificationBuilder
        Public Shared f_SINGLETON As NotificationUtil

        Shared Sub New()
            NotificationUtil.f_SINGLETON = New NotificationUtil()
        End Sub

        Private Sub jfields_NotificationUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_notificationManager = CType(ResourceUtil.getInstance().getContext().getSystemService(Context.f_NOTIFICATION_SERVICE), NotificationManager)
        End Sub
    

        Public Shared Overloads Function getInstance() As NotificationUtil
        Return NotificationUtil.f_SINGLETON
        End Function
    

        Public Sub New()
            Me.jfields_NotificationUtil()
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        If SDK_VERSION > 22 Then
            Me.f_notificationBuilder = New NotificationBuilderAPI23()
        Else
            Me.f_notificationBuilder = NotificationBuilder.f_NULL_NOTIFICATION_BUILDER
        End If
        End Sub
    

        Public Overridable Overloads Sub notify(ByVal command_ As Command, ByVal resource As String, ByVal message As String)
        Dim context As Context = ResourceUtil.getInstance().getContext()
        Dim intent As Intent = CommandUriAction.getInstance().getIntent(command_)
        Dim integer_ As Object = ResourceUtil.getInstance().getResourceId(resource)
        Dim FLAG_IMMUTABLE As Integer = 1 << 26
        Dim SDK_VERSION As Integer = AndroidInfoFactory.getInstance().getVersion()
        Dim pendingIntent As PendingIntent = PendingIntent.getActivity(context, 0, intent, If(SDK_VERSION > 22, FLAG_IMMUTABLE, 0))
        If Me.f_notificationBuilder Is Nothing Then
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.putF(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_NOT_IMPLEMENTED)
            Return
        End If
        Me.f_notificationBuilder.build(context, command_, message, integer_, pendingIntent)
        End Sub
    End Class

End Namespace

