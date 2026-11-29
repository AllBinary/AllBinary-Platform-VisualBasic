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

    Public Class InputImageType
        Public f_name As String
        Public f_index As Integer
        Public Shared f_hashMap As HashMap
        Public Shared f_TYPE_VECTOR As BasicArrayList
        Public Shared f_CAPTURE As InputImageType
        Public Shared f_COMPARISON As InputImageType
        Public Shared f_MOTION As InputImageType

        Shared Sub New()
            InputImageType.f_hashMap = StdUtil.getInstance().createHashMap()
            InputImageType.f_TYPE_VECTOR = New BasicArrayListD()
            InputImageType.f_CAPTURE = New InputImageType("Capture", 0)
            InputImageType.f_COMPARISON = New InputImageType("Comparison", 1)
            InputImageType.f_MOTION = New InputImageType("Motion", 2)
        End Sub
    

        Public Sub New(ByVal name As String, ByVal index As Integer)
        Me.f_name = name
        Me.f_index = index
        InputImageType.f_TYPE_VECTOR.add(Me)
        InputImageType.f_hashMap.put(Me.getName(), Me)
        End Sub
    

        Public Overrides Function ToString() As String
        Return "ImageType: " & JR.str(Me.getName())
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Shared Overloads Function getInstance(ByVal imageTypeString As String) As InputImageType
        Return CType(InputImageType.f_hashMap.[get](imageTypeString), InputImageType)
        End Function
    

        Public Shared Overloads Function getAllAsVector() As BasicArrayList
        Return InputImageType.f_TYPE_VECTOR
        End Function
    

        Public Overridable Overloads Function getIndex() As Integer
        Return Me.f_index
        End Function
    End Class

End Namespace

