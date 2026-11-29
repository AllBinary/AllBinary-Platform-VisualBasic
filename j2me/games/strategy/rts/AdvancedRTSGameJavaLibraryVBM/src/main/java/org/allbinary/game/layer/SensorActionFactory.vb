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

    Public Class SensorActionFactory
        Public f_ATTACK As SensorAction
        Public f_EVADE As SensorAction
        Public Shared f_instance As SensorActionFactory

        Shared Sub New()
            SensorActionFactory.f_instance = New SensorActionFactory()
        End Sub

        Private Sub jfields_SensorActionFactory()
            Me.f_ATTACK = New SensorAction("Attack")
            Me.f_EVADE = New SensorAction("Evade")
        End Sub
    

        Public Shared Overloads Function getInstance() As SensorActionFactory
        Return SensorActionFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_SensorActionFactory()
        End Sub
    End Class

End Namespace

