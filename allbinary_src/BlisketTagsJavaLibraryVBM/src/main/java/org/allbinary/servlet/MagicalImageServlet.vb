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

    Public Class MagicalImageServlet
        Inherits HttpServlet
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings

        Public Sub New()
            Me.jfields_MagicalImageServlet()
        End Sub

        Private Sub jfields_MagicalImageServlet()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Sub processRequest(ByVal request As HttpServletRequest, ByVal response As HttpServletResponse)
        Dim inputStream_ As InputStream = Nothing
        Try
            BlisketServletUtil.getInstance().init(request)
            Dim requestURI As String = request.getRequestURI()
            Dim file_ As AbFile = AbFile.createAbFile(JR.str(URLGLOBALS.getWebappPath()) & JR.str(requestURI))
            inputStream_ = CloudStreamUtil.getInstance().getFileAnyWhere(file_)
            Dim outputStream_ As ByteArrayOutputStream = New ByteArrayOutputStream(8000)
            Dim byteArray As SByte() = StreamUtil.getInstance().getByteArray(inputStream_, outputStream_, New SByte((16384) - 1) {})
            response.setContentType("image/jpeg;charset=utf-8")
            response.getOutputStream().write(byteArray)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, "processRequest()", e)
            End If
            Else
                Throw
            End If
        Finally
            StreamUtil.getInstance().close(response.getOutputStream())
            If Not (StreamUtil.getInstance().close(inputStream_)) Then
                response.sendError(HttpServletResponse.f_SC_NOT_FOUND)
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
        Return "Serves Up Image From Local or Cloud"
        End Function
    End Class

End Namespace

