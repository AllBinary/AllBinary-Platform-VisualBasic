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

    Public Class Movement
        Implements MovementInterface
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init(ByVal speedBasicDecimal As BasicDecimal, ByVal angle As Integer, ByVal otherAngle As Integer)
        End Sub
    

        Public Overridable Overloads Sub process(ByVal layer_ As AllBinaryGameLayer)
        End Sub
    

        Public Overridable Overloads Sub [stop]()
        End Sub

        Private Sub jimpl_MovementInterface_init_1(ByVal jp0 As BasicDecimal, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements MovementInterface.init
            Me.init(jp0, jp1, jp2)
        End Sub

        Private Sub jimpl_MovementInterface_process_2(ByVal jp0 As AllBinaryGameLayer) Implements MovementInterface.process
            Me.process(jp0)
        End Sub

        Private Sub jimpl_MovementInterface_stop_3() Implements MovementInterface.[stop]
            Me.[stop]()
        End Sub
    End Class

End Namespace

