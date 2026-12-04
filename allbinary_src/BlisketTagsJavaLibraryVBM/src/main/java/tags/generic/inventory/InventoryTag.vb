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

    Public Class InventoryTag
        Inherits StoreValidationTransformTag
        Public f_logUtil As LogUtil

        Private Sub jfields_InventoryTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            MyBase.New()
            Me.jfields_InventoryTag()
        
        End Sub
    

        Public Overloads Sub search()
        Try
            Dim anyType As Object = New InventoryHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("search", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Me.f_pageContext.getOut().print(result)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to search Inventory by keyword"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "search()", e)
            End If
            Try
                Me.f_pageContext.getOut().print(JR.str([error]) & "<br>")
                Me.f_pageContext.getOut().print("Exception: " & JR.str(e) & "<br>")
            Catch jex2 As System.Exception
                Dim jt2 As Object = JR.throwable(jex2)
                If TypeOf jt2 Is JException Then
                    Dim e2 As JException = jt2
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                    Me.f_logUtil.put("Exception in Exception Handling", Me, "search()", e)
                End If
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Sub viewSummary()
        Try
            Dim anyType As Object = New InventoryHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("viewSummary", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Me.f_pageContext.getOut().print(result)
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            Throw JR.toThrow(e)
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to View Summary"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewSummary()", e)
            End If
            Try
                Me.f_pageContext.getOut().print(JR.str([error]) & "<br>")
                Me.f_pageContext.getOut().print("Exception: " & JR.str(e) & "<br>")
            Catch jex4 As System.Exception
                Dim jt4 As Object = JR.throwable(jex4)
                If TypeOf jt4 Is JException Then
                    Dim e2 As JException = jt4
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_LICENSINGERROR) Then
                    Me.f_logUtil.put("Exception in Exception Handling", Me, "viewSummary())", e)
                End If
                Else
                    Throw
                End If
            End Try
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), GLOBALS2.f_SEARCH) = 0 Then
                    Me.setName("Basic Search Inventory View")
                    Me.setObjectFile("views.generic.inventory.AutoSearchValidationInventoryView")
                    Me.search()
                    Return InventoryTag.f_EVAL_BODY_INCLUDE
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEWSUMMARY) = 0 Then
                    Me.setName("Basic Inventory View")
                    Me.setObjectFile("views.generic.inventory.AutoValidationInventoryView")
                    Me.viewSummary()
                    Return InventoryTag.f_EVAL_BODY_INCLUDE
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                    Me.setName("Basic Inventory View")
                    Me.setObjectFile("views.generic.inventory.AutoValidationInventoryView")
                    Return MyBase.doStartTag()
                Else
                    Throw JR.toThrow(New JException("No Such View Command: " & JR.str(Me.getCommand())))
                End If
            End If
            Throw JR.toThrow(New JException("Command Null"))
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is LicensingException Then
                Dim e As LicensingException = jt5
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return InventoryTag.f_SKIP_BODY
            ElseIf TypeOf jt5 Is JException Then
                Dim e As JException = jt5
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return InventoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

