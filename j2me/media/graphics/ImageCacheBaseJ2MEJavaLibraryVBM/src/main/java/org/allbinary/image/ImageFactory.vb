' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class ImageFactory
        Public Shared f_instance As ImageFactory

        Shared Sub New()
            ImageFactory.f_instance = New ImageFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageFactory
        Return ImageFactory.f_instance
        End Function
    

        Public Overridable Overloads Function createImageUrl(ByVal url As String) As Image
        Return Image.createImage(url)
        End Function
    

        Public Overridable Overloads Function createImage(ByVal caller As String, ByVal width As Integer, ByVal height As Integer) As Image
        Return MIDPUtil.getInstance().createImageWH(width, height)
        End Function
    

        Public Overridable Overloads Function createImageFromInputStream(ByVal key As Object, ByVal inputStream_ As InputStream) As Image
        Dim image_ As Image = MIDPUtil.getInstance().createImageFromInputStream(inputStream_)
        Return image_
        End Function
    

        Public Overridable Overloads Function createImageFromInputStream(ByVal inputStream_ As InputStream) As Image
        Return MIDPUtil.getInstance().createImageFromInputStream(inputStream_)
        End Function
    End Class

End Namespace

