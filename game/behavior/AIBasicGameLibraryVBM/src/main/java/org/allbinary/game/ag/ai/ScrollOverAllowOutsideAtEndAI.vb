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

    Public Class ScrollOverAllowOutsideAtEndAI
        Inherits BasicAI
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim x As Integer = ownerLayerInterface.getXP()
        Dim y As Integer = ownerLayerInterface.getYP()
        Dim width As Integer = ownerLayerInterface.getWidth()
        Dim height As Integer = ownerLayerInterface.getHeight()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If x > displayInfo.getLastWidth() Then
            ownerLayerInterface.setPosition(-(width), y, ownerLayerInterface.getZP())
        End If
        If y > displayInfo.getLastHeight() Then
            ownerLayerInterface.setPosition(x, -(height), ownerLayerInterface.getZP())
        End If
        If x < (-(width)) Then
            ownerLayerInterface.setPosition(displayInfo.getLastWidth() + width, y, ownerLayerInterface.getZP())
        End If
        If y < (-(height)) Then
            ownerLayerInterface.setPosition(x, displayInfo.getLastHeight() + height, ownerLayerInterface.getZP())
        End If
        End Sub
    End Class

End Namespace

