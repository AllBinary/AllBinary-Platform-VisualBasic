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

    Public Class WeblisketSession
        Implements WeblisketSessionInterface
        Public f_session As HttpSession
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.New(hashMap, CType(pageContext.getRequest(), HttpServletRequest))
        
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal httpServletRequest As HttpServletRequest)
        Dim propertiesHashMap As HashMap = hashMap
        Dim request As HttpServletRequest = httpServletRequest
        Me.f_session = request.getSession(True)
        If Me.getStoreName() Is Nothing Then
            Me.setStoreName(CType(propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String))
        End If
        End Sub
    

        Public Overridable Overloads Function getId() As String
        Return Me.f_session.getId()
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
    

        Public Overridable Overloads Sub setRole(ByVal aRole As UserRole)
        Me.f_session.setAttribute(JR.toString(UserRoleData.f_NAME), aRole)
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
    

        Public Overridable Overloads Function getRole() As UserRole
        Dim userRole_ As UserRole = CType(Me.f_session.getAttribute(JR.toString(UserRoleData.f_NAME)), UserRole)
        If userRole_ IsNot Nothing Then
            Return UserRoleB.getRole(userRole_.getBasicUserRole().getRole())
        Else
            Return Nothing
        End If
        End Function
    

        Public Overridable Overloads Function getOrder() As OrderInterface
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getStoreName())
        Dim basketName As String = storeFrontInterface_.getBasketName()
        If Not (StringValidationUtil.getInstance().isEmpty(basketName)) Then
            Dim orderInterface_ As OrderInterface = CType(Me.f_session.getAttribute(basketName), OrderInterface)
            If orderInterface_ Is Nothing Then
                orderInterface_ = CType(New Order(New Basket()), OrderInterface)
            End If
            Me.f_session.setAttribute(basketName, orderInterface_)
            Return orderInterface_
        Else
            Throw JR.toThrow(New JException("Basket Name Not Found"))
        End If
        End Function
    

        Public Overridable Overloads Sub setAuthenticated(ByVal value As Boolean)
        Me.f_session.setAttribute(WeblisketSessionData.f_AUTHENTICATED, BooleanFactory.getInstance().f_FALSE_STRING)
        End Sub
    

        Public Overridable Overloads Sub clear()
        Me.f_session.removeAttribute(WeblisketSessionData.f_AUTHENTICATED)
        Me.f_session.removeAttribute(WeblisketSessionData.f_TIMEOUT)
        Me.f_session.removeAttribute(JR.toString(UserRoleData.f_NAME))
        Me.f_session.removeAttribute(UserData.f_USERNAME)
        End Sub
    

        Public Overridable Overloads Function getCreationTime() As Long
        Return Me.f_session.getCreationTime()
        End Function
    

        Public Overridable Overloads Function getLastAccessedTime() As Long
        Return Me.f_session.getLastAccessedTime()
        End Function
    

        Public Overridable Overloads Sub removeBasket()
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(Me.getStoreName())
        Dim basketName As String = storeFrontInterface_.getBasketName()
        If Not (StringValidationUtil.getInstance().isEmpty(basketName)) Then
            Me.f_session.removeAttribute(basketName)
        End If
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_clear_1() Implements WeblisketSessionInterface.clear
            Me.clear()
        End Sub

        Private Function jimpl_WeblisketSessionInterface_getAttempts_2() As Object Implements WeblisketSessionInterface.getAttempts
            Return Me.getAttempts()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getAuthentication_3() As String Implements WeblisketSessionInterface.getAuthentication
            Return Me.getAuthentication()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getCreationTime_4() As Long Implements WeblisketSessionInterface.getCreationTime
            Return Me.getCreationTime()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getId_5() As String Implements WeblisketSessionInterface.getId
            Return Me.getId()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getLastAccessedTime_6() As Long Implements WeblisketSessionInterface.getLastAccessedTime
            Return Me.getLastAccessedTime()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getOrder_7() As OrderInterface Implements WeblisketSessionInterface.getOrder
            Return Me.getOrder()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getPassword_8() As String Implements WeblisketSessionInterface.getPassword
            Return Me.getPassword()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getPaymentMethod_9() As String Implements WeblisketSessionInterface.getPaymentMethod
            Return Me.getPaymentMethod()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getRole_10() As UserRole Implements WeblisketSessionInterface.getRole
            Return Me.getRole()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getStoreName_11() As String Implements WeblisketSessionInterface.getStoreName
            Return Me.getStoreName()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getTimeout_12() As String Implements WeblisketSessionInterface.getTimeout
            Return Me.getTimeout()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getUserName_13() As String Implements WeblisketSessionInterface.getUserName
            Return Me.getUserName()
        End Function

        Private Function jimpl_WeblisketSessionInterface_getWebAppPath_14() As String Implements WeblisketSessionInterface.getWebAppPath
            Return Me.getWebAppPath()
        End Function

        Private Sub jimpl_WeblisketSessionInterface_removeBasket_15() Implements WeblisketSessionInterface.removeBasket
            Me.removeBasket()
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setAttempts_16(ByVal jp0 As Object) Implements WeblisketSessionInterface.setAttempts
            Me.setAttempts(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setAuthenticated_17() Implements WeblisketSessionInterface.setAuthenticated
            Me.setAuthenticated()
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setAuthenticated_18(ByVal jp0 As Boolean) Implements WeblisketSessionInterface.setAuthenticated
            Me.setAuthenticated(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setPassword_19(ByVal jp0 As String) Implements WeblisketSessionInterface.setPassword
            Me.setPassword(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setPaymentMethod_20(ByVal jp0 As String) Implements WeblisketSessionInterface.setPaymentMethod
            Me.setPaymentMethod(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setRole_21(ByVal jp0 As UserRole) Implements WeblisketSessionInterface.setRole
            Me.setRole(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setStoreName_22(ByVal jp0 As String) Implements WeblisketSessionInterface.setStoreName
            Me.setStoreName(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setTimeout_23(ByVal jp0 As String) Implements WeblisketSessionInterface.setTimeout
            Me.setTimeout(jp0)
        End Sub

        Private Sub jimpl_WeblisketSessionInterface_setUserName_24(ByVal jp0 As String) Implements WeblisketSessionInterface.setUserName
            Me.setUserName(jp0)
        End Sub
    End Class

End Namespace

