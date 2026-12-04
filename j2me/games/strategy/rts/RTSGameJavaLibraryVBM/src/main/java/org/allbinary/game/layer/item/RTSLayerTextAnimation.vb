' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class RTSLayerTextAnimation
        Inherits Animation
        Implements UpdateMyFontInterface
        Public f_image As Image
        Public f_text As String
        Public f_myFontProcessor As MyFontProcessor
        Public f_fontHeight As Integer

        Private Sub jfields_RTSLayerTextAnimation()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_fontHeight = 0
        End Sub
    

        Public Sub New(ByVal text As String, ByVal image_ As Image)
            Me.jfields_RTSLayerTextAnimation()
        Me.f_text = text
        Me.f_image = image_
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        MyBase.paintXY(graphics_, x, y)
        Dim adjustedCostY As Integer = Me.f_image.getHeight() - Me.f_fontHeight
        graphics_.drawString(Me.f_text, x, y + adjustedCostY, 0)
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace

