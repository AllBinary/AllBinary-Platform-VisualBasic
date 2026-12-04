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
        Public Shared f_instance As ResourceUtil

        Shared Sub New()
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
    

        Public Overridable Overloads Function getResourceAsStream(ByVal resource As String) As InputStream
        Dim inputStream_ As InputStream = JR.getResourceAsStream(resource)
        If inputStream_ Is Nothing Then
            inputStream_ = Me.getResourceAsStreamAtStart(resource, 2)
            If inputStream_ Is Nothing Then
                inputStream_ = Me.getResourceAsStreamAtStart(resource, 1)
                If inputStream_ Is Nothing Then
                    Dim stringMaker_ As StringMaker = New StringMaker()
                    Dim index As Integer = JString.lastIndexOf(resource, AscW("/"c))
                    Dim resourcePath As String = JString.substring(resource, index + 1)
                    inputStream_ = JR.getResourceAsStream(resourcePath)
                    If inputStream_ Is Nothing Then
                        resourcePath = JString.substring(resource, index)
                        inputStream_ = JR.getResourceAsStream(resourcePath)
                        If inputStream_ Is Nothing Then
                            Dim RES As String = "res"
                            resourcePath = JR.toString(stringMaker_.append(RES).append(JString.substring(resource, index)))
                            inputStream_ = JR.getResourceAsStream(resourcePath)
                            If inputStream_ Is Nothing Then
                                stringMaker_.delete(0, stringMaker_.length())
                                resourcePath = JR.toString(stringMaker_.append("/").append(RES).append(JString.substring(resource, index)))
                                inputStream_ = JR.getResourceAsStream(resourcePath)
                                Dim COLON As String = CommonSeps.getInstance().f_COLON
                                If inputStream_ Is Nothing Then
                                    stringMaker_.delete(0, stringMaker_.length())
                                    resourcePath = JR.toString(stringMaker_.append(RES).append(COLON).append(JString.substring(resource, index)))
                                    inputStream_ = JR.getResourceAsStream(resourcePath)
                                    If inputStream_ Is Nothing Then
                                        stringMaker_.delete(0, stringMaker_.length())
                                        resourcePath = JR.toString(stringMaker_.append(RES).append(COLON).append(JString.substring(resource, index + 1)))
                                        inputStream_ = JR.getResourceAsStream(resourcePath)
                                        If inputStream_ Is Nothing Then
                                            Dim RESOURCE_STRING As String = "resource"
                                            stringMaker_.delete(0, stringMaker_.length())
                                            resourcePath = JR.toString(stringMaker_.append(RESOURCE_STRING).append(COLON).append(JString.substring(resource, index)))
                                            inputStream_ = JR.getResourceAsStream(resourcePath)
                                            If inputStream_ Is Nothing Then
                                                stringMaker_.delete(0, stringMaker_.length())
                                                resourcePath = JR.toString(stringMaker_.append(RESOURCE_STRING).append(COLON).append(JString.substring(resource, index + 1)))
                                                inputStream_ = JR.getResourceAsStream(resourcePath)
                                                If inputStream_ Is Nothing Then
                                                    stringMaker_.delete(0, stringMaker_.length())
                                                    Throw JR.toThrow(New JException(JR.toString(stringMaker_.append("Unable to obtain: ").append(resource))))
                                                End If
                                            End If
                                        End If
                                    End If
                                End If
                            End If
                        End If
                    End If
                End If
            End If
        End If
        Return inputStream_
        End Function
    

        Public Overloads Function getResourceAsStreamAtStart(ByVal resource As String, ByVal startIndex As Integer) As InputStream
        Dim stringMaker_ As StringMaker = New StringMaker()
        Dim index As Integer = JString.indexOf(resource, CommonSeps.getInstance().f_COLON)
        Dim resourcePath As String = JString.substring(resource, index + startIndex)
        Dim inputStream_ As InputStream = JR.getResourceAsStream(resourcePath)
        If inputStream_ IsNot Nothing Then
            Return inputStream_
        End If
        Return inputStream_
        End Function
    

        Public Overridable Overloads Sub addResource(ByVal resource As String, ByVal value As Object)
        End Sub
    End Class

End Namespace

