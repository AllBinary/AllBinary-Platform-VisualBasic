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

    Public Class ModifyTag
        Inherits HelperTag
        Public f_logUtil As LogUtil

        Private Sub jfields_ModifyTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New(ByVal tagHelperFactoryInterface_ As TagHelperFactoryInterface)
            MyBase.New(tagHelperFactoryInterface_)
            Me.jfields_ModifyTag()
        
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Function insert() As String
        Try
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod("insert", Nothing)
            Dim result As String = CType(method_.invoke(Me.getHelper(), Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to insert"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "insert()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function delete() As String
        Try
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_delete_u0, Nothing)
            Dim result As String = CType(method_.invoke(Me.getHelper(), Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to delete"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "delete()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function update() As String
        Try
            Dim helperClass As String = JR.getClass(Me.getHelper())
            Dim method_ As Method = helperClass.getMethod("update", Nothing)
            Dim result As String = CType(method_.invoke(Me.getHelper(), Nothing), String)
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to update"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "update()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function doStartTag() As Integer
        Try
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Dim request As HttpServletRequest = CType(Me.f_pageContext.getRequest(), HttpServletRequest)
                Dim stringBuffer As StringMaker = New StringMaker()
                stringBuffer.append("Command: ")
                stringBuffer.append(Me.getCommand())
                stringBuffer.append(" Request URI: ")
                stringBuffer.append(request.getRequestURI())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            End If
            If Me.getCommand() IsNot Nothing Then
                Me.setHelper()
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                If JString.compareTo(Me.getCommand(), commonStrings_.f_INSERT) = 0 Then
                    Dim output As String = Me.insert()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                        Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                    End If
                ElseIf JString.compareTo(Me.getCommand(), commonStrings_.f_DELETE_u6) = 0 Then
                    Dim output As String = Me.delete()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                        Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                    End If
                ElseIf JString.compareTo(Me.getCommand(), commonStrings_.f_UPDATE) = 0 Then
                    Dim output As String = Me.update()
                    If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                        Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                    End If
                End If
            End If
            Return Me.f_EVAL_BODY_INCLUDE
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is LicensingException Then
                Dim e As LicensingException = jt4
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return ModifyTag.f_SKIP_BODY
            ElseIf TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return ModifyTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

