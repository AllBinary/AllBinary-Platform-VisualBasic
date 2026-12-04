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

    Public Class ScrollOverAtHalfAI
        Inherits BasicAI
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim x As Integer = ownerLayerInterface.getXP()
        Dim y As Integer = ownerLayerInterface.getYP()
        Dim halfWidth As Integer = ownerLayerInterface.getHalfWidth()
        Dim halfHeight As Integer = ownerLayerInterface.getHalfHeight()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If x > (displayInfo.getLastWidth() - halfWidth) Then
            ownerLayerInterface.setPosition(halfWidth + 1, y, ownerLayerInterface.getZP())
        End If
        If y > (displayInfo.getLastHeight() - halfHeight) Then
            ownerLayerInterface.setPosition(x, halfHeight + 1, ownerLayerInterface.getZP())
        End If
        If x < (-(halfWidth)) Then
            ownerLayerInterface.setPosition(displayInfo.getLastWidth() - halfWidth, y, ownerLayerInterface.getZP())
        End If
        If y < (-(halfHeight)) Then
            ownerLayerInterface.setPosition(x, displayInfo.getLastHeight() - halfHeight, ownerLayerInterface.getZP())
        End If
        End Sub
    End Class

End Namespace

