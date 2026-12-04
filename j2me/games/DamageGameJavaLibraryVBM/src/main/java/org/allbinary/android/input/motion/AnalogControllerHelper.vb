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

    Public Class AnalogControllerHelper
        Public f_reduceTimeFactor As Integer
        Public f_SCALE_VALUE As Integer
        Public f_rightTimeElapsedHelper As TimeDelayHelper
        Public f_leftTimeElapsedHelper As TimeDelayHelper
        Public f_downTimeElapsedHelper As TimeDelayHelper
        Public f_upTimeElapsedHelper As TimeDelayHelper

        Private Sub jfields_AnalogControllerHelper()
            Me.f_SCALE_VALUE = AnalogControllerConfigurationFactory.getInstance().f_SCALE_VALUE
            Me.f_rightTimeElapsedHelper = New TimeDelayHelper(0)
            Me.f_leftTimeElapsedHelper = New TimeDelayHelper(0)
            Me.f_downTimeElapsedHelper = New TimeDelayHelper(0)
            Me.f_upTimeElapsedHelper = New TimeDelayHelper(0)
        End Sub
    

        Public Sub New(ByVal reduceTimeFactor As Integer)
            Me.jfields_AnalogControllerHelper()
        Me.f_reduceTimeFactor = reduceTimeFactor
        End Sub
    

        Public Overridable Overloads Sub right(ByVal collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer, ByVal xAnalogValue As Integer)
        Me.f_rightTimeElapsedHelper.f_delay = ((Me.f_SCALE_VALUE - xAnalogValue) >> Me.f_reduceTimeFactor)
        If Me.f_rightTimeElapsedHelper.isTimeTNT() Then
            collidableDestroyableDamageableLayer_.right()
        End If
        End Sub
    

        Public Overridable Overloads Sub left(ByVal collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer, ByVal xAnalogValue As Integer)
        Me.f_leftTimeElapsedHelper.f_delay = ((Me.f_SCALE_VALUE + xAnalogValue) >> Me.f_reduceTimeFactor)
        If Me.f_leftTimeElapsedHelper.isTimeTNT() Then
            collidableDestroyableDamageableLayer_.left()
        End If
        End Sub
    

        Public Overridable Overloads Sub up(ByVal collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer, ByVal xAnalogValue As Integer)
        Me.f_upTimeElapsedHelper.f_delay = ((Me.f_SCALE_VALUE - xAnalogValue) >> Me.f_reduceTimeFactor)
        If Me.f_upTimeElapsedHelper.isTimeTNT() Then
            collidableDestroyableDamageableLayer_.up()
        End If
        End Sub
    

        Public Overridable Overloads Sub down(ByVal collidableDestroyableDamageableLayer_ As CollidableDestroyableDamageableLayer, ByVal xAnalogValue As Integer)
        Me.f_downTimeElapsedHelper.f_delay = ((Me.f_SCALE_VALUE + xAnalogValue) >> Me.f_reduceTimeFactor)
        If Me.f_downTimeElapsedHelper.isTimeTNT() Then
            collidableDestroyableDamageableLayer_.down()
        End If
        End Sub
    End Class

End Namespace

