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

    Public Class DelayedConstantVelocityMovement
        Inherits BasicConstantVelocityMovement
        Public f_timeDelayHelper As TimeDelayHelper

        Private Sub jfields_DelayedConstantVelocityMovement()
            Me.f_timeDelayHelper = New TimeDelayHelper(60)
        End Sub
    

        Public Sub New(ByVal basicDecimal_ As BasicDecimal, ByVal velocityProperties As BasicVelocityProperties)
            MyBase.New(basicDecimal_, velocityProperties)
            Me.jfields_DelayedConstantVelocityMovement()
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal speedBasicDecimal As BasicDecimal, ByVal angle As Integer, ByVal otherAngle As Integer)
        End Sub
    

        Public Overloads Overrides Sub process(ByVal layer_ As AllBinaryGameLayer)
        If Me.f_timeDelayHelper.isTime(GameTickTimeDelayHelperFactory.getInstance().f_startTime) Then
            MyBase.process(layer_)
        End If
        End Sub
    End Class

End Namespace

