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
        Public Shared f_classLoader As Object
        Public Shared f_instance As ResourceUtil

        Shared Sub New()
            ResourceUtil.f_classLoader = NullUtil.getInstance().f_NULL_OBJECT
            ResourceUtil.f_instance = New ResourceUtil()
        End Sub

        Private Sub jfields_ResourceUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ResourceUtil
        Return ResourceUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ResourceUtil()
        End Sub
    

        Public Overridable Overloads Sub setLoadingPaths(ByVal path As String, ByVal ext As String)
        Me.f_logUtil.putF(CommonStrings.getInstance().f_NOT_IMPLEMENTED, Me, "setLoadingPaths")
        End Sub
    

        Public Overridable Overloads Sub setClassLoader(ByVal classLoader_ As ClassLoader)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append("Resource Loader: ").append(JR.getClass(classLoader_))), Me, "setClassLoader")
        ResourceUtil.f_classLoader = classLoader_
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
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim index As Integer = JString.indexOf(resource, commonSeps_.f_COLON)
        Dim resourcePath As String = JString.substring(resource, index + startIndex)
        Dim inputStream_ As InputStream = JR.getResourceAsStream(resourcePath)
        If inputStream_ IsNot Nothing Then
            Return inputStream_
        End If
        Dim classLoader_ As ClassLoader = CType(ResourceUtil.f_classLoader, ClassLoader)
        inputStream_ = classLoader_.getResourceAsStream(resourcePath)
        If inputStream_ IsNot Nothing Then
            Return inputStream_
        End If
        inputStream_ = Thread.currentThread().getContextClassLoader().getResourceAsStream(resourcePath)
        If inputStream_ IsNot Nothing Then
            Return inputStream_
        End If
        Return inputStream_
        End Function
    

        Public Overridable Overloads Sub addResource(ByVal resource As String, ByVal value As Object)
        End Sub
    End Class

End Namespace

