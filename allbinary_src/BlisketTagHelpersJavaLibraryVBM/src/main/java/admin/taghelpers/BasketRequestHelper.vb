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

    Public Class BasketRequestHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest
        Public f_id As String
        Public f_num As String
        Public f_MAX As Integer

        Private Sub jfields_BasketRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
            Me.f_MAX = 200
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasketRequestHelper()
        Me.f_propertiesHashMap = propertiesHashMap
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Dim storeName As String = CType(propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        Else
            Me.f_storeFrontInterface = New StoreFront()
        End If
        Me.f_weblisketSession = New WeblisketSession(propertiesHashMap, pageContext)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(Me.f_basicItemData.f_ID)
        Me.f_num = Me.f_request.getParameter(BasketData.f_ITEMTOTALINBASKET)
        End Sub
    

        Public Overridable Overloads Function addItemToBasket() As Object
        Try
            If (Me.f_id IsNot Nothing) AndAlso (Me.f_num IsNot Nothing) Then
                Dim basket As BasketInterface = Me.f_weblisketSession.getOrder().getBasket()
                If InventoryEntityFactory.getInstance().getInventoryEntityInstance().getItem(Me.f_id) Is Nothing Then
                    Return False
                End If
                basket.addItem(Me.f_id, Me.f_num)
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfully added item to Basket", Me, "addItemToBasket()")
            End If
            Return True
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "addItemToBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function removeItemFromBasket() As Object
        Try
            If Me.f_id IsNot Nothing Then
                Dim basket As BasketInterface = Me.f_weblisketSession.getOrder().getBasket()
                basket.removeItem(Me.f_id)
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfully removed item from Basket", Me, "removeItemFromBasket()")
            End If
            Return True
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removeItemFromBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function adjustBasket() As Object
        Try
            Dim basket As BasketInterface = Me.f_weblisketSession.getOrder().getBasket()
            If (Me.f_id IsNot Nothing) AndAlso (Me.f_num IsNot Nothing) Then
            basket.adjustItem(Me.f_id, Me.f_num)
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfull Adjusted Basket", Me, "adjustBasket()")
            End If
            Return True
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "adjustBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

