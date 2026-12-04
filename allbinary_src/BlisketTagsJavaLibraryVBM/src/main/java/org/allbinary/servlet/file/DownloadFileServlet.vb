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

    Public Class DownloadFileServlet
        Inherits HttpServlet
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_DOWNLOAD As String
        Public f_DEFAULT_BUFFER_SIZE As Integer

        Public Sub New()
            Me.jfields_DownloadFileServlet()
        End Sub

        Private Sub jfields_DownloadFileServlet()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_DOWNLOAD = "download"
            Me.f_DEFAULT_BUFFER_SIZE = 16384
        End Sub
    

        Public Overridable Overloads Sub processRequest(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Dim inputStream_ As InputStream = Nothing
        Try
            BlisketServletUtil.getInstance().init(request)
            Dim requestPath As String = request.getRequestURI()
            If requestPath Is Nothing Then
                response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
                Return
            End If
            Dim beginIndex As Integer = JString.indexOf(requestPath, Me.f_DOWNLOAD)
            Dim filePath As String = StringUtil.getInstance().f_EMPTY_STRING
            If beginIndex >= 0 Then
                filePath = JString.substring(requestPath, beginIndex + JString.length(Me.f_DOWNLOAD))
            Else
                response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
            End If
            Dim file_ As AbFile = AbFile.createAbFile(JR.str(URLGLOBALS.getWebappPath()) & JR.str(filePath))
            If Not (file_.exists()) Then
                response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
                Return
            End If
            Dim hashMap As HashMap = StdUtil.getInstance().createHashMap()
            Dim authenticationHelper_ As AuthenticationHelper = CType(New AuthenticationHelperFactory().getInstance(hashMap, request), AuthenticationHelper)
            If authenticationHelper_.isAuthenticated() Then
                If AuthenticationHelperUtil.getInstance().isAuthorized(authenticationHelper_, filePath) Then
                    inputStream_ = CloudStreamUtil.getInstance().getFile(file_)
                    Dim contentType As String = Me.getServletContext().getMimeType(file_.getName())
                    If contentType Is Nothing Then
                        contentType = "application/octet-stream"
                    End If
                    response.reset()
                    response.setBufferSize(Me.f_DEFAULT_BUFFER_SIZE)
                    response.setContentType(contentType)
                    response.setHeader("Content-Length", JString.valueOf(file_.length()))
                    Dim stringBuffer As StringMaker = New StringMaker()
                    stringBuffer.append(("attachment; filename=" & """" & ""))
                    stringBuffer.append(file_.getName())
                    stringBuffer.append(CommonSeps.getInstance().f_QUOTE)
                    response.setHeader("Content-Disposition", JR.toString(stringBuffer))
                    StreamUtil.getInstance().[get](inputStream_, response.getOutputStream(), New SByte((16348) - 1) {})
                Else
                    response.sendError(HttpServletResponse.f_SC_UNAUTHORIZED, "You are not Authorized")
                End If
            Else
                response.sendError(HttpServletResponse.f_SC_UNAUTHORIZED, "Please Login")
            End If
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processRequest()", e)
            End If
            response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(response.getOutputStream())
            If Not (StreamUtil.getInstance().close(inputStream_)) Then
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
        Return "Serves Up Cloud Files"
        End Function
    End Class

End Namespace

