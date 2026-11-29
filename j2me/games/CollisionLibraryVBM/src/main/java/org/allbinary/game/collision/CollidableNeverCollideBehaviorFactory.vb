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

    Public Class CollidableNeverCollideBehaviorFactory
        Inherits CollidableBaseBehaviorFactory
        Public f_instance As CollidableNeverCollideBehavior
        Public Shared f_instanceC As CollidableNeverCollideBehaviorFactory

        Shared Sub New()
            CollidableNeverCollideBehaviorFactory.f_instanceC = New CollidableNeverCollideBehaviorFactory()
        End Sub

        Public Sub New()
            Me.jfields_CollidableNeverCollideBehaviorFactory()
        End Sub

        Private Sub jfields_CollidableNeverCollideBehaviorFactory()
            Me.f_instance = New CollidableNeverCollideBehavior(False)
        End Sub
    

        Public Shared Overloads Function getInstance() As CollidableNeverCollideBehaviorFactory
        Return CollidableNeverCollideBehaviorFactory.f_instanceC
        End Function
    

        Public Overloads Overrides Function createBehavior() As CollidableBaseBehavior
        Return Me.f_instance
        End Function
    End Class

End Namespace

