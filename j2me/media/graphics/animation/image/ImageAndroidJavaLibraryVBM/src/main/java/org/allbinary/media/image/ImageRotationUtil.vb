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

    Public Class ImageRotationUtil
        Public f_matrix As Matrix
        Public f_anchor As Integer
        Public Shared f_instance As ImageRotationUtil

        Shared Sub New()
            ImageRotationUtil.f_instance = New ImageRotationUtil()
        End Sub

        Private Sub jfields_ImageRotationUtil()
            Me.f_matrix = New Matrix()
            Me.f_anchor = Anchor.f_TOP_LEFT
        End Sub
    

        Public Shared Overloads Function getInstance() As ImageRotationUtil
        Return ImageRotationUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_ImageRotationUtil()
        End Sub
    

        Public Overridable Overloads Function createRotatedImage(ByVal originalImage As Image, ByVal rotationInDegrees As Integer) As Image
        Dim image_ As Image = ImageCreationUtil.getInstance().createImageWH(originalImage.getWidth(), originalImage.getHeight())
        If image_.isMutable() Then
            Dim bitmap As Bitmap = (CType(image_, AndroidImageInterface)).getBitmap()
            Dim width As Integer = bitmap.getWidth()
            Dim height As Integer = bitmap.getHeight()
            Me.f_matrix.setRotate(CSng(rotationInDegrees), CSng((width >> 1)), CSng((height >> 1)))
            Dim canvas_ As Canvas = (CType(image_, AndroidImageInterface)).getCanvas()
            canvas_.concat(Me.f_matrix)
            image_.getGraphics().drawImage(originalImage, 0, 0, Me.f_anchor)
            Return image_
        Else
            Throw JR.toThrow(New JException("Not Mutable"))
        End If
        End Function
    End Class

End Namespace

