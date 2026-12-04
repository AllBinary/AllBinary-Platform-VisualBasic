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

    Public Class NoGameNotificationHudSingleton
        Public f_logUtil As LogUtil
        Public f_gameNotificationHud As GameNotificationHud
        Public Shared f_instance As NoGameNotificationHudSingleton

        Shared Sub New()
            NoGameNotificationHudSingleton.f_instance = New NoGameNotificationHudSingleton()
        End Sub

        Private Sub jfields_NoGameNotificationHudSingleton()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_gameNotificationHud = GameNotificationHud.f_NULL_GAME_NOTIFICATION
        End Sub
    

        Public Shared Overloads Function getInstance() As NoGameNotificationHudSingleton
        Return NoGameNotificationHudSingleton.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_NoGameNotificationHudSingleton()
        Try
            Dim basicHudFactory_ As BasicHudFactory = BasicHudFactory.getInstance()
            Me.f_gameNotificationHud = New NoGameGameNotificationHud()
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Function getGameNotificationHud() As GameNotificationHud
        Return Me.f_gameNotificationHud
        End Function
    End Class

End Namespace

