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

    Public Class UserEmailEventListenerModule
        Implements UserEmailEventListenerInterface
        Public f_logUtil As LogUtil
        Public f_userInterface As UserInterface

        Private Sub jfields_UserEmailEventListenerModule()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal userInterface_ As UserInterface)
            Me.jfields_UserEmailEventListenerModule()
        Me.f_userInterface = userInterface_
        End Sub
    

        Public Overridable Overloads Sub onEmailSendFailure(ByVal emailEvent_ As EmailEvent)
        Dim [to] As String = Me.f_userInterface.getSecondaryEmail()
        Dim email_ As BasicEmail = New BasicEmail(emailEvent_.getEmailInfo(), [to])
        EmailQueueFactory.getInstance().offer(CType(email_.getEmail(), EmailInterface))
        End Sub
    

        Public Overridable Overloads Sub onEmailSendRequest(ByVal emailEvent_ As EmailEvent)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Me.f_logUtil.putF("Add Email To Que For Sending: " & JR.str(JR.toString(emailEvent_)), Me, "onEmailSendRequest")
        End If
        Dim [to] As String = Me.f_userInterface.getMainEmail()
        Dim email_ As BasicEmail = New BasicEmail(emailEvent_.getEmailInfo(), [to])
        EmailQueueFactory.getInstance().offer(CType(email_.getEmail(), EmailInterface))
        End Sub

        Private Sub jimpl_UserEmailEventListenerInterface_onEmailSendRequest_1(ByVal jp0 As EmailEvent) Implements UserEmailEventListenerInterface.onEmailSendRequest
            Me.onEmailSendRequest(jp0)
        End Sub
    End Class

End Namespace

