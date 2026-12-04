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

    Public Class LayerInterfaceFactoryImageItem
        Inherits ABCustomImageItem
        Public f_animationArray As Animation()
        Public f_layerInterfaceFactoryInterface As LayerInterfaceFactoryInterface
    

        Public Sub New(ByVal label As String, ByVal img As Image, ByVal layout_ As Integer, ByVal altText As String, ByVal basicColor_ As BasicColor, ByVal animationArray As Animation(), ByVal layerInterfaceFactoryInterface_ As LayerInterfaceFactoryInterface)
            MyBase.New(label, img, layout_, altText, basicColor_, 0)
        
        Me.f_animationArray = animationArray
        Me.f_layerInterfaceFactoryInterface = layerInterfaceFactoryInterface_
        End Sub
    

        Public Overridable Overloads Function getLayerInterfaceFactoryInterface() As LayerInterfaceFactoryInterface
        Return Me.f_layerInterfaceFactoryInterface
        End Function
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        MyBase.paintXY(graphics_, x, y)
        If True Then
        Dim index As Integer = Me.f_animationArray.Length
        Do While (JR.preDec(index)) >= 0
            Me.f_animationArray(index).paintXY(graphics_, x, y)
        jcontinue1:
        Loop
        End If
        jbreak1:
        End Sub
    End Class

End Namespace

