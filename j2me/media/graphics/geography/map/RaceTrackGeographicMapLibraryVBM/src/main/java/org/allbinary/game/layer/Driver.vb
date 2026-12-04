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

    Public Class Driver
        Public f_turnSpeed As Object
        Public f_trackPathSelectionSkill As Object
        Public f_aggression As Aggression
        Public Shared f_NULL_DRIVER As Driver

        Shared Sub New()
            Driver.f_NULL_DRIVER = New Driver(SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0), New Aggression(SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0), SmallIntegerSingletonFactory.getInstance().getAt(0)))
        End Sub

        Private Sub jfields_Driver()
            Me.f_turnSpeed = SmallIntegerSingletonFactory.getInstance().getAt(0)
            Me.f_trackPathSelectionSkill = SmallIntegerSingletonFactory.getInstance().getAt(0)
        End Sub
    

        Public Sub New(ByVal turnSpeed As Object, ByVal trackPathSelectionSkill As Object, ByVal aggression_ As Aggression)
            Me.jfields_Driver()
        Me.setTurnSpeed(turnSpeed)
        Me.setTrackPathSelectionSkill(trackPathSelectionSkill)
        Me.f_aggression = aggression_
        End Sub
    

        Public Overridable Overloads Function getTurnSpeed() As Object
        Return Me.f_turnSpeed
        End Function
    

        Public Overridable Overloads Sub setTurnSpeed(ByVal turnSpeed As Object)
        Me.f_turnSpeed = turnSpeed
        End Sub
    

        Public Overridable Overloads Function getTrackPathSelectionSkill() As Object
        Return Me.f_trackPathSelectionSkill
        End Function
    

        Public Overridable Overloads Sub setTrackPathSelectionSkill(ByVal trackPathSelectionSkill As Object)
        Me.f_trackPathSelectionSkill = trackPathSelectionSkill
        End Sub
    

        Public Overridable Overloads Function getAggression() As Aggression
        Return Me.f_aggression
        End Function
    

        Public Overridable Overloads Sub setAggression(ByVal aggression_ As Aggression)
        Me.f_aggression = aggression_
        End Sub
    End Class

End Namespace

