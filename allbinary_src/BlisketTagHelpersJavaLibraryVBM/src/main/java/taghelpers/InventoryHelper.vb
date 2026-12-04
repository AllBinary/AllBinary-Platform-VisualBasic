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

    Public Class InventoryHelper
        Inherits TagHelper
        Public f_logUtil As LogUtil
        Public f_basicItemData As BasicItemData
        Public f_weblisketSession As WeblisketSession
        Public f_response As HttpServletResponse
        Public f_request As HttpServletRequest
        Public f_streetAddress As StreetAddress
        Public f_id As String
        Public f_searchRequest As SearchRequest

        Private Sub jfields_InventoryHelper()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_basicItemData = BasicItemData.getInstance()
        End Sub
    

        Public Sub New(ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            Me.jfields_InventoryHelper()
        Me.f_response = CType(pageContext.getResponse(), HttpServletResponse)
        Me.f_request = CType(pageContext.getRequest(), HttpServletRequest)
        Dim storeName As String = CType(propertiesHashMap.[get](StoreFrontData.getInstance().f_NAME), String)
        Dim xslFile As String = CType(propertiesHashMap.[get](TransformInfoData.getInstance().f_TEMPLATEFILENAME), String)
        If storeName IsNot Nothing Then
            Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(storeName)
            Dim contentType As String = AcceptableResponseGenerator.getInstance().[get](Me.f_request)
            Dim searchParams_ As SearchParams = New SearchParams(Me.f_request)
            Me.f_searchRequest = New SearchRequest(storeFrontInterface_, searchParams_, xslFile, contentType, propertiesHashMap, pageContext)
        End If
        Me.getFormData()
        End Sub
    

        Public Overloads Sub getFormData()
        Me.f_id = Me.f_request.getParameter(Me.f_basicItemData.f_ID)
        End Sub
    

        Public Overridable Overloads Function viewSummary() As String
        Try
            Dim inventoryViewSearchInterface_ As InventoryViewSearchInterface = InventoryViewFactory.getInstance(Me.f_searchRequest)
            Dim result As String = inventoryViewSearchInterface_.getProduct(Me.f_id)
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successfull Inventory View Summary", Me, "viewSummary()")
            End If
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to View Summary"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewSummary()", e)
            End If
            Return JR.str([error]) & "<br>" & "Exception: " & JR.str(e) & "<br>"
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function search() As String
        Try
            Dim stringUtil_ As StringUtil = StringUtil.getInstance()
            Dim keywords As String = CType(Me.f_searchRequest.getParams().[get]().[get](Me.f_basicItemData.f_KEYWORDS), String)
            If (keywords Is Nothing) OrElse (JString.compareTo(keywords, stringUtil_.f_EMPTY_STRING) = 0) Then
                Return "Please enter a keyword in the search field above the Search button."
            End If
            Dim inventoryViewSearchInterface_ As InventoryViewSearchInterface = InventoryViewFactory.getInstance(Me.f_searchRequest)
            Dim result As String = inventoryViewSearchInterface_.searchSingleDynamicPage()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGS) Then
                Me.f_logUtil.putF("Successful Inventory Dynamic Search", Me, "searchSingleDynamicPage()")
            End If
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to search Inventory by keyword"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "searchSingleDynamicPage()", e)
            End If
            Return JR.str([error]) & "<br>" & "Exception: " & JR.str(e) & "<br>"
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

