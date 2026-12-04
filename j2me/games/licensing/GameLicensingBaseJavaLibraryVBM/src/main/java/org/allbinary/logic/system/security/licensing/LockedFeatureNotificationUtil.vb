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

    Public Class LockedFeatureNotificationUtil
        Public f_gameNotificationEvent As GameNotificationEvent
        Public Shared f_instance As LockedFeatureNotificationUtil

        Shared Sub New()
            LockedFeatureNotificationUtil.f_instance = New LockedFeatureNotificationUtil()
        End Sub

        Public Sub New()
            Me.jfields_LockedFeatureNotificationUtil()
        End Sub

        Private Sub jfields_LockedFeatureNotificationUtil()
            Me.f_gameNotificationEvent = New GameNotificationEvent(Me, LicenseStrings.getInstance().f_LOCKED, SmallIntegerSingletonFactory.getInstance().getAt(3), BasicColorFactory.getInstance().f_RED, BooleanFactory.getInstance().f_FALSE)
        End Sub
    

        Public Shared Overloads Function getInstance() As LockedFeatureNotificationUtil
        Return LockedFeatureNotificationUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub fire()
        PrimaryPlayerQueueFactory.getInstance().add(ErrorSound.getInstance())
        GameNotificationEventHandler.getInstance().fireEvent(Me.f_gameNotificationEvent)
        End Sub
    

        Public Overridable Overloads Sub fireWithColor(ByVal basicColor_ As BasicColor)
        PrimaryPlayerQueueFactory.getInstance().add(ErrorSound.getInstance())
        Me.f_gameNotificationEvent.setBasicColorP(basicColor_)
        GameNotificationEventHandler.getInstance().fireEvent(Me.f_gameNotificationEvent)
        End Sub
    End Class

End Namespace

