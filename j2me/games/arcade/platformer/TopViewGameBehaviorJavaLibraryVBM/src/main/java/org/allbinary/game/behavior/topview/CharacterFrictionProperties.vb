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

    Public Class CharacterFrictionProperties
        Inherits FrictionProperties
        Public f_WATER_FRICTION_NOMINATOR As Integer
        Public f_AIR_FRICTION_NOMINATOR As Integer
        Public f_COLLISION_FRICTION_NOMINATOR As Integer
    

        Public Sub New(ByVal airFriction As Integer, ByVal waterFriction As Integer, ByVal collisionFriction As Integer)
        Me.f_AIR_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - airFriction
        Me.f_COLLISION_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - collisionFriction
        Me.f_WATER_FRICTION_NOMINATOR = FrictionData.getFrictionDenominator() - waterFriction
        End Sub
    

        Public Overridable Overloads Function getWATER_FRICTION_NOMINATOR() As Integer
        Return Me.f_WATER_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getAIR_FRICTION_NOMINATOR() As Integer
        Return Me.f_AIR_FRICTION_NOMINATOR
        End Function
    

        Public Overridable Overloads Function getCOLLISION_FRICTION_NOMINATOR() As Integer
        Return Me.f_COLLISION_FRICTION_NOMINATOR
        End Function
    End Class

End Namespace

