' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class ArtificialIntelligenceFactory
        Implements ArtificialIntelligenceFactoryInterface

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function getInstance(ByVal anyType As Object) As ArtificialIntelligence
        Throw JR.toThrow(New JRuntimeException())
        End Function

        Private Function jimpl_ArtificialIntelligenceFactoryInterface_getInstance_1(ByVal jp0 As Object) As ArtificialIntelligence Implements ArtificialIntelligenceFactoryInterface.getInstance
            Return Me.getInstance(jp0)
        End Function
    End Class

End Namespace

