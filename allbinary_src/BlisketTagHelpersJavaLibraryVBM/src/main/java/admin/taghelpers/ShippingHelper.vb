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

    Public Class ShippingHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext
        Public f_request As HttpServletRequest
        Public f_shippingType As String

        Private Sub jfields_ShippingHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_ShippingHelper()
        Me.f_pageContext = pageContext
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Dim storeName As String = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        End If
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_shippingType = Me.f_request.getParameter(ShippingMethodData.f_NAME)
        End Sub
    

        Public Overridable Overloads Function setShippingType() As String
        Try
            Dim success As String = "Successfully Set Shipping Type"
            Dim order As OrderInterface = Me.f_weblisketSession.getOrder()
            order.setShippingMethod(Me.f_shippingType)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "setShippingType()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to view Shipping Type"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setShippingType()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

