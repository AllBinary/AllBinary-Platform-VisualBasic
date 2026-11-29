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

    Public Class CapturedImageWorkerResultsEvent
        Inherits AllBinaryEventObject
        Public f_frame As Object
        Public f_bufferedImage As BufferedImage
    

        Public Sub New(ByVal anyType As Object, ByVal frame As Object, ByVal bufferedImage As BufferedImage)
            MyBase.New(anyType)
        
        Me.f_frame = frame
        Me.setBufferedImage(bufferedImage)
        End Sub
    

        Public Overridable Overloads Function getBufferedImage() As BufferedImage
        Return Me.f_bufferedImage
        End Function
    

        Public Overloads Sub setBufferedImage(ByVal bufferedImage As BufferedImage)
        Me.f_bufferedImage = bufferedImage
        End Sub
    

        Public Overridable Overloads Function getFrame() As Object
        Return Me.f_frame
        End Function
    End Class

End Namespace

