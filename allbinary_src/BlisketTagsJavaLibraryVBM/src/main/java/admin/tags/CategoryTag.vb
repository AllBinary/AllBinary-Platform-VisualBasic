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

    Public Class CategoryTag
        Inherits TableTag
        Public f_logUtil As LogUtil
        Public f_xsl As String

        Private Sub jfields_CategoryTag()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Sub New()
            Me.jfields_CategoryTag()
        Me.setTagHelperFactory(New CategoryHelperFactory())
        Me.setTagRequestHelperFactory(New CategoryRequestHelperFactory())
        End Sub
    

        Public Overridable Overloads Sub setXsl(ByVal value As String)
        Me.f_xsl = value
        End Sub
    

        Public Overloads Function viewCategory() As String
        Try
            Dim anyType As Object = New CategoryRequestHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("viewCategory", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is LicensingException Then
                Dim e As LicensingException = jt1
            Throw JR.toThrow(e)
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim [error] As String = "Failed to view a Category"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewCategory()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Function viewCategories() As String
        Try
            Dim anyType As Object = New CategoryRequestHelperFactory().getInstance(Me.getPropertiesHashMap(), Me.f_pageContext)
            Dim helperClass As String = JR.getClass(anyType)
            Dim method_ As Method = helperClass.getMethod("viewCategories", Nothing)
            Dim result As String = CType(method_.invoke(anyType, Nothing), String)
            Return result
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is LicensingException Then
                Dim e As LicensingException = jt2
            Throw JR.toThrow(e)
            ElseIf TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim [error] As String = "Failed to view a Categories"
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_SQLTAGSERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "viewCategories()", e)
            End If
            Return [error]
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overloads Overrides Function doStartTag() As Integer
        Try
            If Me.isEnabled() Then
                If Me.getCommand() IsNot Nothing Then
                    Me.getPropertiesHashMap().put(TransformInfoData.getInstance().f_TEMPLATEFILENAME, Me.f_xsl)
                    If JString.compareTo(Me.getCommand(), CategoryData.getInstance().f_VIEW) = 0 Then
                        Dim output As String = Me.viewCategory()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(output)
                        End If
                    ElseIf JString.compareTo(Me.getCommand(), CategoryData.getInstance().f_VIEW) = 0 Then
                        Dim output As String = Me.viewCategories()
                        If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_JSPTAGEXTRAOUTPUT) Then
                            Me.f_pageContext.getOut().print(output)
                        End If
                    Else
                        Return MyBase.doStartTag()
                    End If
                End If
            End If
            Return CategoryTag.f_SKIP_BODY
        Catch jex3 As System.Exception
            Dim jt3 As Object = JR.throwable(jex3)
            If TypeOf jt3 Is LicensingException Then
                Dim e As LicensingException = jt3
            AbResponseHandler.sendJspTagLicensingRedirect(Me.f_pageContext, e)
            Return CategoryTag.f_SKIP_BODY
            ElseIf TypeOf jt3 Is JException Then
                Dim e As JException = jt3
            AbResponseHandler.sendJspTagRedirect(Me.f_pageContext, e)
            Return CategoryTag.f_SKIP_BODY
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

