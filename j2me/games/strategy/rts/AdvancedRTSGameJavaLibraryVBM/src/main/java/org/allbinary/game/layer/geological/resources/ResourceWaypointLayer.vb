' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class ResourceWaypointLayer
        Inherits WaypointLayer
    

        Public Sub New(ByVal remoteInfo_ As RemoteInfo, ByVal parentLayer As PathFindingLayerInterface, ByVal groupInterface_ As Group(), ByVal rootName As String, ByVal name As String, ByVal animationInterfaceFactoryInterface_ As AnimationInterfaceFactoryInterface, ByVal proceduralAnimationInterfaceFactoryInterface_ As ProceduralAnimationInterfaceFactoryInterface, ByVal rectangle_ As Rectangle, ByVal x As Integer, ByVal y As Integer)
            MyBase.New(remoteInfo_, parentLayer, groupInterface_, rootName, name, animationInterfaceFactoryInterface_, proceduralAnimationInterfaceFactoryInterface_, rectangle_, x, y)
        
        End Sub
    

        Public Overloads Overrides Function createHudPaintable() As SelectionHudPaintable
        Dim rtsLayerHudPaintable As GeologicalResourceInfoHudPaintable = GeologicalResourceInfoHudPaintableSingleton.getInstance()
        rtsLayerHudPaintable.setBasicColorP(Me.f_allBinaryGameLayerManagerP.getForegroundBasicColor())
        rtsLayerHudPaintable.setRtsLayer(Me)
        Return rtsLayerHudPaintable
        End Function
    

        Public Overloads Overrides Function getHudPaintable() As SelectionHudPaintable
        Dim rtsLayerHudPaintable As GeologicalResourceInfoHudPaintable = GeologicalResourceInfoHudPaintableSingleton.getInstance()
        Return rtsLayerHudPaintable
        End Function
    End Class

End Namespace

