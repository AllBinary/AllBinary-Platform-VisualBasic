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

    Public Class LogUserEmailEventListenerModule
        Implements UserEmailEventListenerInterface
        Public f_logUtil As LogUtil

        Private Sub jfields_LogUserEmailEventListenerModule()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_LogUserEmailEventListenerModule()
        End Sub
    

        Public Overridable Overloads Sub onEmailSendRequest(ByVal userEmailInfoEvent As EmailEvent)
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
            Dim message As String = JR.str(("Logging EmailEvent - Temporary Listener for debugging." & ChrW(10) & "" & ChrW(10) & "")) & JR.str(JR.toString(userEmailInfoEvent))
            Me.f_logUtil.putF(message, Me, "onEmailSendRequest")
        End If
        End Sub

        Private Sub jimpl_UserEmailEventListenerInterface_onEmailSendRequest_1(ByVal jp0 As EmailEvent) Implements UserEmailEventListenerInterface.onEmailSendRequest
            Me.onEmailSendRequest(jp0)
        End Sub
    End Class

End Namespace

