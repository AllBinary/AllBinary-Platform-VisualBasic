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

    Public Class AuthenticationHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_authenticated As String
        Public f_sessionUserName As String
        Public f_role As UserRole
        Public f_timeout As String
        Public f_attemptsInteger As Object

        Private Sub jfields_AuthenticationHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.New(hashMap, CType(pageContext.getRequest(), HttpServletRequest))
        
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal httpServletRequest As HttpServletRequest)
            Me.jfields_AuthenticationHelper()
        Me.f_weblisketSession = New WeblisketSession(hashMap, httpServletRequest)
        Me.getFormData()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
            Me.f_logUtil.putF(Me.outputSessionInfo(), Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_authenticated = Me.f_weblisketSession.getAuthentication()
        Me.f_sessionUserName = Me.f_weblisketSession.getUserName()
        Me.f_role = Me.f_weblisketSession.getRole()
        Me.f_attemptsInteger = Me.f_weblisketSession.getAttempts()
        Me.f_timeout = Me.f_weblisketSession.getTimeout()
        End Sub
    

        Public Overridable Overloads Function invalidateSession() As Object
        Try
            Me.f_weblisketSession.clear()
            Return JR.boxInteger(TagSupport.f_EVAL_BODY_INCLUDE)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidateSession()", e)
            End If
            Return Nothing
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isSessionOld() As Object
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
                Return True
            End If
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                Me.f_logUtil.putF("Role Is Not In Session", Me, "isSessionOld()")
            End If
        End If
        Return Me.isRarelyUsedSession()
        End Function
    

        Public Overloads Function isRarelyUsedSession() As Object
        If Me.f_role IsNot Nothing Then
            Dim timeCreated As Long = Me.f_weblisketSession.getCreationTime()
            Dim lastAccess As Long = Me.f_weblisketSession.getLastAccessedTime()
            Dim inactivityAllowed As Long = Me.f_role.getSessionInactivityTimeout()
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim timeFirst As Long = calendar_.getTimeInMillis() - lastAccess
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Session Is Rarely Used - Timeout: ")
                stringBuffer.appendlong(lastAccess)
                stringBuffer.append(" Eval: ")
                stringBuffer.appendlong(timeFirst)
                stringBuffer.append(" > ")
                stringBuffer.appendlong(inactivityAllowed)
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "isRarelyUsedSession()")
            End If
        Else
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                Me.f_logUtil.putF("Role Is Not In Session", Me, "isRarelyUsedSession()")
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Function validRole() As String
        Try
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Trying New login<p/>")
            Return JR.toString(stringBuffer)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to set valid role"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "validRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function invalidRole() As String
        Try
            Me.f_weblisketSession.setAuthenticated(False)
            Dim stringBuffer As StringMaker = New StringMaker()
            stringBuffer.append("Sorry your username and password is invalid on this page. ")
            stringBuffer.append("Trying New login<p/>")
            Return JR.toString(stringBuffer)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to set role invalid"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "invalidRole()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function isAuthenticated() As Boolean
        If BooleanUtil.getInstance().getFromString(Me.f_authenticated) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overridable Overloads Function isAuthenticationSessionValid(ByVal roles As BasicArrayList) As Object
        Try
            If Me.f_role IsNot Nothing Then
                If Me.isAuthenticated() Then
                    If Me.f_sessionUserName IsNot Nothing Then
                        Dim basicUserRole_ As BasicUserRole = Me.f_role.getBasicUserRole()
                        Dim basicUserRoleArray As Object() = roles.toArray()
                        Dim size As Integer = basicUserRoleArray.Length
                        If True Then
                        Dim index As Integer = 0
                        Do While index < size
                            Dim mustBeOfRole As BasicUserRole = CType(basicUserRoleArray(index), BasicUserRole)
                            If JR.equals(basicUserRole_, mustBeOfRole) Then
                                If JR.equals(basicUserRole_, UserRoleFactory.getInstance().f_CUSTOMER) Then
                                    Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
                                    Dim userInterface_ As UserInterface = userEntityInterface_.getUser(Me.f_sessionUserName)
                                    If Not (userInterface_.isSessionValid().booleanValue()) Then
                                        Return False
                                    End If
                                End If
                                Return True
                            End If
                        jcontinue1:
                            index += 1
                        Loop
                        End If
                        jbreak1:
                    End If
                    Return False
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATION) Then
                    Me.f_logUtil.putF("Role Is Not In Session", Me, "isAuthenticationSessionValid()")
                End If
            End If
            Return False
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isAuthenticatedSessionValid()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Sub nextAttempt()
        If (Me.f_attemptsInteger IsNot Nothing) AndAlso (JR.intValue(Me.f_attemptsInteger) > 0) Then
            Me.f_weblisketSession.setAttempts(JR.boxInteger(JR.intValue(Me.f_attemptsInteger) + 1))
        Else
            Me.f_weblisketSession.setAttempts(JR.boxInteger(1))
        End If
        End Sub
    

        Public Overridable Overloads Function processIfNewLogin(ByVal userName As String, ByVal password As String) As Object
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.putF("Starting: " & JR.str(userName), Me, "processIfNewLogin()")
            End If
            If (((userName IsNot Nothing) AndAlso (JString.compareTo(userName, StringUtil.getInstance().f_EMPTY_STRING) <> 0)) AndAlso (password IsNot Nothing)) AndAlso (JString.compareTo(password, StringUtil.getInstance().f_EMPTY_STRING) <> 0) Then
                Dim login As String = Nothing
                Dim userEntityInterface_ As UserEntityInterface = UserEntityFactory.getInstance()
                login = userEntityInterface_.login(userName, password)
                If JString.compareTo(login, GLOBALS2.f_LOGINSUCCESS) = 0 Then
                    Dim userInterface_ As UserInterface = userEntityInterface_.getUser(userName)
                    If userInterface_.isSessionValid().booleanValue() Then
                        Me.f_weblisketSession.setAttempts(JR.boxInteger(0))
                        Return True
                    End If
                End If
                Me.nextAttempt()
                Return False
            End If
            Me.nextAttempt()
            Return False
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processIfNewLogin()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function processInvalidation() As Object
        Try
            If BooleanUtil.getInstance().getFromString(Me.f_timeout) Then
                Me.invalidateSession()
                Return True
            End If
            If True Then
                Me.f_weblisketSession.setTimeout(BooleanFactory.getInstance().f_TRUE_STRING)
                Return False
            End If
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_AUTHENTICATIONERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processInvalidation()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function outputSessionInfo() As String
        Try
            Dim calendar_ As Calendar = Calendar.getInstance()
            Dim timeCreated As Long = Me.f_weblisketSession.getCreationTime()
            Dim stringBuffer As StringMaker = New StringMaker()
            Dim lastAccess As Long = Me.f_weblisketSession.getLastAccessedTime()
            stringBuffer.append("Time Since Last Access: " & JR.str((calendar_.getTimeInMillis() - lastAccess)) & JR.str(("<br/>" & ChrW(10) & "")))
            If Me.f_role IsNot Nothing Then
                stringBuffer.append("Auth: ")
                stringBuffer.append(Me.f_authenticated)
                stringBuffer.append(" UserName: ")
                stringBuffer.append(Me.f_sessionUserName)
                stringBuffer.append(" Role: ")
                stringBuffer.append(JR.toString(Me.f_role))
                stringBuffer.append(("<br/>" & ChrW(10) & ""))
                stringBuffer.append("Time Left: ")
                stringBuffer.appendlong(CLng((Me.f_role.getSessionTimeout() - (calendar_.getTimeInMillis() - timeCreated))))
                stringBuffer.append(("<br/>" & ChrW(10) & ""))
                stringBuffer.append("Inactivity Time Allowed: ")
                stringBuffer.appendlong(Me.f_role.getSessionTimeout())
                stringBuffer.append(("<br/>" & ChrW(10) & ""))
                stringBuffer.append("Inactivity Time Allowed: ")
                stringBuffer.appendlong(Me.f_role.getSessionInactivityTimeout())
                stringBuffer.append(("<br/>" & ChrW(10) & ""))
            Else
                stringBuffer.append(("Role Is Not Set<br/>" & ChrW(10) & ""))
            End If
            Return JR.toString(stringBuffer)
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
            Return "Error"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getRole() As UserRole
        Return Me.f_role
        End Function
    End Class

End Namespace

