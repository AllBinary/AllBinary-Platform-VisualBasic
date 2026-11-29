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

    Public Class CharacterSetData
        Public f_US_ASCII As String
        Public f_ISO_8859_1 As String
        Public f_UTF_8 As String
        Public f_UTF_16 As String
        Public f_UTF_16BE As String
        Public f_UTF_16LE As String
        Public Shared f_instance As CharacterSetData

        Shared Sub New()
            CharacterSetData.f_instance = New CharacterSetData()
        End Sub

        Private Sub jfields_CharacterSetData()
            Me.f_US_ASCII = "US-ASCII"
            Me.f_ISO_8859_1 = "ISO-8859-1"
            Me.f_UTF_8 = "UTF-8"
            Me.f_UTF_16 = "UTF-16"
            Me.f_UTF_16BE = "UTF-16BE"
            Me.f_UTF_16LE = "UTF-16LE"
        End Sub
    

        Public Shared Overloads Function getInstance() As CharacterSetData
        Return CharacterSetData.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_CharacterSetData()
        End Sub
    End Class

End Namespace

