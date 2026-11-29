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

    Public Class QuoteRequestHelper
        Inherits ModifyTable
        Public f_logUtil As LogUtil
        Public f_weblisketSession As WeblisketSession
        Public f_storeFrontInterface As StoreFrontInterface
        Public f_quoteRequest As QuoteRequest

        Private Sub jfields_QuoteRequestHelper()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal hashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_QuoteRequestHelper()
        Dim request As HttpServletRequest = CType(pageContext.getRequest(), HttpServletRequest)
        Me.f_weblisketSession = New WeblisketSession(hashMap, pageContext)
        Me.f_quoteRequest = New QuoteRequest(Me.f_weblisketSession.getUserName(), request)
        Dim storeName As String = CType(hashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        If storeName IsNot Nothing Then
            Me.f_storeFrontInterface = StoreFrontFactory.getInstance(storeName)
        End If
        End Sub
    

        Public Overridable Overloads Function isValid() As Object
        Return Me.f_quoteRequest.isValid()
        End Function
    

        Public Overridable Overloads Function validationInfo() As String
        Return Me.f_quoteRequest.validationInfo()
        End Function
    

        Public Overloads Overrides Function insert() As String
        Try
            Dim values As BasicArrayList = Me.f_quoteRequest.toVector()
            QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance().insert(values)
            Dim success As String = "New QuoteRequest Successfully added to the QuoteRequest Table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "add()")
            End If
            Return success
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to add QuoteRequest"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "add()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function update() As String
        Try
            Dim values As HashMap = Me.f_quoteRequest.toHashMap()
            QuoteRequestEntityFactory.getInstance().getQuoteRequestEntityInstance().update(Me.f_quoteRequest.getUserName(), values)
            Dim success As String = "New QuoteRequest Successfully updated"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF(success, Me, "update()")
            End If
            Return success
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to update QuoteRequest"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function delete() As String
        Return Me.f_commonStrings.f_NOT_IMPLEMENTED
        End Function
    End Class

End Namespace

