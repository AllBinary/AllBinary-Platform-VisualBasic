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

    Public Class FinalPositionRaceTrackFactory
        Public Const f_FIRST_POSITION As Integer = 1
        Public Shared f_index As Integer

        Shared Sub New()
            FinalPositionRaceTrackFactory.f_index = FinalPositionRaceTrackFactory.f_FIRST_POSITION
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As Integer
        Return JR.postInc(FinalPositionRaceTrackFactory.f_index)
        End Function
    

        Public Shared Overloads Sub reset()
        FinalPositionRaceTrackFactory.f_index = FinalPositionRaceTrackFactory.f_FIRST_POSITION
        End Sub
    End Class

End Namespace

