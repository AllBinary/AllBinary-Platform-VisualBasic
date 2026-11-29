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

    Public Class BasicWeblisketSession
        Public f_session As HttpSession
        Public f_pageContext As PageContext
    

        Public Sub New(ByVal pageContext As PageContext)
        Me.f_pageContext = pageContext
        Dim request As HttpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_session = request.getSession(True)
        End Sub
    

        Public Overridable Overloads Sub setRole(ByVal aRole As BasicUserRole)
        Me.f_session.setAttribute(JR.toString(BasicUserRoleData.f_NAME), aRole)
        End Sub
    

        Public Overridable Overloads Function getRole() As BasicUserRole
        Return CType(Me.f_session.getAttribute(JR.toString(BasicUserRoleData.f_NAME)), BasicUserRole)
        End Function
    

        Public Overridable Overloads Sub setPassword(ByVal password As String)
        Me.f_session.setAttribute(UserData.f_PASSWORD, password)
        End Sub
    

        Public Overridable Overloads Sub setUserName(ByVal userName As String)
        Me.f_session.setAttribute(UserData.f_USERNAME, userName)
        End Sub
    

        Public Overridable Overloads Sub setPaymentMethod(ByVal value As String)
        Me.f_session.setAttribute(JR.toString(PaymentGatewayData.f_NAME), value)
        End Sub
    

        Public Overridable Overloads Sub setAuthenticated()
        Me.f_session.setAttribute(WeblisketSessionData.f_AUTHENTICATED, BooleanFactory.getInstance().f_TRUE_STRING)
        End Sub
    

        Public Overridable Overloads Sub setAttempts(ByVal value As Object)
        Me.f_session.setAttribute(WeblisketSessionData.f_ATTEMPTS, value)
        End Sub
    

        Public Overridable Overloads Sub setTimeout(ByVal value As String)
        Me.f_session.setAttribute(WeblisketSessionData.f_TIMEOUT, value)
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_session.setAttribute(StoreFrontData.getInstance().f_NAME, value)
        End Sub
    

        Public Overridable Overloads Function getWebAppPath() As String
        Return CType(Me.f_session.getAttribute(GLOBALS2.f_WEBAPPPATH), String)
        End Function
    

        Public Overridable Overloads Function getUserName() As String
        Return CType(Me.f_session.getAttribute(UserData.f_USERNAME), String)
        End Function
    

        Public Overridable Overloads Function getPassword() As String
        Return CType(Me.f_session.getAttribute(UserData.f_PASSWORD), String)
        End Function
    

        Public Overridable Overloads Function getPaymentMethod() As String
        Return CType(Me.f_session.getAttribute(JR.toString(PaymentGatewayData.f_NAME)), String)
        End Function
    

        Public Overridable Overloads Function getAuthentication() As String
        Return CType(Me.f_session.getAttribute(WeblisketSessionData.f_AUTHENTICATED), String)
        End Function
    

        Public Overridable Overloads Function getAttempts() As Object
        Return CObj(Me.f_session.getAttribute(WeblisketSessionData.f_ATTEMPTS))
        End Function
    

        Public Overridable Overloads Function getTimeout() As String
        Return CType(Me.f_session.getAttribute(WeblisketSessionData.f_TIMEOUT), String)
        End Function
    

        Public Overridable Overloads Function getStoreName() As String
        Return CType(Me.f_session.getAttribute(StoreFrontData.getInstance().f_NAME), String)
        End Function
    

        Public Overridable Overloads Sub setAuthenticated(ByVal value As Boolean)
        Me.f_session.setAttribute(WeblisketSessionData.f_AUTHENTICATED, BooleanFactory.getInstance().f_FALSE_STRING)
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_session.removeAttribute(WeblisketSessionData.f_AUTHENTICATED)
        Me.f_session.removeAttribute(WeblisketSessionData.f_TIMEOUT)
        Me.f_session.removeAttribute(JR.toString(BasicUserRoleData.f_NAME))
        Me.f_session.removeAttribute(UserData.f_USERNAME)
        End Sub
    

        Public Overridable Overloads Function getCreationTime() As Long
        Return Me.f_session.getCreationTime()
        End Function
    

        Public Overridable Overloads Function getLastAccessedTime() As Long
        Dim lastAccessedTime As Long = Me.f_session.getLastAccessedTime()
        Return lastAccessedTime
        End Function
    End Class

End Namespace

