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

    Public Class PaintableToImageUtil
        Public Shared f_instance As PaintableToImageUtil

        Shared Sub New()
            PaintableToImageUtil.f_instance = New PaintableToImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getImage(ByVal paintableInterface As PaintableInterface, ByVal width As Integer, ByVal height As Integer) As Image
        Dim image As Image = GameFeatureImageCacheFactory.getInstance().[get](JR.getClass(PaintableToImageUtil.f_instance), width, height)
        Dim graphics As Graphics = image.getGraphics()
        paintableInterface.paint(graphics)
        Return image
        End Function
    End Class

End Namespace

