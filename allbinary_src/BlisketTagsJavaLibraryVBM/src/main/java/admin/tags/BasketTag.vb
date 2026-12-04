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

    Public Class BasketTag
        Inherits CustomTagSupport
        Public f_logUtil As LogUtil
        Public f_command As String
        Public f_storeName As String
        Public f_propertiesHashMap As HashMap

        Private Sub jfields_BasketTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_BasketTag()
        End Sub
    

        Public Overridable Overloads Sub setCommand(ByVal command As String)
        Me.f_command = command
        End Sub
    

        Public Overridable Overloads Sub setStoreName(ByVal value As String)
        Me.f_storeName = value
        End Sub
    

        Public Overloads Function isBasketEmpty() As Boolean
        Try
            Dim anyType As Object = New BasketHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("isBasketEmpty", Nothing)
            Dim emptyBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(emptyBoolean)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "isBasketEmpty()", e)
            End If
            Return True
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function addItemToBasket() As Boolean
        Try
            Dim anyType As Object = New BasketRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("addItemToBasket", Nothing)
            Dim emptyBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(emptyBoolean)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to add item from Basket"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "addItemToBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function removeItemFromBasket() As Boolean
        Try
            Dim anyType As Object = New BasketRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("removeItemFromBasket", Nothing)
            Dim emptyBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(emptyBoolean)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to remove item from Basket"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "removeItemFromBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function adjustBasket() As Boolean
        Try
            Dim anyType As Object = New BasketRequestHelperFactory().getInstance(Me.f_propertiesHashMap, Me.f_pageContext)
            Dim method_ As Method = JR.getClass(anyType).getMethod("adjustBasket", Nothing)
            Dim emptyBoolean As Object = CObj(method_.invoke(anyType, Nothing))
            Return JR.booleanValue(emptyBoolean)
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is LicensingException Then
                Dim e As LicensingException = jt4
            Throw JR.toThrow(e)
            ElseIf TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to Adjust Basket"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "adjustBasket()", e)
            End If
            Return False
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If Me.f_command IsNot Nothing Then
                Me.f_propertiesHashMap = StdUtil.getInstance().createHashMap()
                Me.f_propertiesHashMap.put(StoreFrontData.getInstance().f_NAME, Me.f_storeName)
                If JString.compareTo(Me.f_command, BasketData.f_INSERT) = 0 Then
                    If Not (Me.addItemToBasket()) Then
                        Me.f_pageContext.getOut().println("Item is not currently being sold.<p/>")
                    End If
                ElseIf JString.compareTo(Me.f_command, BasketData.f_DELETE) = 0 Then
                    Me.removeItemFromBasket()
                ElseIf JString.compareTo(Me.f_command, BasketData.f_ADJUST) = 0 Then
                    Me.adjustBasket()
                ElseIf JString.compareTo(Me.f_command, BasketData.f_ISEMPTY) = 0 Then
                    If Me.isBasketEmpty() Then
                    Return Me.f_EVAL_BODY_INCLUDE
                    Else
                    Return BasketTag.f_SKIP_BODY
                    End If
                End If
            End If
            Return BasketTag.f_SKIP_BODY
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is LicensingException Then
                Dim e As LicensingException = jt5
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return BasketTag.f_SKIP_BODY
            ElseIf TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return BasketTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

