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

    Public Class NewPasswordEmail
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_userInterface As UserInterface
        Public f_newPassword As String

        Private Sub jfields_NewPasswordEmail()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal userInterface_ As UserInterface, ByVal newPassword As String)
            Me.jfields_NewPasswordEmail()
        Me.f_abeClientInformation = abeClientInformation
        Me.f_userInterface = userInterface_
        Me.f_newPassword = newPassword
        End Sub
    

        Public Overridable Overloads Sub process()
        Me.notifyStoreAdmin()
        Me.notifyUser()
        End Sub
    

        Public Overloads Sub notifyStoreAdmin()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("notifyStoreAdmin", Me, "notifyStoreAdmin")
            End If
            Dim emailSubject As String = "New Password For User: " & JR.str(Me.f_userInterface.getUserName())
            Dim emailBody As String = "New Password: " & JR.str(Me.f_newPassword)
            Dim basicEmailInfo_ As BasicEmailInfo = CType(New AdminEmailInfo(emailSubject, emailBody), BasicEmailInfo)
            Dim emailInfo_ As EmailInfo = New EmailInfo(basicEmailInfo_)
            Dim adminUserEmailEventHandler As UserEmailEventHandler = AdminUserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_NEWPASSWORD)
            adminUserEmailEventHandler.receiveEmailInfo(UserEmailEventNameData.f_NEWPASSWORD, emailInfo_)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "emailAdmin", e)
            End If
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub notifyUser()
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGING) Then
                Me.f_logUtil.putF("Email User", Me, "notifyUser()")
            End If
            Dim subject As String = "New Password"
            Dim body As String = "New Password: " & JR.str(Me.f_newPassword)
            Dim basicEmailInfo_ As BasicEmailInfo = CType(New AdminEmailInfo(subject, body), BasicEmailInfo)
            Dim emailInfo_ As EmailInfo = New EmailInfo(basicEmailInfo_)
            Dim userEmailEventHandler_ As UserEmailEventHandler = UserEmailEventHandlerSingletons.getInstance().getInstance(Me.f_abeClientInformation, UserEmailEventNameData.f_NEWPASSWORD, Me.f_userInterface)
            userEmailEventHandler_.receiveEmailInfo(UserEmailEventNameData.f_NEWPASSWORD, emailInfo_)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_EMAILLOGGINGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "notifyUser", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Sub
    End Class

End Namespace

