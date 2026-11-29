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

    Public Class ImageProcessorInput
        Public f_bufferedImageArray As BufferedImage()
        Public f_files As File()
    

        Public Sub New(ByVal files As File(), ByVal bufferedImageArray As BufferedImage())
            MyBase.New()
        
        Me.f_bufferedImageArray = bufferedImageArray
        Me.f_files = files
        End Sub
    

        Public Overridable Overloads Function getBufferedImageArray() As BufferedImage()
        Return Me.f_bufferedImageArray
        End Function
    

        Public Overridable Overloads Function getFiles() As File()
        Return Me.f_files
        End Function
    End Class

End Namespace

