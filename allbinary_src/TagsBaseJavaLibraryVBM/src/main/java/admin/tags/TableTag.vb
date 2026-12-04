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

    Public Class TableTag
        Inherits PropertiesTag
        Public f_logUtil As LogUtil
        Public f_enabled As String
        Public f_tagHelperFactoryInterface As TagHelperFactoryInterface
        Public f_tagRequestHelperFactoryInterface As TagHelperFactoryInterface
        Public f_requestObject As Object
        Public f_current As Object
        Public f_total As Object

        Private Sub jfields_TableTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_TableTag()
        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        End If
        End Sub
    

        Public Overridable Overloads Sub setIsSelected(ByVal enabled As String)
        Me.f_enabled = enabled
        End Sub
    

        Public Overridable Overloads Function isEnabled() As Boolean
        If Not (StringValidationUtil.getInstance().isEmpty(Me.f_enabled)) Then
            If BooleanUtil.getInstance().getFromString(Me.f_enabled) OrElse (JString.compareTo(Me.f_enabled, "on") = 0) Then
                Return True
            End If
        End If
        Return False
        End Function
    

        Public Overridable Overloads Sub setTagHelperFactory(ByVal tagHelperFactoryInterface_ As TagHelperFactoryInterface)
        Me.f_tagHelperFactoryInterface = tagHelperFactoryInterface_
        End Sub
    

        Public Overridable Overloads Function getTagHelperFactoryInterface() As TagHelperFactoryInterface
        Return Me.f_tagHelperFactoryInterface
        End Function
    

        Public Overridable Overloads Sub setTagRequestHelperFactory(ByVal tagHelperFactoryInterface_ As TagHelperFactoryInterface)
        Me.f_tagRequestHelperFactoryInterface = tagHelperFactoryInterface_
        End Sub
    

        Public Overridable Overloads Function getTagRequestHelperFactoryInterface() As TagHelperFactoryInterface
        Return Me.f_tagRequestHelperFactoryInterface
        End Function
    

        Public Overridable Overloads Sub setCurrent(ByVal current As Object)
        Me.f_current = current
        End Sub
    

        Public Overridable Overloads Function getCurrent() As Object
        Return Me.f_current
        End Function
    

        Public Overridable Overloads Sub setTotal(ByVal total As Object)
        Me.f_total = total
        End Sub
    

        Public Overridable Overloads Function getTotal() As Object
        Return Me.f_total
        End Function
    

        Public Overridable Overloads Function drop() As String
        Try
            Dim anyType As Object = Me.getTagHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("drop", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to drop table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, Me.f_commonStrings.f_DROP, e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function create() As String
        Try
            Dim anyType As Object = Me.getTagHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("create", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to create table"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "create()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function restore() As String
        Try
            Dim anyType As Object = Me.getTagHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("restore", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            Dim [error] As String = "Failed to restore backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "restore()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function backup() As String
        Try
            Dim anyType As Object = Me.getTagHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim addressHelperClass As String = JR.getClass(anyType)
            Dim method_ As Method = addressHelperClass.getMethod("backup", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex4 As System.Exception
            Dim jt4 As Object = JR.throwable(jex4)
            If TypeOf jt4 Is JException Then
                Dim e As JException = jt4
            Dim [error] As String = "Failed to make backup"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "backup()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function insert() As String
        Try
            Dim helperClass As String = JR.getClass(Me.f_requestObject)
            Dim method_ As Method = helperClass.getMethod("insert", Nothing)
            Dim result As String = CType(method_.invoke(Me.f_requestObject, Nothing), String)
            Return result
        Catch jex5 As System.Exception
            Dim jt5 As Object = JR.throwable(jex5)
            If TypeOf jt5 Is JException Then
                Dim e As JException = jt5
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
            Dim helperClass As String = JR.getClass(Me.f_requestObject)
            Dim method_ As Method = helperClass.getMethod(Me.f_commonStrings.f_delete_u0, Nothing)
            Dim result As String = CType(method_.invoke(Me.f_requestObject, Nothing), String)
            Return result
        Catch jex6 As System.Exception
            Dim jt6 As Object = JR.throwable(jex6)
            If TypeOf jt6 Is JException Then
                Dim e As JException = jt6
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
            Dim helperClass As String = JR.getClass(Me.f_requestObject)
            Dim method_ As Method = helperClass.getMethod("update", Nothing)
            Dim result As String = CType(method_.invoke(Me.f_requestObject, Nothing), String)
            Return result
        Catch jex7 As System.Exception
            Dim jt7 As Object = JR.throwable(jex7)
            If TypeOf jt7 Is JException Then
                Dim e As JException = jt7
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
                stringBuffer.append("TableTag Helper: ")
                stringBuffer.append(JR.getClass(Me.getTagHelperFactoryInterface()))
                stringBuffer.append(" Request URI: ")
                stringBuffer.append(request.getRequestURI())
                Me.f_logUtil.putF(JR.toString(stringBuffer), Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If Me.getTagRequestHelperFactoryInterface() IsNot Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                    Me.f_logUtil.putF("TableTag RequestHelper: " & JR.str(JR.getClass(Me.getTagRequestHelperFactoryInterface())), Me, Me.f_tagStrings.f_DO_START_TAG)
                End If
            Else
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                    Me.f_logUtil.putF("TableTag RequestHelper: null", Me, Me.f_tagStrings.f_DO_START_TAG)
                End If
            End If
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAG) Then
                Me.f_logUtil.putF("TableTag this.getCommand(): " & JR.str(Me.getCommand()), Me, Me.f_tagStrings.f_DO_START_TAG)
            End If
            If Me.isEnabled() Then
                If Me.getCommand() IsNot Nothing Then
                    If ((((JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0) OrElse (JString.compareTo(Me.getCommand(), SqlStrings.getInstance().f_INSERT_INTO) = 0)) OrElse (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE) = 0)) OrElse (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_UPDATE) = 0)) OrElse (JString.compareTo(Me.getCommand(), SqlStrings.getInstance().f_UPDATE) = 0) Then
                        Me.f_requestObject = Me.getTagRequestHelperFactoryInterface().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
                    End If
                    If (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0) OrElse (JString.compareTo(Me.getCommand(), SqlStrings.getInstance().f_INSERT_INTO) = 0) Then
                        Me.insert()
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE) = 0 Then
                        Me.delete()
                    ElseIf (JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_UPDATE) = 0) OrElse (JString.compareTo(Me.getCommand(), SqlStrings.getInstance().f_UPDATE) = 0) Then
                        Me.update()
                    End If
                    If JString.compareTo(Me.getCommand(), GLOBALS2.f_BACKUP) = 0 Then
                        Dim output As String = Me.backup()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                        Return TableTag.f_SKIP_BODY
                    ElseIf JString.compareTo(Me.getCommand(), GLOBALS2.f_RESTORE) = 0 Then
                        Me.getPropertiesHashMap().put("current", Me.getCurrent())
                        Me.getPropertiesHashMap().put("total", Me.getTotal())
                        Dim output As String = Me.restore()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                        Return TableTag.f_SKIP_BODY
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DROP) = 0 Then
                        Dim output As String = Me.drop()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                        Return TableTag.f_SKIP_BODY
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_CREATE) = 0 Then
                        Dim output As String = Me.create()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                        Return TableTag.f_SKIP_BODY
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_INSERT) = 0 Then
                        Dim output As String = Me.insert()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_DELETE) = 0 Then
                        Dim output As String = Me.delete()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                    ElseIf JString.compareTo(Me.getCommand(), Me.f_commonStrings.f_UPDATE) = 0 Then
                        Dim output As String = Me.update()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(JR.str(output) & "<br />")
                        End If
                    End If
                End If
            End If
            Return TableTag.f_EVAL_BODY_INCLUDE
        Catch jex8 As System.Exception
            Dim jt8 As Object = JR.throwable(jex8)
            If TypeOf jt8 Is LicensingException Then
                Dim e As LicensingException = jt8
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return TableTag.f_SKIP_BODY
            ElseIf TypeOf jt8 Is JException Then
                Dim e As JException = jt8
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return TableTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

