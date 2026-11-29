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

    Public Class AnimationFrameToImageUtil
        Public Shared f_instance As AnimationFrameToImageUtil

        Shared Sub New()
            AnimationFrameToImageUtil.f_instance = New AnimationFrameToImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As AnimationFrameToImageUtil
        Return AnimationFrameToImageUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceTranslate(ByVal width As Integer, ByVal height As Integer, ByVal animationInterface As Animation) As Image
        Dim image As Image = GameFeatureImageCacheFactory.getInstance().[get](JR.getClass(AnimationFrameToImageUtil.f_instance), ((width * 3) >> 1), ((height * 3) >> 1))
        Dim graphics As Graphics = image.getGraphics()
        Dim tranlateX As Integer = (width >> 2)
        Dim tranlateY As Integer = (height >> 2)
        graphics.translate(tranlateX, tranlateY)
        animationInterface.paintXY(graphics, 0, 0)
        graphics.translate(-(tranlateX), -(tranlateY))
        Return image
        End Function
    

        Public Overridable Overloads Function getInstanceWH(ByVal width As Integer, ByVal height As Integer, ByVal animationInterface As Animation) As Image
        Dim image As Image = GameFeatureImageCacheFactory.getInstance().[get](JR.getClass(AnimationFrameToImageUtil.f_instance), width, height)
        Dim graphics As Graphics = image.getGraphics()
        animationInterface.paintXY(graphics, 0, 0)
        Return image
        End Function
    End Class

End Namespace

