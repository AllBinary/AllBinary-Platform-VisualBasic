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

    Public Class StopAtEdgeAI
        Inherits BasicAI
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
        
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim ownerLayerInterface As AllBinaryLayer = Me.getOwnerLayerInterface()
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = (CType(ownerLayerInterface, VelocityInterfaceCompositeInterface))
        Dim velocityProperties As BasicVelocityProperties = velocityInterfaceCompositeInterface_.getVelocityProperties()
        Dim x As Integer = ownerLayerInterface.getXP()
        Dim y As Integer = ownerLayerInterface.getYP()
        Dim x2 As Integer = ownerLayerInterface.getX2()
        Dim y2 As Integer = ownerLayerInterface.getY2()
        Dim width As Integer = ownerLayerInterface.getWidth()
        Dim height As Integer = ownerLayerInterface.getHeight()
        Dim displayInfo As DisplayInfoSingleton = DisplayInfoSingleton.getInstance()
        If (x2 + velocityProperties.getVelocityXBasicDecimalP().getScaled()) > displayInfo.getLastWidth() Then
            ownerLayerInterface.setPosition(displayInfo.getLastWidth() - width, y, ownerLayerInterface.getZP())
            velocityProperties.getVelocityYBasicDecimalP().setint(0)
        End If
        If (y2 + velocityProperties.getVelocityYBasicDecimalP().getScaled()) > displayInfo.getLastHeight() Then
            ownerLayerInterface.setPosition(x, displayInfo.getLastHeight() - height, ownerLayerInterface.getZP())
            velocityProperties.getVelocityXBasicDecimalP().setint(0)
        End If
        If (x + velocityProperties.getVelocityXBasicDecimalP().getScaled()) < 0 Then
            ownerLayerInterface.setPosition(0, y, ownerLayerInterface.getZP())
            velocityProperties.getVelocityYBasicDecimalP().setint(0)
        End If
        If (y + velocityProperties.getVelocityYBasicDecimalP().getScaled()) < 0 Then
            ownerLayerInterface.setPosition(x, 0, ownerLayerInterface.getZP())
            velocityProperties.getVelocityXBasicDecimalP().setint(0)
        End If
        End Sub
    End Class

End Namespace

