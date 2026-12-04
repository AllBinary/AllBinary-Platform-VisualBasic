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

    Public Class UpDownVectorAI
        Inherits BasicAI
        Public f_velocityInterface As BasicVelocityProperties
        Public f_index As Integer

        Private Sub jfields_UpDownVectorAI()
            Me.f_index = 0
        End Sub
    

        Public Sub New(ByVal ownerLayerInterface As AllBinaryLayer, ByVal gameInput_ As GameInput)
            MyBase.New(ownerLayerInterface, gameInput_)
            Me.jfields_UpDownVectorAI()
        
        Dim velocityInterfaceCompositeInterface_ As VelocityInterfaceCompositeInterface = CType(Me.getOwnerLayerInterface(), VelocityInterfaceCompositeInterface)
        Me.f_velocityInterface = velocityInterfaceCompositeInterface_.getVelocityProperties()
        Me.f_velocityInterface.getVelocityYBasicDecimalP().setint(0)
        End Sub
    

        Public Overloads Overrides Sub processAI(ByVal allBinaryLayerManager_ As AllBinaryLayerManager)
        Dim y As Integer = Me.getOwnerLayerInterface().getHeight() * 270
        If Me.f_index < 5 Then
            Dim basicDecimal_ As BasicDecimal = Me.f_velocityInterface.getVelocityYBasicDecimalP()
            basicDecimal_.setint(0)
            basicDecimal_.addint(y)
            Me.f_index += 1
        ElseIf Me.f_index < 10 Then
            Dim basicDecimal_ As BasicDecimal = Me.f_velocityInterface.getVelocityYBasicDecimalP()
            basicDecimal_.setint(0)
            basicDecimal_.subtractint(y)
            Me.f_index += 1
        Else
            Me.f_index = 0
            Me.processAI(allBinaryLayerManager_)
        End If
        End Sub
    End Class

End Namespace

