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

    Public Class MediaData
        Public f_name As String
        Public f_type As String
        Public f_extension As String
        Public Shared f_hashMap As HashMap

        Shared Sub New()
            MediaData.f_hashMap = StdUtil.getInstance().createHashMap()
        End Sub
    

        Public Sub New(ByVal a_Name As String)
        Me.f_name = a_Name
        Me.f_extension = "." & JR.str(Me.f_name)
        Me.f_type = MediaTypeData.getInstance().f_NOT_RESIZABLE_MEDIA
        MediaData.f_hashMap.put(a_Name, Me)
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function [getType]() As String
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Function getExtension() As String
        Return Me.f_extension
        End Function
    

        Public Overridable Overloads Function isConvertableTo(ByVal mediaData_ As MediaData) As Boolean
        If (JR.same(Me, MediaDataFactory.getInstance().f_GIF)) AndAlso (JR.same(mediaData_, MediaDataFactory.getInstance().f_JPG)) Then
            Return True
        End If
        Return False
        End Function
    

        Public Overrides Function ToString() As String
        Return Me.getName()
        End Function
    

        Public Shared Overloads Function [get](ByVal a_Name As String) As MediaData
        Dim mediaData_ As MediaData = CType(MediaData.f_hashMap.[get](a_Name), MediaData)
        If mediaData_ IsNot Nothing Then
            Return mediaData_
        Else
            Throw JR.toThrow(New JException("No Such MediaData"))
        End If
        End Function
    

        Public Shared Overloads Function getDefault() As MediaData
        Return MediaDataFactory.getInstance().f_JPG
        End Function
    

        Public Shared Overloads Function toHashMap() As HashMap
        Return MediaData.f_hashMap
        End Function
    End Class

End Namespace

