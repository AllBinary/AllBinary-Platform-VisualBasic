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

    Public Class AbFileUploadFactory
        Public f_logUtil As LogUtil
        Public Shared f_instance As AbFileUploadFactory

        Shared Sub New()
            AbFileUploadFactory.f_instance = New AbFileUploadFactory()
        End Sub

        Private Sub jfields_AbFileUploadFactory()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As AbFileUploadFactory
        Return AbFileUploadFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_AbFileUploadFactory()
        End Sub
    

        Public Overridable Overloads Function getFileItemStreamList(ByVal httpServletRequest As HttpServletRequest) As List
        Try
            Dim fileUpload As AbFileUpload = New AbFileUpload(New AbFileItemFactory())
            Dim iterator As FileItemIterator = fileUpload.getItemIterator(httpServletRequest)
            Dim items As List = New ArrayList()
            Do While iterator.hasNext()
                Dim fileItemStream As FileItemStream = iterator.[next]()
                HttpFileUploadUtil.log(fileItemStream)
                Dim fileItem As AbFileItem = New AbFileItem(fileItemStream.getName(), fileItemStream.getFieldName(), FileItemUtil.getInstance().getBytes(fileItemStream))
                items.add(fileItem)
            jcontinue1:
            Loop
            jbreak1:
            Return items
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPERROR) Then
                Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "get()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    

        Public Overridable Overloads Function getFileItemList(ByVal httpServletRequest As HttpServletRequest) As List
        Try
            Dim abFileUpload_ As AbFileUpload = New AbFileUpload(New AbFileItemFactory())
            Return abFileUpload_.parseRequest(httpServletRequest)
        Catch jex2 As System.Exception
            Dim jt2 As Object = JR.throwable(jex2)
            If TypeOf jt2 Is JException Then
                Dim e As JException = jt2
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPERROR) Then
                Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, "get()", e)
            End If
            Throw JR.toThrow(e)
            Else
                Throw
            End If
        End Try
        End Function
    End Class

End Namespace

