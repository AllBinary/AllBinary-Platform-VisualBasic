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

    Public Class AuthenticationRequestHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_abeClientInformation As AbeClientInformationInterface
        Public f_weblisketSession As WeblisketSession
        Public f_request As HttpServletRequest

        Private Sub jfields_AuthenticationRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_abeClientInformation = ServiceClientInformationInterfaceFactory.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_AuthenticationRequestHelper()
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal httpServletRequest As HttpServletRequest)
            Me.jfields_AuthenticationRequestHelper()
        Me.f_weblisketSession = New WeblisketSession(hashMap, httpServletRequest)
        Me.f_request = httpServletRequest
        End Sub
    

        Public Overloads Function generateNewPassword() As String
        If (Me.f_weblisketSession IsNot Nothing) AndAlso (Me.f_weblisketSession.getId() IsNot Nothing) Then
            Dim startIndex As Integer = JString.length(Me.f_weblisketSession.getId())
            If startIndex >= 8 Then
                Return JString.substring(Me.f_weblisketSession.getId(), startIndex - 8)
            Else
                Throw JR.toThrow(New JException("Error Generating New Password"))
            End If
        Else
            Throw JR.toThrow(New JException("No Session Available For Generating New Password"))
        End If
        End Function
    

        Public Overridable Overloads Function newPassword() As Object
        Try
            Dim userName As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEUSERNAME)
            Dim email As String = Me.f_request.getParameter(UserData.f_MAINEMAIL)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF("Generating New Password For: " & JR.str(userName), Me, "newPassword()")
            End If
            Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
            Dim userInterface_ As UserInterface = userEntityInterface_.getUser(userName)
            If JString.compareTo(userInterface_.getMainEmail(), email) <> 0 Then
                If (userInterface_.getSecondaryEmail() IsNot Nothing) AndAlso (JString.compareTo(userInterface_.getSecondaryEmail(), email) <> 0) Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                        Me.f_logUtil.putF("Requested Email Is Not In User Profile", Me, "newPassword()")
                    End If
                    Return False
                End If
            End If
            Dim newPassword_ As String = Me.generateNewPassword()
            userInterface_.setPassword(newPassword_)
            Dim newPasswordHashMap As HashMap = userInterface_.toPasswordHashMap()
            UserEntityFactory.getInstance().update(userName, newPasswordHashMap)
            Call New NewPasswordEmail(Me.f_abeClientInformation, userInterface_, newPassword_).process()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF("Generated New Password For: " & JR.str(userName), Me, "newPassword()")
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "newPassword()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function changePassword() As Object
        Try
            Dim userName As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEUSERNAME)
            Dim passwordString As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEPASSWORD)
            Dim newPassword As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLENEWPASSWORD)
            Dim newReenteredPassword As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEREENTERNEWPASSWORD)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF("Changing Password For User: " & JR.str(userName), Me, "changePassword()")
            End If
            Dim password_ As Password = New Password(newPassword)
            If Not (password_.isValid().booleanValue()) Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF("New Password Is Not Valid", Me, "changePassword()")
                End If
                Return False
            End If
            If JString.compareTo(newPassword, newReenteredPassword) <> 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF("New Password Fields Do Not Match", Me, "changePassword()")
                End If
                Return False
            End If
            Dim sessionPassword As String = Me.f_weblisketSession.getPassword()
            Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
            Dim userInterface_ As UserInterface = userEntityInterface_.getUser(userName)
            Dim login As String = userEntityInterface_.login(userName, passwordString)
            If JString.compareTo(login, GLOBALS2.f_LOGINSUCCESS) = 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF("Authentication Successful", Me, "changePassword()")
                End If
                Dim newPasswordHashMap As HashMap = password_.toHashMap(Nothing)
                UserEntityFactory.getInstance().update(userName, newPasswordHashMap)
                Call New NewPasswordEmail(Me.f_abeClientInformation, userInterface_, newPassword).process()
                Return True
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Me.f_logUtil.putF("Authentication Failed", Me, "changePassword()")
            End If
            Return False
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put("Authentication Failed", Me, "changePassword()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isRoleValid(ByVal userName As String, ByVal password_ As String, ByVal roles As BasicArrayList) As Object
        Try
            Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
            Dim userInterface_ As UserInterface = userEntityInterface_.getUser(userName)
            If userInterface_.getRole() Is Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                    Me.f_logUtil.putF("Role is null: " & JR.str(userInterface_.getRole()) & " Valid Roles: " & JR.str(JR.toString(roles)), Me, "isRoleValid()")
                End If
                Return False
            End If
            Dim basicUserRoleArray As Object() = roles.toArray()
            Dim size As Integer = basicUserRoleArray.Length
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim nextRole As BasicUserRole = CType(basicUserRoleArray(index), BasicUserRole)
                If JR.equals(userInterface_.getRole().getBasicUserRole(), nextRole) Then
                    userInterface_.validateSession(CType(Me.f_weblisketSession, WeblisketSessionInterface))
                    Me.f_request.removeAttribute(WeblisketSessionData.f_REMOVABLEUSERNAME)
                    Me.f_request.removeAttribute(WeblisketSessionData.f_REMOVABLEPASSWORD)
                    Return True
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPER) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Role is not valid: ")
                stringBuffer.append(JR.toString(userInterface_.getRole()))
                stringBuffer.append(" Valid Roles: ")
                stringBuffer.append(JR.toString(roles))
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isRoleValid()")
            End If
            Return False
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isRoleValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

