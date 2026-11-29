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

    Public Class RaceTrackGameFeature
        Inherits GameFeature
        Public Shared f_MINI_MAP As GameFeature
        Public Shared f_AUTO_FINISH_AI As GameFeature

        Shared Sub New()
            RaceTrackGameFeature.f_MINI_MAP = New RaceTrackGameFeature("Mini Map")
            RaceTrackGameFeature.f_AUTO_FINISH_AI = New RaceTrackGameFeature("Auto Finish AI")
        End Sub
    

        Public Sub New(ByVal name As String)
            MyBase.New(name)
        
        End Sub
    End Class

End Namespace

