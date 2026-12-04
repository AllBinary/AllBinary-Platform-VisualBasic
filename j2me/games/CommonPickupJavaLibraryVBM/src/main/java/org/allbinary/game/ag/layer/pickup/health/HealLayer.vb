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

    Public Class HealLayer
        Inherits AllBinaryLayer
        Implements HealthVisitorInterface
    

        Public Sub New()
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, New Rectangle(PointFactory.getInstance().f_ZERO_ZERO, 0, 0), ViewPosition.getInstanceD())
        
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal healthInterface_ As HealthInterface)
        If healthInterface_.isAlive() Then
            healthInterface_.healMax()
        Else
            Me.f_logUtil.putF("Heal attempt on dead: Does not currently occur", Me, "visit")
        End If
        End Sub

        Private Sub jimpl_HealthVisitorInterface_visit_1(ByVal jp0 As HealthInterface) Implements HealthVisitorInterface.visit
            Me.visit(jp0)
        End Sub
    End Class

End Namespace

