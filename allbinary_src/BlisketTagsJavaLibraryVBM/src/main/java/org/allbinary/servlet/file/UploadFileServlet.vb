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

    Public Class UploadFileServlet
        Inherits HttpServlet
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_requestHashMap As HashMap
        Public f_fileName As String

        Public Sub New()
            Me.jfields_UploadFileServlet()
        End Sub

        Private Sub jfields_UploadFileServlet()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub processRequest(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Dim isError As Boolean = False
        Dim inputStream_ As InputStream = Nothing
        Try
            BlisketServletUtil.getInstance().init(request)
            Me.f_requestHashMap = New MultipartRequestParams(request).toHashMap()
            Dim filePath As String = CType(Me.f_requestHashMap.[get](FileUploadData.getInstance().f_UPLOAD_TO_FILE_PATH), String)
            If filePath Is Nothing Then
                isError = True
                response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
                Return
            End If
            Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim authenticationHelper_ As AuthenticationHelper = CType(New AuthenticationHelperFactory().getInstance(hashMap, request), AuthenticationHelper)
            If authenticationHelper_.isAuthenticated() Then
                If AuthenticationHelperUtil.getInstance().isAuthorized(authenticationHelper_, filePath) Then
                    Me.saveFile(filePath)
                    response.setContentType("text/plain")
                    response.getOutputStream().write(JString.getBytes("OK!"))
                Else
                    isError = True
                    response.sendError(HttpServletResponse.f_SC_UNAUTHORIZED, "You are not Authorized")
                End If
            Else
                isError = True
                response.sendError(HttpServletResponse.f_SC_UNAUTHORIZED, "Please Login")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processRequest()", e)
            End If
            isError = True
            response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
            Else
                Throw
            End If
        Finally
            If Not (isError) Then
                StreamUtil.getInstance().close(response.getOutputStream())
            End If
            If Not (StreamUtil.getInstance().close(inputStream_)) Then
            End If
        End Try
        End Sub
    

        Public Overloads Sub saveFile(ByVal filePath As String)
        Dim fileOutputStream As AbFileOutputStream = Nothing
        Try
            Dim fileItem As FileItem = CType(Me.f_requestHashMap.[get](FileUploadData.getInstance().f_FILE_DATA), FileItem)
            If (fileItem IsNot Nothing) AndAlso (fileItem.getSize() > 1) Then
                Me.f_fileName = HttpRequestUtil.getInstance().generateFileName(fileItem.getName())
                If JString.endsWith(filePath, "/") OrElse JString.endsWith(filePath, ("" & "\" & "")) Then
                    filePath = JR.str(filePath) & JR.str(Me.f_fileName)
                End If
                Dim file_ As AbFile = AbFile.createAbFile(JR.str(URLGLOBALS.getWebappPath()) & JR.str(filePath))
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_HTTPREQUEST) Then
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append("Uploaded File: ")
                    stringBuffer.append(Me.f_fileName)
                    stringBuffer.append(" New File: ")
                    stringBuffer.append(file_.getPath())
                    Me.f_logUtil.putF(JR.toString(stringBuffer), Me, "saveFile()")
                End If
                HttpFileUploadUtil.log(fileItem)
                Dim byteArray As SByte() = fileItem.[get]()
                If file_.isFile() Then
                    file_.delete()
                    file_.createNewFile()
                End If
                fileOutputStream = AbFileOutputStream.createFromAbFile(file_)
                fileOutputStream.write(byteArray)
            End If
        Finally
            If fileOutputStream IsNot Nothing Then
                fileOutputStream.close()
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub doGet(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Me.processRequest(request, response)
        End Sub
    

        Public Overridable Overloads Sub doPost(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Me.processRequest(request, response)
        End Sub
    

        Public Overridable Overloads Function getServletInfo() As String
        Return "Upload Cloud Files"
        End Function
    End Class

End Namespace

