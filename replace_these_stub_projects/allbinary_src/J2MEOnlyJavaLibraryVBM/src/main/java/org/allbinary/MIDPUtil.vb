' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2026 AllBinary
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

    Public Class MIDPUtil
        Public Shared f_instance As MIDPUtil

        Shared Sub New()
            MIDPUtil.f_instance = New MIDPUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As MIDPUtil
        Return MIDPUtil.f_instance
        End Function
    

        Public Overridable Overloads Function createImageWH(ByVal width As Integer, ByVal height As Integer) As Image
        Return Image.createImageWH(width, height)
        End Function
    

        Public Overridable Overloads Function createImageFromByteArray(ByVal imageData As SByte(), ByVal imageOffset As Integer, ByVal imageLength As Integer) As Image
        Return Image.createImageFromByteArray(imageData, imageOffset, imageLength)
        End Function
    

        Public Overridable Overloads Function createImageFromInputStream(ByVal inputStream_ As InputStream) As Image
        Return Image.createImageFromInputStream(inputStream_)
        End Function
    

        Public Overridable Overloads Function createPlayerFromInputStream(ByVal inputStream_ As InputStream, ByVal type As String) As Player
        Return Manager.createPlayerFromInputStream(inputStream_, type)
        End Function
    

        Public Overridable Overloads Function appendItem(ByVal form_ As Form, ByVal item As LcduiItem) As Integer
        Return form_.appendItem(item)
        End Function
    End Class

End Namespace

