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

    Public Class DemoGameMidletEvent
        Inherits AllBinaryEventObject
        Public f_demoGameMidletState As DemoGameMidletState
    

        Public Sub New(ByVal anyType As Object, ByVal demoGameMidletState_ As DemoGameMidletState)
            MyBase.New(anyType)
        
        Me.f_demoGameMidletState = demoGameMidletState_
        End Sub
    

        Public Overridable Overloads Sub init(ByVal anyType As Object)
        Me.setSource(anyType)
        End Sub
    

        Public Overridable Overloads Sub setDemoGameMidletState(ByVal demoGameMidletState_ As DemoGameMidletState)
        Me.f_demoGameMidletState = demoGameMidletState_
        End Sub
    

        Public Overridable Overloads Function getDemoGameMidletState() As DemoGameMidletState
        Return Me.f_demoGameMidletState
        End Function
    End Class

End Namespace

