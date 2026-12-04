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

    Public Class OrderHistoryTag
        Inherits StoreValidationTransformTag
        Public f_logUtil As LogUtil
        Public f_status As String

        Private Sub jfields_OrderHistoryTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_OrderHistoryTag()
        End Sub
    

        Public Overridable Overloads Sub setStatus(ByVal value As String)
        Me.f_status = value
        End Sub
    

        Public Overloads Function setOrderStatus() As String
        Try
            Dim anyType As Object = New OrderHistoryHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("setOrderStatus", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to view order table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "setOrderStatus()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            Me.setName("Basic Order History View")
            Me.setObjectFile("views.generic.order.history.ValidationView")
            If Me.getCommand() IsNot Nothing Then
                If JString.compareTo(Me.getCommand(), OrderHistoryData.f_SETSTATUS) = 0 Then
                    Me.getPropertiesHashMap().put(OrderHistoryData.f_STATUS, Me.f_status)
                    Me.f_pageContext.getOut().print(Me.setOrderStatus())
                ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_VIEW) = 0 Then
                Else
                    Throw JR.toThrow(New JException("No Such View Command: " & JR.str(Me.getCommand())))
                End If
                Return MyBase.doStartTag()
            End If
            Throw JR.toThrow(New JException("Command Null"))
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return OrderHistoryTag.f_SKIP_BODY
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return OrderHistoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

