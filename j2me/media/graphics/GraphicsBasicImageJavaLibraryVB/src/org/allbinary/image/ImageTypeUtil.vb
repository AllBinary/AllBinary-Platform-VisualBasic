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

    Public Class ImageTypeUtil
        Public f_PNG As String
        Public f_JPG As String
        Public f_GIF As String
        Public f_list As BasicArrayList
        Public Shared f_SINGLETON As ImageTypeUtil

        Shared Sub New()
            ImageTypeUtil.f_SINGLETON = New ImageTypeUtil()
        End Sub

        Private Sub jfields_ImageTypeUtil()
            Me.f_PNG = "png"
            Me.f_JPG = "jpg"
            Me.f_GIF = "gif"
            Me.f_list = New BasicArrayListD()
        End Sub
    

        Public Sub New()
            Me.jfields_ImageTypeUtil()
        Me.f_list.add(Me.f_JPG)
        Me.f_list.add(Me.f_GIF)
        Me.f_list.add(Me.f_PNG)
        End Sub
    

        Public Overridable Overloads Function isSupported(ByVal mediaFileType As String) As Boolean
        mediaFileType = JString.toLowerCase(mediaFileType)
        If True Then
        Dim index As Integer = Me.f_list.size() - 1
        Do While index >= 0
            Dim name As String = CType(Me.f_list.f_objectArray(index), String)
            If JString.compareTo(mediaFileType, name) = 0 Then
                Return True
            End If
        jcontinue1:
            index -= 1
        Loop
        End If
        jbreak1:
        Return False
        End Function
    

        Public Shared Overloads Function getInstance() As ImageTypeUtil
        Return ImageTypeUtil.f_SINGLETON
        End Function
    End Class

End Namespace

