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

    Public Class CloudStreamUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As CloudStreamUtil

        Shared Sub New()
            CloudStreamUtil.f_instance = New CloudStreamUtil()
        End Sub

        Public Sub New()
            Me.jfields_CloudStreamUtil()
        End Sub

        Private Sub jfields_CloudStreamUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As CloudStreamUtil
        Return CloudStreamUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getFile(ByVal file_ As AbFile) As InputStream
        Dim inputStream_ As InputStream = AbFileInputStream.createFromAbFile(file_)
        Dim available As Integer = inputStream_.available()
        If available > 0 Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Cloud File Bytes: " & JR.str(available), Me, "processRequest()")
            End If
        End If
        Return inputStream_
        End Function
    

        Public Overridable Overloads Function getFileAnyWhere(ByVal file_ As AbFile) As InputStream
        Dim inputStream_ As InputStream = New AbFileLocalInputStream(file_)
        Dim available As Integer = inputStream_.available()
        If available > 0 Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Local File Bytes: " & JR.str(available), Me, "processRequest()")
            End If
        Else
            inputStream_ = AbFileInputStream.createFromAbFile(file_)
            available = inputStream_.available()
            If available > 0 Then
                If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEWERROR) Then
                    Me.f_logUtil.putF("Cloud File Bytes: " & JR.str(available), Me, "processRequest()")
                End If
            End If
        End If
        Return inputStream_
        End Function
    

        Public Overridable Overloads Function getFileLocal(ByVal file_ As AbFile) As InputStream
        Dim inputStream_ As InputStream = New AbFileLocalInputStream(file_)
        Dim available As Integer = inputStream_.available()
        If available > 0 Then
            If LogConfigTypes.f_LOGGING.contains(LogConfigTypeFactory.getInstance().f_VIEW) Then
                Me.f_logUtil.putF("Local File Bytes: " & JR.str(available), Me, "processRequest()")
            End If
        End If
        Return inputStream_
        End Function
    End Class

End Namespace

