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

    Public Class BasketHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_propertiesHashMap As HashMap
        Public f_pageContext As PageContext
        Public f_MAX As Integer

        Private Sub jfields_BasketHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_MAX = 200
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_BasketHelper()
        Me.f_propertiesHashMap = hashMap
        Me.f_pageContext = pageContext
        Dim storeName As String = CType(Me.f_propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        End If
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        End Sub
    

        Public Overridable Overloads Function isBasketEmpty() As Object
        Try
            Dim basket As BasketInterface = Me.f_weblisketSession.getOrder().getBasket()
            If basket.getNumberOfItems().intValue() <= 0 Then
                Return True
            Else
                Return False
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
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
    End Class

End Namespace

