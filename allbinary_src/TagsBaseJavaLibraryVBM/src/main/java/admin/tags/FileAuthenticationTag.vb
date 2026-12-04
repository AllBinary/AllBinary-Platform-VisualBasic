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

    Public Class FileAuthenticationTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_attemptsInteger As Object
        Public f_weblisketSession As BasicWeblisketSession
        Public f_request As HttpServletRequest
        Public f_command As String
        Public f_userName As String
        Public f_password As String
        Public f_newPassword As String
        Public f_authenticated As String
        Public f_sessionUserName As String
        Public f_role As BasicUserRole
        Public f_timeout As String
        Public f_roles As BasicArrayList

        Private Sub jfields_FileAuthenticationTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_FileAuthenticationTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal userName As String)
        Me.f_userName = userName
        End Sub
    

        Public Overridable Overloads Sub setPassword(ByVal value As String)
        Me.f_password = value
        End Sub
    

        Public Overridable Overloads Sub setNewPassword(ByVal value As String)
        Me.f_newPassword = value
        End Sub
    

        Public Overridable Overloads Sub setRoles(ByVal values As BasicArrayList)
        Me.f_roles = values
        End Sub
    

        Public Overloads Sub makeSessionValid(ByVal storedRole As BasicUserRole, ByVal userName As String)
        Me.f_weblisketSession.setAuthenticated()
        Me.f_weblisketSession.setRole(storedRole)
        Me.f_weblisketSession.setUserName(userName)
        Me.f_request.removeAttribute(WeblisketSessionData.f_REMOVABLEUSERNAME)
        Me.f_request.removeAttribute(WeblisketSessionData.f_REMOVABLEPASSWORD)
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_authenticated = Me.f_weblisketSession.getAuthentication()
        Me.f_sessionUserName = Me.f_weblisketSession.getUserName()
        Me.f_role = Me.f_weblisketSession.getRole()
        Me.f_attemptsInteger = Me.f_weblisketSession.getAttempts()
        Me.f_timeout = Me.f_weblisketSession.getTimeout()
        End Sub
    

        Public Overridable Overloads Sub nextAttempt()
        If (Me.f_attemptsInteger IsNot Nothing) AndAlso (JR.intValue(Me.f_attemptsInteger) > 0) Then
            Me.f_weblisketSession.setAttempts(JR.boxInteger(JR.intValue(Me.f_attemptsInteger) + 1))
        Else
            Me.f_weblisketSession.setAttempts(JR.boxInteger(1))
        End If
        End Sub
    

        Public Overloads Function changePassword() As Boolean
        Try
            Dim userName As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEUSERNAME)
            Dim password As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEPASSWORD)
            Dim newPassword As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLENEWPASSWORD)
            Dim newReenteredPassword As String = Me.f_request.getParameter(WeblisketSessionData.f_REMOVABLEREENTERNEWPASSWORD)
            If JString.compareTo(newPassword, newReenteredPassword) <> 0 Then
                Return False
            End If
            Dim installerInfo_ As InstallerInfo = New InstallerInfo()
            If installerInfo_.isValid(userName, password) Then
                installerInfo_.setPassword(newPassword)
                installerInfo_.write()
                Me.f_weblisketSession.setUserName(userName)
                Me.f_weblisketSession.setPassword(newPassword)
                Return True
            End If
            Return False
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidateSession()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function invalidateSession() As Integer
        Try
            Me.f_weblisketSession.clear()
            Return JR.intValue(JR.boxInteger(TagSupport.f_EVAL_BODY_INCLUDE))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidateSession()", e)
            End If
            Return TagSupport.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isSessionOld() As Boolean
        Try
            If Me.f_role IsNot Nothing Then
                Dim timeCreated As Long = Me.f_weblisketSession.getCreationTime()
                Dim sessionTimout As Long = Me.f_role.getSessionTimeout()
                Dim calendar_ As Calendar = Calendar.getInstance()
                Dim timeFirst As Long = calendar_.getTimeInMillis() - sessionTimout
                If timeFirst > timeCreated Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Session Is Old - Timeout: ")
                        stringBuffer.appendlong(sessionTimout)
                        stringBuffer.append(" Eval: ")
                        stringBuffer.appendlong(timeFirst)
                        stringBuffer.append(" > ")
                        stringBuffer.appendlong(timeCreated)
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isSessionOld()")
                    End If
                    Return True.booleanValue()
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                    Me.f_logUtil.putF("Role Is Not In Session", Me, "isSessionOld()")
                End If
            End If
            Return JR.booleanValue(Me.isRarelyUsedSession())
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isSessionOld()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isRarelyUsedSession() As Object
        If Me.f_role IsNot Nothing Then
            Dim timeCreated As Long = Me.f_weblisketSession.getCreationTime()
            Dim lastAccess As Long = Me.f_weblisketSession.getLastAccessedTime()
            Dim timePassed As Long = Me.f_role.getSessionInactivityTimeout()
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim timeFirst As Long = calendar_.getTimeInMillis() - lastAccess
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Session Is Rarely Used - Timeout: ")
                stringBuffer.appendlong(lastAccess)
                stringBuffer.append(" Eval: ")
                stringBuffer.appendlong(timeFirst)
                stringBuffer.append(" > ")
                stringBuffer.appendlong(timePassed)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isRarelyUsedSession()")
            End If
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                Me.f_logUtil.putF("Role Is Not In Session", Me, "isRarelyUsedSession()")
            End If
        End If
        Return False
        End Function
    

        Public Overloads Function isRoleValid() As Boolean
        Try
            Me.makeSessionValid(BasicUserRoleFactory.getInstance().f_INSTALLER, Me.f_userName)
            Return True.booleanValue()
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isRoleValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function validRole() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Trying New login<p>")
            Return JR.toString(stringBuffer)
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            Dim [error] As String = "Failed to set valid role"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "validRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function invalidRole() As String
        Try
            Me.f_weblisketSession.setAuthenticated(False)
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Sorry your username and password is invalid on this page.")
            stringBuffer.append("Trying New login<p>")
            Return JR.toString(stringBuffer)
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            Dim [error] As String = "Failed to set role invalid"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function isAuthenticationSessionValid() As Boolean
        Try
            If BooleanUtil.getInstance().getFromString(Me.f_authenticated) Then
                Dim size As Integer = Me.f_roles.size()
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim mustBeOfRole As BasicUserRole = CType(Me.f_roles.[get](index), BasicUserRole)
                    If (Me.f_sessionUserName IsNot Nothing) AndAlso JR.equals(Me.f_role, mustBeOfRole) Then
                        Return True.booleanValue()
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
                Return False.booleanValue()
            End If
            Return False.booleanValue()
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isAuthenticationSessionValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function processIfNewLogin() As Boolean
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_TAGHELPERERROR) Then
                Me.f_logUtil.putF("Starting for User: " & JR.str(Me.f_userName) & " Attempt: " & JR.str(Me.f_weblisketSession.getAttempts()), Me, "processIfNewLogin()")
            End If
            If (((Me.f_userName IsNot Nothing) AndAlso (JString.compareTo(Me.f_userName, StringUtil.getInstance().f_EMPTY_STRING) <> 0)) AndAlso (Me.f_password IsNot Nothing)) AndAlso (JString.compareTo(Me.f_password, StringUtil.getInstance().f_EMPTY_STRING) <> 0) Then
                Dim login As String = Nothing
                Dim installerInfo_ As InstallerInfo = New InstallerInfo()
                If installerInfo_.isValid(Me.f_userName, Me.f_password) Then
                    login = GLOBALS2.f_LOGINSUCCESS
                Else
                    login = GLOBALS2.f_LOGINFAILED
                End If
                If JString.compareTo(login, GLOBALS2.f_LOGINSUCCESS) = 0 Then
                    Me.f_weblisketSession.setAttempts(JR.boxInteger(0))
                    Return True.booleanValue()
                End If
                Me.nextAttempt()
                Return False.booleanValue()
            End If
            Me.nextAttempt()
            Return False.booleanValue()
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processIfNewLogin()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function processInvalidation() As Boolean
        Try
            If BooleanUtil.getInstance().getFromString(Me.f_timeout) Then
                Me.invalidateSession()
                Return True.booleanValue()
            End If
            If True Then
                Me.f_weblisketSession.setTimeout(BooleanFactory.getInstance().f_TRUE_STRING)
                Return False.booleanValue()
            End If
        Catch jex9 As System.Exception
            Dim jt9 As Object = JR.throwable(jex9)
            If TypeOf jt9 Is JException Then
                Dim e As JException = jt9
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isSetToInvalidate()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            Me.f_request = CType(Me.f_pageContext.getRequest(), HttpServletRequest)
            Me.f_weblisketSession = New BasicWeblisketSession(Me.f_pageContext)
            Me.getFormData()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF("Started", Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If Me.f_command IsNot Nothing Then
                If JString.compareTo(Me.f_command, GLOBALS2.f_CHANGEPASSWORD) = 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF("Change Password", Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    If Not (Me.changePassword()) Then
                        Me.f_pageContext.getOut().print("Password Change Attempt Failed.<p>")
                        Return FileAuthenticationTag.f_EVAL_BODY_INCLUDE
                    Else
                        Me.f_pageContext.getOut().print("Password Changed Successfully.<p>")
                        Return FileAuthenticationTag.f_SKIP_BODY
                    End If
                ElseIf JString.compareTo(Me.f_command, WeblisketSessionData.f_INVALIDATESESSION) = 0 Then
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Me.f_logUtil.putF("INVALIDATESESSION", Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    Return Me.invalidateSession()
                Else
                    If Me.isSessionOld() Then
                        If Me.processInvalidation() Then
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Processing Invalidation", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print("Please login again.<p>")
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return TagSupport.f_SKIP_BODY
                            Else
                                Return TagSupport.f_EVAL_BODY_INCLUDE
                            End If
                        Else
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Preparing session for invalidation", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return TagSupport.f_SKIP_BODY
                            Else
                                Return TagSupport.f_EVAL_BODY_INCLUDE
                            End If
                        End If
                    End If
                    If ((((Me.f_userName Is Nothing) OrElse (JString.compareTo(Me.f_userName, stringUtil_.f_EMPTY_STRING) = 0)) AndAlso ((Me.f_password Is Nothing) OrElse (JString.compareTo(Me.f_password, stringUtil_.f_EMPTY_STRING) = 0))) AndAlso (Me.f_roles IsNot Nothing)) AndAlso Me.isAuthenticationSessionValid() Then
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Authenticated session is valid", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                            Return TagSupport.f_EVAL_BODY_INCLUDE
                        Else
                            Return TagSupport.f_SKIP_BODY
                        End If
                    End If
                    If ((Me.f_userName IsNot Nothing) AndAlso (Me.f_password IsNot Nothing)) AndAlso Me.processIfNewLogin() Then
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Processing new login.", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If Me.isRoleValid() Then
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Role is valid - Processing new login", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print(Me.validRole())
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return FileAuthenticationTag.f_EVAL_BODY_INCLUDE
                            Else
                                Return FileAuthenticationTag.f_SKIP_BODY
                            End If
                        Else
                            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                                Me.f_logUtil.putF("Role is not valid - Processing new login", Me, Me.f_tagStrings.f_DO_START_TAG)
                            End If
                            Me.f_pageContext.getOut().print(Me.invalidRole())
                            If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                                Return FileAuthenticationTag.f_SKIP_BODY
                            Else
                                Return FileAuthenticationTag.f_EVAL_BODY_INCLUDE
                            End If
                        End If
                    Else
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                            Me.f_logUtil.putF("Invalid Login", Me, Me.f_tagStrings.f_DO_START_TAG)
                        End If
                        If (((Me.f_userName IsNot Nothing) AndAlso (JString.compareTo(Me.f_userName, StringUtil.getInstance().f_EMPTY_STRING) <> 0)) AndAlso (Me.f_password IsNot Nothing)) AndAlso (JString.compareTo(Me.f_password, StringUtil.getInstance().f_EMPTY_STRING) <> 0) Then
                            Me.f_pageContext.getOut().print("Sorry your username and/or password is invalid.<p>")
                        End If
                    End If
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                        Dim stringBuffer As StringMaker = New StringMaker()
                        stringBuffer.append("Major authentication error - userName: ")
                        stringBuffer.append(Me.f_userName)
                        stringBuffer.append(" Password: ")
                        stringBuffer.append(Me.f_password)
                        stringBuffer.append(" Command: ")
                        stringBuffer.append(Me.f_command)
                        Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
                    End If
                    If JString.compareTo(Me.f_command, GLOBALS2.f_PROCESSBODYIFAUTHENTICATED) = 0 Then
                        Return TagSupport.f_SKIP_BODY
                    Else
                        Return TagSupport.f_EVAL_BODY_INCLUDE
                    End If
                End If
            End If
            Return FileAuthenticationTag.f_SKIP_BODY
        Catch jex10 As System.Exception
            Dim jt10 As Object = JR.throwable(jex10)
            If TypeOf jt10 Is LicensingException Then
                Dim e As LicensingException = jt10
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return FileAuthenticationTag.f_SKIP_BODY
            ElseIf TypeOf jt10 Is JException Then
                Dim e As JException = jt10
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return FileAuthenticationTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

