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

    Public Class MultipartRequestParams
        Inherits RequestParams
        Public f_logUtil As LogUtil
        Public f_special As Boolean

        Private Sub jfields_MultipartRequestParams()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_special = False
        End Sub
    

        Public Sub New(ByVal request As HttpServletRequest)
            MyBase.New()
            Me.jfields_MultipartRequestParams()
        
        Me.processMultipartRequest(request)
        End Sub
    

        Public Sub New(ByVal pageContext As PageContext)
            MyBase.New()
            Me.jfields_MultipartRequestParams()
        
        Me.processMultipartRequest(CType(pageContext.getRequest(), HttpServletRequest))
        End Sub
    

        Public Overridable Overloads Sub setSpecial()
        Me.f_special = True
        End Sub
    

        Public Overloads Sub processMultipartRequest(ByVal request As HttpServletRequest)
        Try
            Dim specialRequest As HashMap = StdUtil.getInstance().createHashMap()
            Dim multipartRequestList As List = AbFileUploadFactory.getInstance().getFileItemStreamList(request)
            If multipartRequestList IsNot Nothing Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("FileItem List Size: " & JR.str(multipartRequestList.size()), Me, "processMultipartRequest()")
                End If
                Dim fileItemArray As Object() = multipartRequestList.toArray()
                Dim size As Integer = fileItemArray.Length
                If True Then
                Dim index As Integer = 0
                Do While index < size
                    Dim fileItem As FileItem = CType(fileItemArray(index), FileItem)
                    Dim name As String = fileItem.getName()
                    If StringValidationUtil.getInstance().isEmpty(name) Then
                        specialRequest.put(fileItem.getFieldName(), fileItem.getString())
                    Else
                        specialRequest.put(fileItem.getFieldName(), fileItem)
                    End If
                jcontinue1:
                    index += 1
                Loop
                End If
                jbreak1:
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Me.f_logUtil.putF("Special Request Data: " & JR.str(JR.toString(specialRequest)), Me, "processMultipartRequest()")
                End If
                Me.setSpecial()
                Me.setMap(specialRequest)
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is InvalidContentTypeException Then
                Dim e As InvalidContentTypeException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                Me.f_logUtil.putF("Using Normal RequestParams", Me, "processMultipartRequest()")
            End If
            MyBase.setMap(request.getParameterMap())
            ElseIf TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUESTERROR) Then
                Me.f_logUtil.putF("Should Not Occur", Me, "processMultipartRequest()")
            End If
            MyBase.setMap(request.getParameterMap())
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overloads Overrides Function toHashMap() As HashMap
        If Me.f_special Then
            Return CType(Me.getMap(), HashMap)
        Else
            Return MyBase.toHashMap()
        End If
        End Function
    End Class

End Namespace

