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

    Public Class ResourceUtil
        Public f_logUtil As LogUtil
        Public f_path As String
        Public f_ext As String
        Public Shared f_instance As ResourceUtil

        Shared Sub New()
            ResourceUtil.f_instance = New ResourceUtil()
        End Sub

        Private Sub jfields_ResourceUtil()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_path = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_ext = StringUtil.getInstance().f_EMPTY_STRING
        End Sub
    

        Public Shared Overloads Function getInstance() As ResourceUtil
        Return ResourceUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ResourceUtil()
        End Sub
    

        Public Overridable Overloads Sub setLoadingPaths(ByVal path As String, ByVal ext As String)
        Me.f_path = path
        Me.f_ext = ext
        End Sub
    

        Public Overridable Overloads Sub setClassLoader(ByVal classLoader_ As ClassLoader)
        End Sub
    

        Public Overridable Overloads Function getResourceAsStream(ByVal resource As String) As InputStream
        Dim inputStream_ As InputStream = Me.getResourceAsStreamAtStart(resource, 2)
        If inputStream_ Is Nothing Then
            inputStream_ = Me.getResourceAsStreamAtStart(resource, 1)
            If inputStream_ Is Nothing Then
                Throw JR.toThrow(New JException(JR.toString(New StringMaker().append("Unable to obtain: ").append(resource))))
            End If
        End If
        Return inputStream_
        End Function
    

        Public Overloads Function getResourceAsStreamAtStart(ByVal resource As String, ByVal startIndex As Integer) As InputStream
        Dim inputStream_ As InputStream = New FileInputStream(JR.toString(New StringMaker().append(Me.f_path).append(resource).append(Me.f_ext)))
        If inputStream_ IsNot Nothing Then
            Dim byteArray As SByte() = New SByte((inputStream_.available()) - 1) {}
            StreamUtil.getInstance().getByteArray(inputStream_, New ByteArrayOutputStream(), byteArray)
            Return New ByteArrayInputStream(byteArray)
        End If
        Return inputStream_
        End Function
    

        Public Overridable Overloads Sub addResource(ByVal resource As String, ByVal value As Object)
        End Sub
    End Class

End Namespace

